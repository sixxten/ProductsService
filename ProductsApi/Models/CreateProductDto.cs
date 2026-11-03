namespace ProductsApi.Models;

public class CreateProductDto
{
    public string? Name { get; set; }
    public double Price { get; set; }
    public double Weight { get; set; }
    public ProductType Type { get; set; }
    public int Warehouse { get; set; }
}
