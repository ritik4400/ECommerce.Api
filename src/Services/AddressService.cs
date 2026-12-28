// Services/AddressService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;

namespace ECommerce.Api.Services;

public class AddressService(IAddressRepository addresses, IUnitOfWork unitOfWork) : IAddressService
{
    private const int MaxAddresses = 10;

    public async Task<IReadOnlyList<AddressResponse>> GetAllAsync(Guid userId, CancellationToken ct) =>
        (await addresses.GetByUserAsync(userId, ct)).Select(ToResponse).ToList();

    public async Task<AddressResponse> CreateAsync(Guid userId, AddressRequest request, CancellationToken ct)
    {
        var existing = await addresses.GetByUserAsync(userId, ct);
        if (existing.Count >= MaxAddresses)
            throw new BadRequestException($"You can save up to {MaxAddresses} addresses.");

        var address = new Address { UserId = userId };
        Apply(address, request);
        address.IsDefault = existing.Count == 0 || request.IsDefault;

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (address.IsDefault) await addresses.ClearDefaultAsync(userId, address.Id, ct);
            addresses.Add(address);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct);

        return ToResponse(address);
    }

    public async Task<AddressResponse> UpdateAsync(
        Guid userId, Guid id, AddressRequest request, CancellationToken ct)
    {
        var address = await FindAsync(userId, id, ct);
        Apply(address, request);
        // A default can't be unset directly; the user picks another one instead
        address.IsDefault = address.IsDefault || request.IsDefault;

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (address.IsDefault) await addresses.ClearDefaultAsync(userId, id, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct);

        return ToResponse(address);
    }

    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var address = await FindAsync(userId, id, ct);

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            addresses.Remove(address);
            await unitOfWork.SaveChangesAsync(ct);

            if (!address.IsDefault) return;

            var next = (await addresses.GetByUserAsync(userId, ct)).FirstOrDefault();
            if (next is null) return;

            next.IsDefault = true;
            await unitOfWork.SaveChangesAsync(ct);
        }, ct);
    }

    private async Task<Address> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        await addresses.GetAsync(userId, id, ct) ?? throw new NotFoundException("Address not found.");

    private static void Apply(Address a, AddressRequest r)
    {
        a.FullName = r.FullName.Trim();
        a.PhoneNumber = r.PhoneNumber.Trim();
        a.Line1 = r.Line1.Trim();
        a.Line2 = r.Line2?.Trim();
        a.City = r.City.Trim();
        a.State = r.State.Trim();
        a.PostalCode = r.PostalCode.Trim();
        a.Country = r.Country.Trim();
    }

    private static AddressResponse ToResponse(Address a) => new(
        a.Id, a.FullName, a.PhoneNumber, a.Line1, a.Line2,
        a.City, a.State, a.PostalCode, a.Country, a.IsDefault);
}