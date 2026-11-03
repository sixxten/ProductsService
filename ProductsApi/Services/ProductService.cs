using FluentValidation;
using ProductsApi.Exceptions;
using ProductsApi.Models;

namespace ProductsApi.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new();
    private readonly object _lock = new();
    private int _lastId = 0;

    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<ProductFilterDto> _filterValidator;

    public ProductService(IValidator<CreateProductDto> createValidator, IValidator<ProductFilterDto> filterValidator)
    {
        _createValidator = createValidator;
        _filterValidator = filterValidator;
    }

    public async Task<int> CreateAsync(CreateProductDto dto)
    {
        await _createValidator.ValidateAndThrowAsync(dto);

        lock (_lock)
        {
            _lastId++;

            var product = new Product
            {
                Id = _lastId,
                Name = dto.Name ?? "",
                Price = dto.Price,
                Weight = dto.Weight,
                Type = dto.Type,
                CreatedAt = DateTime.UtcNow,
                Warehouse = dto.Warehouse
            };

            _products.Add(product);
            return product.Id;
        }
    }

    public Product GetById(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new NotFoundException($"Product with id {id} not found");
            }

            return product;
        }
    }

    public async Task<PagedResponse<Product>> GetListAsync(ProductFilterDto filter)
    {
        await _filterValidator.ValidateAndThrowAsync(filter);

        lock (_lock)
        {
            var query = _products.AsEnumerable();

            if (filter.CreatedFrom != null)
                query = query.Where(p => p.CreatedAt >= filter.CreatedFrom);

            if (filter.CreatedTo != null)
                query = query.Where(p => p.CreatedAt <= filter.CreatedTo);

            if (filter.Type != null)
                query = query.Where(p => p.Type == filter.Type);

            if (filter.Warehouse != null)
                query = query.Where(p => p.Warehouse == filter.Warehouse);

            var filtered = query.ToList();

            var items = filtered
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return new PagedResponse<Product>
            {
                Items = items,
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = filtered.Count
            };
        }
    }
}
