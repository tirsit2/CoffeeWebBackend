namespace CoffeeWebBackend.Exceptions;

public class AppException : Exception
{
    public AppException(string message) : base(message) { }
}

public class ProductNotFoundException : AppException
{
    public ProductNotFoundException() : base("The requested product was not found.") { }
}

public class CartItemNotFoundException : AppException
{
    public CartItemNotFoundException() : base("The specified cart item was not found in the cart.") { }
}

public class CartNotFoundException : AppException
{
    public CartNotFoundException() : base("The cart for this user was not found.") { }
}