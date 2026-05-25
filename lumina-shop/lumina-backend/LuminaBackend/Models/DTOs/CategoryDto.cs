namespace LuminaBackend.Models.DTOs;

public record CategoryDto(
    int Id,
    string Name,
    string Description,
    string ImageUrl,
    int DisplayOrder,
    int ProductCount
);

public record CategoryListDto(
    int Id,
    string Name,
    string ImageUrl,
    int ProductCount
);
