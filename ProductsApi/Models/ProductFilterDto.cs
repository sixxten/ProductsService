namespace ProductsApi.Models;

public class ProductFilterDto
{
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public ProductType? Type { get; set; }
    public int? Warehouse { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
