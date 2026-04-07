using Microsoft.AspNetCore.Mvc;
using Store.Services.Services.BasketService;
using Store.Services.Services.BasketService.Dtos;

namespace Store.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _basketService;
        public BasketController(IBasketService basketService)
        {
            _basketService = basketService; 
        }

        [HttpGet("{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> GetBasketById(string basketId)
             => Ok(await _basketService.GetBasketAsync(basketId));

        [HttpPost]
        [Route("UpdateBasket")]
        public async Task<ActionResult<CustomerBasketDto>> UpdateBasket(CustomerBasketDto basket)
        {
            var basketDto = await _basketService.UpdateBasketAsync(basket);
            return Ok(basketDto);
        }

        [HttpPost]
        [Route("DeleteBasket")]
        public async Task<ActionResult> DeleteBasket(string basketId)
            => Ok(await _basketService.DeleteBasketAsync(basketId));
        
    }
}
