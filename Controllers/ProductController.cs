using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.DTOs;
using OrderManagementAPI.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderManagementAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController(ProductService productService) : ControllerBase
    {
        //private readonly ProductService _productService;
        [HttpGet("{id}")]
        public IActionResult GetProduct(Guid id)
        {
            var response = productService.GetProduct(id);
            return Ok(response);
        }

        [HttpGet("{categoryId}")]
        public IActionResult GetProductsByCategory(Guid categoryId)
        {
            var response = productService.GetProductsByCategory(categoryId);
            return Ok(response);
        }

    }
}
