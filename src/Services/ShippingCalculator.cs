// Services/ShippingCalculator.cs  (new)
using ECommerce.Api.Interfaces.Services;
using ECommerce.Api.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Services;

public class ShippingCalculator(IOptions<OrderSettings> options) : IShippingCalculator
{
    public decimal FreeShippingThreshold => options.Value.FreeShippingAbove;

    public decimal GetFee(decimal subTotal) =>
        subTotal == 0 || subTotal >= FreeShippingThreshold ? 0 : options.Value.ShippingFee;
}