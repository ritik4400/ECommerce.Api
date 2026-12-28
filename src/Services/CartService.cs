// Services/CartService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;

namespace ECommerce.Api.Services;

public class CartService(
    ICartRepository carts,
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IShippingCalculator shipping) : ICartService
{
    private const int MaxQuantity = 10;

    public async Task<CartResponse> GetAsync(Guid userId, CancellationToken ct) =>
        ToResponse(await carts.GetByUserIdAsync(userId, ct));

    public async Task<QuoteResponse> GetQuoteAsync(Guid userId, CancellationToken ct)
    {
        var subTotal = (await GetAsync(userId, ct)).SubTotal;
        var fee = shipping.GetFee(subTotal);
        return new(subTotal, fee, subTotal + fee, shipping.FreeShippingThreshold);
    }

    public async Task<CartResponse> AddItemAsync(Guid userId, AddCartItemRequest request, CancellationToken ct)
    {
        var product = await products.GetByIdAsync(request.ProductId, ct);
        if (product is not { IsActive: true, Category.IsActive: true })
            throw new NotFoundException("Product not found.");

        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            carts.Add(cart);
        }

        var item = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);
        var quantity = (item?.Quantity ?? 0) + request.Quantity;
        EnsureQuantityAllowed(product, quantity);

        if (item is null)
            cart.Items.Add(new CartItem { ProductId = product.Id, Product = product, Quantity = quantity });
        else
            item.Quantity = quantity;

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(cart);
    }

    public async Task<CartResponse> UpdateItemAsync(
        Guid userId, Guid productId, int quantity, CancellationToken ct)
    {
        var (cart, item) = await FindItemAsync(userId, productId, ct);
        EnsureQuantityAllowed(item.Product, quantity);
        item.Quantity = quantity;

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(cart);
    }

    public async Task<CartResponse> RemoveItemAsync(Guid userId, Guid productId, CancellationToken ct)
    {
        var (cart, item) = await FindItemAsync(userId, productId, ct);
        cart.Items.Remove(item);

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(cart);
    }

    public async Task ClearAsync(Guid userId, CancellationToken ct)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null) return;

        cart.Items.Clear();
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<(Cart Cart, CartItem Item)> FindItemAsync(Guid userId, Guid productId, CancellationToken ct)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new NotFoundException("Item is not in your cart.");
        return (cart!, item);
    }

    private static void EnsureQuantityAllowed(Product product, int quantity)
    {
        if (quantity > MaxQuantity)
            throw new ConflictException($"You can buy up to {MaxQuantity} of one product.");
        if (quantity > product.StockQuantity)
            throw new ConflictException($"Only {product.StockQuantity} in stock.");
    }

    private static CartResponse ToResponse(Cart? cart)
    {
        var items = (cart?.Items ?? [])
            .OrderBy(i => i.CreatedAt)
            .Select(i => new CartItemResponse(
                i.ProductId,
                i.Product.Name,
                i.Product.Slug,
                i.Product.Images.OrderBy(x => x.DisplayOrder).Select(x => x.Url).FirstOrDefault(),
                i.Product.Price,
                i.Quantity,
                i.Product.Price * i.Quantity,
                i.Product.IsActive && i.Product.Category.IsActive && i.Product.StockQuantity >= i.Quantity))
            .ToList();

        return new CartResponse(items, items.Where(i => i.IsAvailable).Sum(i => i.LineTotal));
    }
}