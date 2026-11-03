using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ProductsApi.Models;
using ProductsApi.Protos;

namespace ProductsApi.Services;

public class ProductGrpcService : ProductGrpc.ProductGrpcBase
{
    private readonly IProductService _productService;

    public ProductGrpcService(IProductService productService)
    {
        _productService = productService;
    }

    public override async Task<CreateProductReply> CreateProduct(CreateProductRequest request, ServerCallContext context)
    {
        var dto = new CreateProductDto
        {
            Name = request.Name,
            Price = request.Price,
            Weight = request.Weight,
            Type = (ProductType)request.Type,
            Warehouse = request.Warehouse
        };

        var id = await _productService.CreateAsync(dto);

        return new CreateProductReply { Id = id };
    }

    public override Task<ProductReply> GetProduct(GetProductRequest request, ServerCallContext context)
    {
        var product = _productService.GetById(request.Id);
        return Task.FromResult(ToReply(product));
    }

    public override async Task<GetProductsReply> GetProducts(GetProductsRequest request, ServerCallContext context)
    {
        var filter = new ProductFilterDto
        {
            CreatedFrom = request.CreatedFrom?.ToDateTime(),
            CreatedTo = request.CreatedTo?.ToDateTime(),
            Type = request.Type == ProductCategory.Unknown ? null : (ProductType)request.Type,
            Warehouse = request.Warehouse == 0 ? null : request.Warehouse,
            Page = request.Page == 0 ? 1 : request.Page,
            PageSize = request.PageSize == 0 ? 10 : request.PageSize
        };

        var result = await _productService.GetListAsync(filter);

        var reply = new GetProductsReply
        {
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
        reply.Items.AddRange(result.Items.Select(ToReply));

        return reply;
    }

    private static ProductReply ToReply(Product product)
    {
        return new ProductReply
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Weight = product.Weight,
            Type = (ProductCategory)product.Type,
            CreatedAt = Timestamp.FromDateTime(product.CreatedAt),
            Warehouse = product.Warehouse
        };
    }
}
