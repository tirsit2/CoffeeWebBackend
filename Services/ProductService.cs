using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;
using CoffeeWebBackend.Repositories;
using CoffeeWebBackend.Mappers;

namespace CoffeeWebBackend.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(ProductCreateDto dto);
    Task<bool> UpdateAsync(int id, ProductUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;

    public ProductService(IProductRepository productRepo)
    {
        _productRepo = productRepo;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _productRepo.GetAllAsync();
        return products.Select(ProductMapper.ToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id);
        return product is null ? null : ProductMapper.ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Image = dto.Image,
            Description = dto.Description,
            Stock = dto.Stock,
            Category = dto.Category
        };

        var createdProduct = await _productRepo.CreateAsync(product);
        return ProductMapper.ToDto(createdProduct);
    }

    public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
    {
        var existingProduct = await _productRepo.GetByIdAsync(id);
        if (existingProduct == null) return false;

        existingProduct.Name = dto.Name ?? existingProduct.Name;
        existingProduct.Price = dto.Price ?? existingProduct.Price;
        existingProduct.Image = dto.Image ?? existingProduct.Image;
        existingProduct.Description = dto.Description ?? existingProduct.Description;
        existingProduct.Stock = dto.Stock ?? existingProduct.Stock;
        existingProduct.Category = dto.Category ?? existingProduct.Category;

        return await _productRepo.UpdateAsync(existingProduct);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _productRepo.DeleteAsync(id);
    }
}