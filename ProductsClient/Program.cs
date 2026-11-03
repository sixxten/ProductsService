using System.Net.Http.Json;
using System.Text;
using Grpc.Core;
using Grpc.Net.Client;
using ProductsApi.Protos;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("===== gRPC =====");

using var channel = GrpcChannel.ForAddress("http://localhost:5001");
var client = new ProductGrpc.ProductGrpcClient(channel);

var created = await client.CreateProductAsync(new CreateProductRequest
{
    Name = "Молоко",
    Price = 90,
    Weight = 1,
    Type = ProductCategory.Food,
    Warehouse = 1
});
Console.WriteLine("Создан товар с id " + created.Id);

await client.CreateProductAsync(new CreateProductRequest
{
    Name = "Чайник",
    Price = 2500,
    Weight = 1.5,
    Type = ProductCategory.Electronics,
    Warehouse = 2
});

await client.CreateProductAsync(new CreateProductRequest
{
    Name = "Хлеб",
    Price = 50,
    Weight = 0.5,
    Type = ProductCategory.Food,
    Warehouse = 1
});

var product = await client.GetProductAsync(new GetProductRequest { Id = created.Id });
Console.WriteLine("Товар по id: " + product);

var foodProducts = await client.GetProductsAsync(new GetProductsRequest
{
    Type = ProductCategory.Food,
    Warehouse = 1,
    Page = 1,
    PageSize = 10
});
Console.WriteLine("Продукты на складе 1: " + foodProducts.TotalCount);
foreach (var p in foodProducts.Items)
{
    Console.WriteLine($"  {p.Id} {p.Name} {p.Price}");
}

try
{
    await client.GetProductAsync(new GetProductRequest { Id = 12345 });
}
catch (RpcException ex)
{
    Console.WriteLine("Ошибка: " + ex.StatusCode + " " + ex.Status.Detail);
}

try
{
    await client.CreateProductAsync(new CreateProductRequest { Name = "", Price = -1 });
}
catch (RpcException ex)
{
    Console.WriteLine("Ошибка: " + ex.StatusCode + " " + ex.Status.Detail);
}

Console.WriteLine();
Console.WriteLine("===== HTTP =====");

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };

var response = await http.PostAsJsonAsync("api/products", new
{
    name = "Порошок",
    price = 300,
    weight = 2,
    type = "HouseholdChemicals",
    warehouse = 3
});
var id = await response.Content.ReadAsStringAsync();
Console.WriteLine("Создан товар с id " + id);

Console.WriteLine(await http.GetStringAsync("api/products/" + id));
Console.WriteLine(await http.GetStringAsync("api/products?page=1&pageSize=2"));

var notFound = await http.GetAsync("api/products/12345");
Console.WriteLine((int)notFound.StatusCode + " " + await notFound.Content.ReadAsStringAsync());

var badRequest = await http.PostAsJsonAsync("api/products", new { name = "", price = 0 });
Console.WriteLine((int)badRequest.StatusCode + " " + await badRequest.Content.ReadAsStringAsync());
