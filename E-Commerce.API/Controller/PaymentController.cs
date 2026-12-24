using E_Commerce._ِApplication.Common;
using E_Commerce._ِApplication.Contracts;
using E_Commerce._ِApplication.DTOS.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace E_Commerce.API.Controller
{
    public class PaymentController : APIBaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly PaymentGatewaySettings _StripeSettings;

        public PaymentController(IPaymentService paymentService,IOptions<PaymentGatewaySettings> options)
        {
            _paymentService = paymentService;
            _StripeSettings = options.Value;
        }
        [Authorize]
        [HttpPost("{basketId}")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent( string basketId,CancellationToken ct)
        => ToActionResult(await _paymentService.CreateOrUpdatePaymentIntentAsync(basketId, ct));


    }
}
