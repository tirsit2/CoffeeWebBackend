using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Data;

public static class SeedData
{
    public static List<Product> Products { get; } = new()
    {
        new Product { Id = 1, Name = "Ethiopian Yirgacheffe Beans", Price = 65.0m, Image = "https://images.unsplash.com/photo-1447933601403-0c6688de566e", Description = "Floral and citrusy single-origin coffee beans.", Stock = 40, Category = "Coffee" },
        new Product { Id = 2, Name = "Colombian Supremo Beans", Price = 60.0m, Image = "https://images.unsplash.com/photo-1497935586351-b67a49e012bf", Description = "Smooth, nutty medium roast beans.", Stock = 35, Category = "Coffee" },
        new Product { Id = 3, Name = "Kenyan AA Coffee", Price = 68.0m, Image = "https://images.unsplash.com/photo-1507133750040-4a8f57021571", Description = "Fruity acidity and bold body.", Stock = 28, Category = "Coffee" },
        new Product { Id = 4, Name = "Brazilian Santos Coffee", Price = 55.0m, Image = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735", Description = "Classic Brazilian low-acid beans.", Stock = 30, Category = "Coffee" },
        new Product { Id = 5, Name = "Sumatra Mandheling Coffee", Price = 72.0m, Image = "https://images.unsplash.com/photo-1507133750040-4a8f57021571", Description = "Earthy, rich, full-bodied dark roast.", Stock = 22, Category = "Coffee" },
        new Product { Id = 6, Name = "Guatemala Antigua Coffee", Price = 66.0m, Image = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085", Description = "Chocolatey, spicy and balanced.", Stock = 18, Category = "Coffee" },
        new Product { Id = 7, Name = "French Roast Ground Coffee", Price = 58.0m, Image = "https://images.unsplash.com/photo-1517705008128-361805f42e86", Description = "Dark roast with smoky notes.", Stock = 25, Category = "Coffee" },
        new Product { Id = 8, Name = "Espresso Blend Beans", Price = 62.0m, Image = "https://images.unsplash.com/photo-1447933601403-0c6688de566e", Description = "Perfect blend for espresso machines.", Stock = 20, Category = "Coffee" },
        new Product { Id = 9, Name = "Italian Roast Coffee", Price = 59.0m, Image = "https://images.unsplash.com/photo-1497935586351-b67a49e012bf", Description = "Robust dark roast for strong coffee lovers.", Stock = 26, Category = "Coffee" },
        new Product { Id = 10, Name = "Decaf Colombian Ground Coffee", Price = 54.0m, Image = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735", Description = "Smooth flavor without the caffeine.", Stock = 32, Category = "Coffee" },
        new Product { Id = 11, Name = "Jasmine Green Tea", Price = 45.0m, Image = "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", Description = "Delicate green tea scented with jasmine.", Stock = 50, Category = "Tea" },
        new Product { Id = 12, Name = "Earl Grey Black Tea", Price = 48.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "Classic black tea with bergamot oil.", Stock = 45, Category = "Tea" },
        new Product { Id = 13, Name = "Chamomile Herbal Tea", Price = 42.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "Soothing floral herbal tea.", Stock = 40, Category = "Tea" },
        new Product { Id = 14, Name = "Assam Breakfast Tea", Price = 46.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "Strong Indian black tea for mornings.", Stock = 30, Category = "Tea" },
        new Product { Id = 15, Name = "Sencha Japanese Green Tea", Price = 50.0m, Image = "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", Description = "Grassy and umami-rich green tea.", Stock = 34, Category = "Tea" },
        new Product { Id = 16, Name = "Mint Herbal Tea", Price = 40.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "Refreshing mint infusion.", Stock = 36, Category = "Tea" },
        new Product { Id = 17, Name = "Darjeeling First Flush", Price = 52.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "Light-bodied floral black tea.", Stock = 27, Category = "Tea" },
        new Product { Id = 18, Name = "English Breakfast Tea", Price = 44.0m, Image = "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", Description = "Full-bodied and robust black tea.", Stock = 38, Category = "Tea" },
        new Product { Id = 19, Name = "Rooibos Caffeine-Free Tea", Price = 43.0m, Image = "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", Description = "South African red herbal tea.", Stock = 22, Category = "Tea" },
        new Product { Id = 20, Name = "Masala Chai Spice Blend", Price = 49.0m, Image = "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", Description = "Spiced tea blend with cardamom, ginger, and cloves.", Stock = 29, Category = "Tea" }
    };
}