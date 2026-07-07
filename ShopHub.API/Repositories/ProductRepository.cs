using Microsoft.EntityFrameworkCore;
using ShopHub.API.Data;
using ShopHub.API.Models;

namespace ShopHub.API.Repositories;

public interface IProductRepository
{
    Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, string? search, int? categoryId, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Product> AddAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task DeleteAsync(Product product, CancellationToken ct = default);
}

public class ProductRepository : IProductRepository
{
    private readonly ShopHubDbContext _context;

    public ProductRepository(ShopHubDbContext context) => _context = context;

    public async Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, string? search, int? categoryId, CancellationToken ct = default)
    {
        var query = _context.Products.Include(p => p.Category).Where(p => p.IsActive).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Category.Name))
            .ToListAsync(ct);

        return new PagedResult<ProductDto>(items, page, pageSize, total);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
        return product;
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        product.IsActive = false;
        await UpdateAsync(product, ct);
    }
}
