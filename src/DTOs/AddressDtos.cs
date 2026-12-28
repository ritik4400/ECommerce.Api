// DTOs/AddressDtos.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record AddressRequest(
    [Required, StringLength(100)] string FullName,
    [Required, Phone, StringLength(20)] string PhoneNumber,
    [Required, StringLength(200)] string Line1,
    [StringLength(200)] string? Line2,
    [Required, StringLength(100)] string City,
    [Required, StringLength(100)] string State,
    [Required, StringLength(12)] string PostalCode,
    [Required, StringLength(100)] string Country,
    bool IsDefault);

public record AddressResponse(
    Guid Id, string FullName, string PhoneNumber, string Line1, string? Line2,
    string City, string State, string PostalCode, string Country, bool IsDefault);