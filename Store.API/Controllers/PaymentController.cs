using Microsoft.AspNetCore.Mvc;
using Store.Services.Services.BasketService.Dtos;
using Store.Services.Services.OrderService.Dtos;
using Store.Services.Services.PaymentService;
using Stripe;

namespace Store.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger _logger;
        private const string endpointSecret = "whsec_86047a17a13df9ed1b5e4f3dc7c254d66c99e8d15edaa08b520cfaf936a61783";
        public PaymentController(
            IPaymentService paymentService,
            ILogger<PaymentController> logger
            )
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost("{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntentForExistingOrder([FromBody] CustomerBasketDto basket)
            => Ok(await _paymentService.CreateOrUpdatePaymentIntentForExistingOrder(basket));

        [HttpPost("create-or-update-payment-intent-for-new-order/{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntentForNewOrder(string basketId)
            => Ok(await _paymentService.CreateOrUpdatePaymentIntentForNewOrder(basketId));
        
        [HttpPost("webhook")]
        public async Task<IActionResult> Index()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    endpointSecret
                );
                PaymentIntent paymentIntent;
                CustomerBasketDto basket;
                OrderResultDto orderResultDto;
                if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
                {
                    paymentIntent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.LogInformation("Payment Failed: ", paymentIntent.Id);
                    // Then define and call a method to handle the successful payment intent.
                    orderResultDto = await _paymentService.UpdateOrderPaymentFailed(paymentIntent.Id);
                    _logger.LogInformation("Order Updated to Payment Failed: ", orderResultDto.Id);     
                }
                else if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
                {
                    paymentIntent = (PaymentIntent)stripeEvent.Data.Object;
                    _logger.LogInformation("Payment Succeeded: ", paymentIntent.Id);
                    // Then define and call a method to handle the successful payment intent.
                    orderResultDto = await _paymentService.UpdateOrderPaymentSucceeded(paymentIntent.Id);
                    _logger.LogInformation("Order Updated to Payment Received: ", orderResultDto.Id);
                }
                else
                {
                    // Unexpected event type
                    Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
                }
                return Ok();
            }
            catch (StripeException e)
            {
                return BadRequest();
            }
        }
    }
}
