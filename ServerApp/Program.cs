var builder = WebApplication.CreateBuilder(args);

// CORS 설정 - ClientApp에서의 요청 허용
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5025", "https://localhost:7261")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// CORS 미들웨어 사용
app.UseCors();

// 상품 목록 조회 API
app.MapGet("/api/products", () =>
{
    try
    {
        var categories = new List<Category>
        {
            new Category { Id = 101, Name = "Electronics", Description = "Electronic devices and gadgets" },
            new Category { Id = 102, Name = "Accessories", Description = "Computer and mobile accessories" },
            new Category { Id = 103, Name = "Office", Description = "Office supplies and equipment" }
        };

        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop for professionals", Price = 1200.50m, Stock = 25, CategoryId = 101, Category = categories[0], CreatedAt = DateTime.UtcNow.AddDays(-30) },
            new Product { Id = 2, Name = "Wireless Headphones", Description = "Noise-cancelling Bluetooth headphones", Price = 150.00m, Stock = 100, CategoryId = 102, Category = categories[1], CreatedAt = DateTime.UtcNow.AddDays(-15) },
            new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard with Cherry MX switches", Price = 89.99m, Stock = 50, CategoryId = 102, Category = categories[1], CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new Product { Id = 4, Name = "Monitor Stand", Description = "Adjustable monitor stand with USB hub", Price = 45.00m, Stock = 75, CategoryId = 103, Category = categories[2], CreatedAt = DateTime.UtcNow.AddDays(-5) }
        };

        return Results.Ok(new ApiResponse<List<Product>>
        {
            Success = true,
            Message = "Products retrieved successfully",
            Data = products,
            Meta = new MetaData
            {
                TotalCount = products.Count,
                Page = 1,
                PageSize = 10,
                TotalPages = 1
            },
            Timestamp = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: 500,
            title: "Internal Server Error"
        );
    }
});

// 단일 상품 조회 API
app.MapGet("/api/products/{id:int}", (int id) =>
{
    var categories = new List<Category>
    {
        new Category { Id = 101, Name = "Electronics", Description = "Electronic devices and gadgets" },
        new Category { Id = 102, Name = "Accessories", Description = "Computer and mobile accessories" }
    };

    var products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop for professionals", Price = 1200.50m, Stock = 25, CategoryId = 101, Category = categories[0], CreatedAt = DateTime.UtcNow.AddDays(-30) },
        new Product { Id = 2, Name = "Wireless Headphones", Description = "Noise-cancelling Bluetooth headphones", Price = 150.00m, Stock = 100, CategoryId = 102, Category = categories[1], CreatedAt = DateTime.UtcNow.AddDays(-15) }
    };

    var product = products.FirstOrDefault(p => p.Id == id);
    
    if (product == null)
    {
        return Results.NotFound(new ApiResponse<Product>
        {
            Success = false,
            Message = $"Product with ID {id} not found",
            Data = null,
            Timestamp = DateTime.UtcNow
        });
    }

    return Results.Ok(new ApiResponse<Product>
    {
        Success = true,
        Message = "Product retrieved successfully",
        Data = product,
        Timestamp = DateTime.UtcNow
    });
});

// 카테고리 목록 조회 API
app.MapGet("/api/categories", () =>
{
    var categories = new List<Category>
    {
        new Category { Id = 101, Name = "Electronics", Description = "Electronic devices and gadgets" },
        new Category { Id = 102, Name = "Accessories", Description = "Computer and mobile accessories" },
        new Category { Id = 103, Name = "Office", Description = "Office supplies and equipment" }
    };

    return Results.Ok(new ApiResponse<List<Category>>
    {
        Success = true,
        Message = "Categories retrieved successfully",
        Data = categories,
        Meta = new MetaData { TotalCount = categories.Count },
        Timestamp = DateTime.UtcNow
    });
});

app.Run();

// ==================== Models ====================

/// <summary>
/// 표준 API 응답 래퍼
/// </summary>
public record ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public MetaData? Meta { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// 페이징 및 메타 정보
/// </summary>
public record MetaData
{
    public int TotalCount { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int TotalPages { get; init; } = 1;
}

/// <summary>
/// 상품 정보
/// </summary>
public record Product
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public int CategoryId { get; init; }
    public Category? Category { get; init; }
    public DateTime CreatedAt { get; init; }
}

/// <summary>
/// 카테고리 정보
/// </summary>
public record Category
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
