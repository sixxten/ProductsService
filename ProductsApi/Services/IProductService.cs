using ProductsApi.Models;

namespace ProductsApi.Services;

public interface IProductService
{
    Task<int> CreateAsync(CreateProductDto dto);
    Product GetById(int id);
    Task<PagedResponse<Product>> GetListAsync(ProductFilterDto filter);
}
