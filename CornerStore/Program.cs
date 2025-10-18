using CornerStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// allows passing datetimes without time zone data 
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// allows our api endpoints to access the database through Entity Framework Core and provides dummy value for testing
builder.Services.AddNpgsql<CornerStoreDbContext>(builder.Configuration["CornerStoreDbConnectionString"] ?? "testing");

// Set the JSON serializer options
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//endpoints go here
app.MapGet("/cashiers/{id}", (CornerStoreDbContext db, int id) =>
{
    var c = db.Cashiers
    .Include(sc => sc.Orders)
    .ThenInclude(o => o.OrderProducts)
    .ThenInclude(op => op.Product)
    .SingleOrDefault(sc => sc.Id == id);

    if (c is null) return Results.NotFound();

    var response = new
    {
        c.Id,
        c.FirstName,
        c.LastName,
        FullName = c.FirstName + " " + c.LastName,
        Orders = c.Orders.Select(o => new
        {
            o.Id,
            o.PaidOnDate,
            OrderProducts = o.OrderProducts.Select(op => new
            {
                op.ProductId,
                op.Quantity,
                Product = new
                {
                    op.Product.Id,
                    op.Product.ProductName,
                    op.Product.Price
                }
            }),
        })
    };
    return Results.Ok(response);
});

app.MapPost("/cashiers", (CornerStoreDbContext db, Cashier cashier) =>
{
    db.Cashiers.Add(cashier);
    db.SaveChanges();
    return Results.Created($"/cashiers/{cashier.Id}", cashier); 
});

app.MapGet("/products", (CornerStoreDbContext db, string? search) =>
{
    var response = db.Products
    .Include(p => p.Category)
    .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        var searchTerm = search.ToLower();
        response = response.Where(p =>
            p.ProductName.ToLower().Contains(searchTerm) ||
            p.Category.CategoryName.ToLower().Contains(searchTerm)
        );
    }

    return response.ToList();
});

app.MapPost("/products", (CornerStoreDbContext db, Product product) =>
{
    db.Products.Add(product);
    db.SaveChanges();
    return Results.Created($"/products/{product.Id}", product);
});

app.MapPut("/products/{id}", (CornerStoreDbContext db, int id, Product updated) =>
{
    var p = db.Products.SingleOrDefault(sp => sp.Id == id);
    if (p is null) return Results.NotFound();

    p.ProductName = updated.ProductName;
    p.Price = updated.Price;
    p.Brand = updated.Brand;
    p.CategoryId = updated.CategoryId;

    db.SaveChanges();
    return Results.NoContent();
});

app.MapGet("/orders/{id}", (CornerStoreDbContext db, int id) =>
{
    var order = db.Orders
    .Include(o => o.Cashier)
    .Include(o => o.OrderProducts)
    .ThenInclude(op => op.Product)
    .ThenInclude(p => p.Category)
    .SingleOrDefault(o => o.Id == id);

    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.MapGet("/orders", (CornerStoreDbContext db, DateTime? orderDate) =>
{
    var order = db.Orders
    .Include(o => o.Cashier)
    .Include(o => o.OrderProducts)
    .ThenInclude(op => op.Product)
    .ThenInclude(p => p.Category)
    .AsQueryable();

    if (orderDate.HasValue)
    {
        var day = orderDate.Value.Date;
        order = order.Where(o => o.PaidOnDate.HasValue && o.PaidOnDate.Value.Date == day);
    }

    return order.ToList();
});

app.MapDelete("/orders/{id}", (CornerStoreDbContext db, int id) =>
{
    var order = db.Orders
    .Include(o => o.OrderProducts)
    .SingleOrDefault(o => o.Id == id);

    if (order is null) return Results.NotFound();

    db.Orders.Remove(order);
    db.SaveChanges();

    return Results.NoContent();
});

app.MapPost("/orders", (CornerStoreDbContext db, Order order) =>
{
    db.Orders.Add(order);
    db.SaveChanges();

    var created = db.Orders
    .Include(o => o.Cashier)
    .Include(o => o.OrderProducts)
    .ThenInclude(op => op.Product)
    .ThenInclude(p => p.Category)
    .Single(o => o.Id == order.Id);

    return Results.Created($"/orders/{order.Id}", created);
});


app.Run();

//don't move or change this!
public partial class Program { }
