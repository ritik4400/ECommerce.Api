// Interfaces/Services/IShippingCalculator.cs
namespace ECommerce.Api.Interfaces.Services;

public interface IShippingCalculator
{
    decimal FreeShippingThreshold { get; }
    decimal GetFee(decimal subTotal);
}