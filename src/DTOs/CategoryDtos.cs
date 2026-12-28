// DTOs/CategoryDtos.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record CategoryRequest(
    [Required, StringLength(100)] string Name,
    Guid? ParentCategoryId,
    bool IsActive = true);

public record CategoryResponse(Guid Id, string Name, string Slug, Guid? ParentCategoryId, bool IsActive);