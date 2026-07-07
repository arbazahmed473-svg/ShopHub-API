namespace ShopHub.API.Models;

public record ProductDto(int Id, string Name, string? Description, decimal Price, int Stock, string CategoryName);

public record CreateProductDto(string Name, string? Description, decimal Price, int Stock, int CategoryId);

public record UpdateProductDto(string Name, string? Description, decimal Price, int Stock, bool IsActive);

public record CreateOrderDto(string CustomerEmail, List<CreateOrderItemDto> Items);

public record CreateOrderItemDto(int ProductId, int Quantity);

public record OrderDto(int Id, string CustomerEmail, decimal TotalAmount, string Status, DateTime CreatedAt, List<OrderItemDto> Items);

public record OrderItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice);

public record PagedResult<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalCount);
