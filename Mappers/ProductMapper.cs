using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Mappers;

public static class ProductMapper
{
    public static ProductDto ToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Price,
            product.Image,
            product.Description ?? "",
            product.Stock,
            product.Category
        );
    }
}