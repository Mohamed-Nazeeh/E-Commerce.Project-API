using AutoMapper;
using E_Commerce._ِApplication.Common;
using E_Commerce._ِApplication.Contracts;
using E_Commerce._ِApplication.DTOS.Order;
using E_Commerce._ِApplication.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce._ِApplication.Services
{
    public class OrderService(IMapper mapper,IUnitOfWork unitOfWork,IBasketRepository basketRepository) : IOrderService
    {
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(orderDto.BasketId, ct);

            if (basket == null)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket Not Found", $"Basket With Id {orderDto.BasketId} Not Found"));

            if (basket.Items.Count == 0)
                return Result<OrderToReturnDto>.Fail(Error.Validation("Basket Is Empty", $"Can Not Create Order With Basket {orderDto.BasketId}"));

            var orderRepo = unitOfWork.GetRepository<Order, int>();
            var productRepo = unitOfWork.GetRepository<Product, int>();
            var existingOrder = await orderRepo.GetByIdAsync(new PaymentIntentSpec(basket.PaymentIntentId),ct);
            if (existingOrder is not null) orderRepo.Remove(existingOrder);
            

            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await productRepo.GetAllAsync(new ProductWithIdsSpecifications(productIds), ct)).ToDictionary(x => x.Id);
            var orderItems = new List<OrderItem>(basket.Items.Count);
            foreach (var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product Not Found", $"Product With Id {item.Id} Not Found"));
                orderItems.Add(new OrderItem
                {
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Product = new ProductItemOrdered
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl
                    }
                });
            }
            var orderAddress = mapper.Map<OrderAddress>(orderDto.ShipToAddress);
            var deliveryRepo = unitOfWork.GetRepository<DeliveryMethod, int>();
            var deliveryMethod = await deliveryRepo.GetByIdAsync(
                orderDto.DeliveryMethodId, ct);
            if (deliveryMethod == null)
                return Result<OrderToReturnDto>.Fail(
                    Error.NotFound("Delivery Method Not Found", $"DeliveryMethod With Id {orderDto.DeliveryMethodId} Is Not Found"));
            var subTotal = orderItems.Sum(x => x.Quantity * x.Price);
            var order = new Order(email, orderItems, orderAddress, deliveryMethod, subTotal);
            orderRepo.Add(order);
            var result = await unitOfWork.SaveChangesAsync(ct);
            if (result <= 0)  
                return Result<OrderToReturnDto>.Fail(Error.Failure("Order Save Failed", "Cannot Create Order"));
            await basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);

            return mapper.Map<OrderToReturnDto>(order);



        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodsAsync(CancellationToken ct = default)
        {
            var deliveryMethods = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync(ct);
            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersAsync(string email, CancellationToken ct = default)
        {
            var orders = await unitOfWork.GetRepository<Order, int>().GetAllAsync(new OrderSpecifications(email), ct);
            return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailAsync(int id, string email, CancellationToken ct = default)
        {
            var order = await unitOfWork.GetRepository<Order, int>().GetByIdAsync(new OrderSpecifications(id, email), ct);
            if (order == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Order Not Found",$"Order With Id: {id} Not Found"));
            }
            return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
        }
    }
}
