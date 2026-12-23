using E_Commerce._ِApplication.Contracts;
using E_Commerce._ِApplication.DTOS.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controller
{
    public class OrdersController : APIBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        #region Create Order

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct) => ToActionResult(
                await _orderService.CreateOrderAsync(orderDto, GetEmailFromToken(), ct));

        #endregion
        #region Get ALL Delivery Methods

        [AllowAnonymous]
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethods(CancellationToken ct)
            => ToActionResult(await _orderService.GetAllDeliveryMethodsAsync(ct));

        #endregion
        #region Get All Orders
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders(CancellationToken ct)
            => ToActionResult(await _orderService.GetAllOrdersAsync(GetEmailFromToken(), ct));

        #endregion
        #region Get Order By Id&Email
        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdAndEmail(int id,CancellationToken ct)
            => ToActionResult(await _orderService.GetOrderByIdAndEmailAsync(id, GetEmailFromToken(), ct));

        #endregion
    }
}
