using Microsoft.AspNetCore.Mvc;
using ProductsApi.Models;
using ProductsApi.Services;

namespace ProductsApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateProductDto dto)
    {
        var id = await _productService.CreateAsync(dto);
        return Ok(id);
    }

    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _productService.GetById(id);
        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<Product>>> GetList([FromQuery] ProductFilterDto filter)
    {
        var result = await _productService.GetListAsync(filter);
        return Ok(result);
    }
}
