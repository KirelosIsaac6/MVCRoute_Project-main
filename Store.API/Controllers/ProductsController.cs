using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.API.Helper;
using Store.Repositories.Specification.Product_Svc;
using Store.Services.HandleResponses;
using Store.Services.Helper;
using Store.Services.Services.ProductService;
using Store.Services.Services.ProductService.Dtos;

namespace Store.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]

    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandTypeDetailsDto>>> GetAllBrands()
        {
            return Ok(await _productService.GetAllBrandsAsync());

        }
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<BrandTypeDetailsDto>>> GetAllTypes()
        {
            return Ok(await _productService.GetAllTypesAsync());
        }

        [HttpGet("products")]
        [Cache(30)]
        public async Task<ActionResult<PaginatedResultDto<ProductDetailsDto>>> GetAllProducts([FromQuery]ProductSpecification input)
            => Ok(await _productService.GetAllProductsAsync(input));
        
        [HttpGet("product")]
        public async Task<ActionResult<ProductDetailsDto>> GetProductById(int? id)
        {
            if (id is null)
                return BadRequest(new CustomException(400 , "Id Is Null"));

            var result = await _productService.GetProductByIdAsync(id);
            if(result == null)
                return NotFound(new CustomException(404));

            return Ok(result);
        }
        

    }
}
