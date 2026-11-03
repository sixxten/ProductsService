using FluentValidation;
using ProductsApi.Exceptions;
using ProductsApi.Models;
using ProductsApi.Services;
using ProductsApi.Validators;

namespace ProductsApi.Tests;

public class ProductServiceTests
{
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(new CreateProductDtoValidator(), new ProductFilterDtoValidator());
    }

    private async Task<int> AddProduct(ProductType type = ProductType.General, int warehouse = 1)
    {
        return await _service.CreateAsync(new CreateProductDto
        {
            Name = "Test",
            Price = 100,
            Weight = 1,
            Type = type,
            Warehouse = warehouse
        });
    }

    private async Task AddProducts(int count)
    {
        for (int i = 0; i < count; i++)
        {
            await AddProduct();
        }
    }

    [Fact]
    public async Task Create_ReturnsNewId()
    {
        var id1 = await AddProduct();
        var id2 = await AddProduct();

        Assert.Equal(1, id1);
        Assert.Equal(2, id2);
    }

    [Fact]
    public async Task Create_InvalidProduct_ThrowsValidationException()
    {
        var dto = new CreateProductDto { Name = "", Price = -1, Weight = 0, Warehouse = 0 };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task GetById_ReturnsProduct()
    {
        var id = await AddProduct(ProductType.Food, 5);

        var product = _service.GetById(id);

        Assert.Equal(id, product.Id);
        Assert.Equal(ProductType.Food, product.Type);
        Assert.Equal(5, product.Warehouse);
    }

    [Fact]
    public void GetById_NotExistingId_ThrowsNotFoundException()
    {
        Assert.Throws<NotFoundException>(() => _service.GetById(100));
    }

    [Fact]
    public async Task GetList_NoFilters_ReturnsAll()
    {
        await AddProducts(3);

        var result = await _service.GetListAsync(new ProductFilterDto());

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.Items.Count);
    }

    [Fact]
    public async Task GetList_Empty_ReturnsEmptyList()
    {
        var result = await _service.GetListAsync(new ProductFilterDto());

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetList_FilterByType()
    {
        await AddProduct(ProductType.Food);
        await AddProduct(ProductType.Electronics);
        await AddProduct(ProductType.Food);

        var result = await _service.GetListAsync(new ProductFilterDto { Type = ProductType.Food });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, p => Assert.Equal(ProductType.Food, p.Type));
    }

    [Fact]
    public async Task GetList_FilterByWarehouse()
    {
        await AddProduct(warehouse: 1);
        await AddProduct(warehouse: 2);
        await AddProduct(warehouse: 2);

        var result = await _service.GetListAsync(new ProductFilterDto { Warehouse = 2 });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, p => Assert.Equal(2, p.Warehouse));
    }

    [Fact]
    public async Task GetList_FilterByTypeAndWarehouse()
    {
        await AddProduct(ProductType.Food, 1);
        await AddProduct(ProductType.Food, 2);
        await AddProduct(ProductType.Electronics, 1);

        var result = await _service.GetListAsync(new ProductFilterDto { Type = ProductType.Food, Warehouse = 1 });

        Assert.Single(result.Items);
        Assert.Equal(1, result.Items[0].Id);
    }

    [Fact]
    public async Task GetList_FilterByCreatedFrom()
    {
        await AddProducts(2);

        var fromPast = await _service.GetListAsync(new ProductFilterDto { CreatedFrom = DateTime.UtcNow.AddMinutes(-5) });
        var fromFuture = await _service.GetListAsync(new ProductFilterDto { CreatedFrom = DateTime.UtcNow.AddMinutes(5) });

        Assert.Equal(2, fromPast.TotalCount);
        Assert.Equal(0, fromFuture.TotalCount);
    }

    [Fact]
    public async Task GetList_FilterByCreatedTo()
    {
        await AddProducts(2);

        var toPast = await _service.GetListAsync(new ProductFilterDto { CreatedTo = DateTime.UtcNow.AddMinutes(-5) });
        var toFuture = await _service.GetListAsync(new ProductFilterDto { CreatedTo = DateTime.UtcNow.AddMinutes(5) });

        Assert.Equal(0, toPast.TotalCount);
        Assert.Equal(2, toFuture.TotalCount);
    }

    [Fact]
    public async Task GetList_FirstPage()
    {
        await AddProducts(5);

        var result = await _service.GetListAsync(new ProductFilterDto { Page = 1, PageSize = 2 });

        Assert.Equal(new[] { 1, 2 }, result.Items.Select(p => p.Id));
        Assert.Equal(5, result.TotalCount);
    }

    [Fact]
    public async Task GetList_SecondPage()
    {
        await AddProducts(5);

        var result = await _service.GetListAsync(new ProductFilterDto { Page = 2, PageSize = 2 });

        Assert.Equal(new[] { 3, 4 }, result.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task GetList_LastPageNotFull()
    {
        await AddProducts(5);

        var result = await _service.GetListAsync(new ProductFilterDto { Page = 3, PageSize = 2 });

        Assert.Single(result.Items);
        Assert.Equal(5, result.Items[0].Id);
    }

    [Fact]
    public async Task GetList_PageOutOfRange_ReturnsEmpty()
    {
        await AddProducts(3);

        var result = await _service.GetListAsync(new ProductFilterDto { Page = 10, PageSize = 2 });

        Assert.Empty(result.Items);
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task GetList_PaginationWithFilter()
    {
        for (int i = 0; i < 4; i++)
        {
            await AddProduct(ProductType.Food);
            await AddProduct(ProductType.Electronics);
        }

        var result = await _service.GetListAsync(new ProductFilterDto { Type = ProductType.Food, Page = 2, PageSize = 3 });

        Assert.Single(result.Items);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(ProductType.Food, result.Items[0].Type);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetList_InvalidPagination_ThrowsValidationException(int page, int pageSize)
    {
        var filter = new ProductFilterDto { Page = page, PageSize = pageSize };

        await Assert.ThrowsAsync<ValidationException>(() => _service.GetListAsync(filter));
    }

    [Fact]
    public async Task GetList_CreatedToLessThanCreatedFrom_ThrowsValidationException()
    {
        var filter = new ProductFilterDto
        {
            CreatedFrom = DateTime.UtcNow,
            CreatedTo = DateTime.UtcNow.AddDays(-1)
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.GetListAsync(filter));
    }
}
