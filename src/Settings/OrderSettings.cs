// Settings/OrderSettings.cs
namespace ECommerce.Api.Settings;

public class OrderSettings
{
    public decimal ShippingFee { get; set; } = 50;
    public decimal FreeShippingAbove { get; set; } = 500;
}