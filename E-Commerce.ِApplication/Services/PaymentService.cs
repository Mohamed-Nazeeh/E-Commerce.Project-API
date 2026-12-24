using AutoMapper;
using E_Commerce._ِApplication.Common;
using E_Commerce._ِApplication.Contracts;
using E_Commerce._ِApplication.DTOS.Baskets;
using E_Commerce._ِApplication.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce._ِApplication.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IPaymentGateway _paymentGateway;
        private readonly PaymentGatewaySettings _stripeSettings;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IBasketRepository basketRepository,IUnitOfWork unitOfWork,IPaymentGateway paymentGateway,
            IOptions<PaymentGatewaySettings> stripeSettings,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _paymentGateway = paymentGateway;
            _stripeSettings = stripeSettings.Value;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);

            if (basket == null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket Not Found",$"Basket With Id {basketId} Is Not Found"));      
            if (basket.Items.Count == 0)
                return Result<BasketDto>.Fail( Error.Validation( "Basket Is Empty",$"Cannot Create Order With Empty Basket. Basket Id: {basketId}"));

            var productRepo = _unitOfWork.GetRepository<Product, int>();
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await productRepo.GetAllAsync(
                new ProductWithIdsSpecifications(productIds), ct))
                .ToDictionary(x => x.Id);
            foreach (var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                     return Result<BasketDto>.Fail(Error.NotFound("Product Not Found",$"Product With Id {item.Id} Is Not Found"));
                item.Price = product.Price;
            }

            var deliveryRepo = _unitOfWork.GetRepository<DeliveryMethod, int>();
            var deliveryMethod = await deliveryRepo.GetByIdAsync(
                basket.DeliveryMethodId.Value, ct);

            if (deliveryMethod == null)
                return Result<BasketDto>.Fail( Error.NotFound("Delivery Method Not Found",$"DeliveryMethod With Id {basket.DeliveryMethodId} Is Not Found"));
            
            basket.ShippingPrice = deliveryMethod.Cost;
            var subTotal = basket.Items.Sum(i => i.Quantity * i.Price);
            var amount = (long)Math.Round((subTotal + deliveryMethod.Cost) * 100m);

            if (!string.IsNullOrEmpty(basket.PaymentIntentId) && basket.PaymentIntentId.StartsWith("pi_"))
            {
                await _paymentGateway.UpdatePaymentIntentAsync(basket.PaymentIntentId, amount, ct);
            }
            else
            {
                var result = await _paymentGateway.CreatePaymentIntentAsync(amount,_stripeSettings.DefaultCurrency,ct);

                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }

            await _basketRepository.CreateOrUpdateBasketAsync(basket, ct: ct);
            return _mapper.Map<BasketDto>(basket);
        }

        public async Task PaymentFailed(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, int>();

            var order = await orderRepo.GetByIdAsync( new PaymentIntentSpec(paymentIntentId));

            if (order == null)
                return;

            order.Status = OrderStatus.PaymentFailed;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task PaymentSucceeded(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, int>();
            var order = await orderRepo.GetByIdAsync(new PaymentIntentSpec(paymentIntentId));

            if (order == null)
                return;

            order.Status = OrderStatus.PaymentReceived;
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
