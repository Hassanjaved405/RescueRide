using Microsoft.AspNetCore.Mvc;
using RescueRide.Application.Contracts.Repositories;
using RescueRide.Application.Contracts.Services;
using RescueRide.Application.DTOs.Payment;
using RescueRide.Core.Models;
using RescueRide.Infrastructure.Payments;
using Stripe;
using Stripe.Checkout;

namespace RescueRide.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IStripePaymentService _stripeService;
        private readonly IPaymentService _paymentService;

        public PaymentsController(IStripePaymentService stripeService, IPaymentService paymentService)
        {
            _stripeService = stripeService;
            _paymentService = paymentService;
        }

        [HttpPost("create-session")]
        public async Task<IActionResult> CreatePaymentSession([FromBody] PaymentRequest request)
        {
            var session = await _stripeService.CreateCheckoutSession(request);
            return Ok(new { sessionId = session.Id, sessionUrl = session.Url });
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            try
            {
                await _paymentService.HandleStripeWebhookAsync(Request);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
