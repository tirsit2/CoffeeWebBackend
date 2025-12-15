using CoffeeWebBackend.Data;
using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;
using CoffeeWebBackend.Repositories;
using CoffeeWebBackend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using CoffeeWebBackend.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CoffeeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new Exception("JWT Key Missing"))
            )
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("user"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Coffee API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer {token}'"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<CoffeeDbContext>();
var passwordHasher = new PasswordHasher<User>();

if (!db.Users.Any(u => u.Role == "admin"))
{
    var admin = new User
    {
        Email = "admin@example.com",
        Role = "admin",
        CreatedAt = DateTime.UtcNow,
        Name = "Admin"
    };

    admin.PasswordHash = passwordHasher.HashPassword(admin, "admin1234567");
    db.Users.Add(admin);
    await db.SaveChangesAsync();
}


// PRODUCTS
var productsApi = app.MapGroup("/api/products").WithTags("Products");

productsApi.MapGet("/", async (IProductService service) =>
    Results.Ok(await service.GetAllAsync()))
    .AllowAnonymous()
    .Produces<List<ProductDto>>();

productsApi.MapGet("/{id}", async (int id, IProductService service) =>
{
    var product = await service.GetByIdAsync(id);
    return product != null ? Results.Ok(product) : Results.NotFound();
}).AllowAnonymous().Produces<ProductDto>().Produces(404);

productsApi.MapPost("/", async (ProductCreateDto dto, IProductService service) =>
{
    var createdProduct = await service.CreateAsync(dto);
    return Results.Created($"/api/products/{createdProduct.Id}", createdProduct);
}).RequireAuthorization("AdminOnly").Produces<ProductDto>(201).ProducesProblem(400);

productsApi.MapPut("/{id}", async (int id, ProductUpdateDto dto, IProductService service) =>
{
    var updated = await service.UpdateAsync(id, dto);
    return updated ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("AdminOnly").Produces(204).Produces(404);

productsApi.MapDelete("/{id}", async (int id, IProductService service) =>
{
    var deleted = await service.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("AdminOnly").Produces(204).Produces(404);

// CART
var cartApi = app.MapGroup("/api/cart").WithTags("Cart").RequireAuthorization("UserOnly");

cartApi.MapGet("/", async (ICartService service, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (userId == null) return Results.Unauthorized();

    var cart = await service.GetCartAsync(userId);
    return Results.Ok(cart);
}).Produces<CartDto>();

cartApi.MapPost("/add", async (AddCartItemDto dto, ICartService service, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (userId == null) return Results.Unauthorized();

    try
    {
        var cart = await service.AddItemAsync(userId, dto);
        return Results.Ok(cart);
    }
    catch (AppException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}).Produces<CartDto>();

cartApi.MapDelete("/item/{productId}", async (int productId, ICartService service, HttpContext context) =>
{
    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (userId == null) return Results.Unauthorized();

    try
    {
        var cart = await service.RemoveItemAsync(userId, productId);
        return Results.Ok(cart);
    }
    catch (AppException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}).Produces<CartDto>();

cartApi.MapDelete("/clear", async (ICartService service, HttpContext context) =>
{
    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (userId == null) return Results.Unauthorized();

    var cart = await service.ClearCartAsync(userId);
    return Results.Ok(cart);
}).Produces<CartDto>();

// ORDERS
var ordersApi = app.MapGroup("/api/orders").WithTags("Orders");

ordersApi.MapGet("/", async (IOrderService service, HttpContext context) =>
{
    if (!context.User.IsInRole("admin"))
        return Results.Forbid();

    var orders = await service.GetAllAsync();
    return Results.Ok(orders);
})
.RequireAuthorization("AdminOnly")
.Produces<List<OrderDto>>();

ordersApi.MapGet("/{id}", async (int id, IOrderService service, HttpContext context) =>
{
    var order = await service.GetByIdAsync(id);
    if (order == null) return Results.NotFound();

    if (!context.User.IsInRole("admin"))
        return Results.Forbid();

    return Results.Ok(order);
})
.RequireAuthorization("AdminOnly")
.Produces<OrderDto>()
.Produces(404);

ordersApi.MapPost("/", async (IOrderService orderService, ICartService cartService, IUserRepository userRepo, HttpContext context) =>
{
    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    var user = await userRepo.GetByIdAsync(int.Parse(userId));
    if (user == null) return Results.NotFound(new { error = "User not found" });

    var cart = await cartService.GetCartAsync(userId);
    if (cart.Items == null || !cart.Items.Any())
        return Results.BadRequest(new { error = "Your cart is empty" });

    var createdOrder = await orderService.CreateAsync(userId, user.Name, user.Email, user.Address,  user.Phone, cart);

    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
})
.RequireAuthorization("UserOnly")
.Produces<OrderDto>(201)
.Produces(400)
.Produces(404);

ordersApi.MapPut("/{id}/status", async (int id, OrderUpdateStatusDto dto, IOrderService service, HttpContext context) =>
{
    if (!context.User.IsInRole("admin"))
        return Results.Forbid();

    var updated = await service.UpdateStatusAsync(id, dto.Status);
    return updated ? Results.NoContent() : Results.NotFound();
})
.RequireAuthorization("AdminOnly")
.Produces(204)
.Produces(404);

// AUTH
var authApi = app.MapGroup("/api/auth").WithTags("Auth");

authApi.MapPost("/register", async (RegisterDto dto, IUserService userService, HttpContext context) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
        return Results.BadRequest("You are already authenticated");

    var createdUser = await userService.RegisterAsync(dto);
    return createdUser != null
        ? Results.Ok(new { message = "Registered successfully" })
        : Results.BadRequest("User already exists");
}).AllowAnonymous();

authApi.MapPost("/login", async (LoginDto dto, IUserService userService, HttpContext context) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
        return Results.BadRequest("You are already authenticated");

    var token = await userService.AuthenticateAsync(dto.Email, dto.Password);
    return token == null ? Results.Unauthorized() : Results.Ok(new { token });
}).AllowAnonymous();

// USER PROFILE
var userApi = app.MapGroup("/api/profile").WithTags("User").RequireAuthorization("UserOnly");

userApi.MapGet("/me", async (HttpContext context, IUserService userService) =>
{
    var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userIdClaim))
        return Results.Unauthorized();

    var userDto = await userService.GetUserProfileAsync(int.Parse(userIdClaim));
    return userDto != null ? Results.Ok(userDto) : Results.NotFound(new { message = "User not found" });
}).Produces<UserDto>().Produces(401).Produces(404);

userApi.MapPut("/me", async (UpdateUserDto dto, HttpContext context, IUserService userService) =>
{
    var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userIdClaim))
        return Results.Unauthorized();

    var updatedUser = await userService.UpdateUserProfileAsync(int.Parse(userIdClaim), dto);
    return updatedUser != null ? Results.Ok(updatedUser) : Results.NotFound(new { message = "User not found" });
}).Produces<UserDto>().Produces(401).Produces(404);

app.Run();