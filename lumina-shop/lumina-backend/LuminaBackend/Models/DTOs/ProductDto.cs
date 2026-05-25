namespace LuminaBackend.Models.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    int CategoryId,
    string CategoryName,
    decimal Price,
    int Brightness,
    int Wattage,
    string ColorTemperature,
    string ImageUrl,
    int Stock,
    bool IsActive
);

public record ProductListDto(
    int Id,
    string Name,
    string CategoryName,
    decimal Price,
    int Brightness,
    string ImageUrl,
    bool InStock
);

public record ProductFilterDto(
    string? SearchTerm = null,
    int? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MinBrightness = null,
    int? MaxBrightness = null,
    int Page = 1,
    int PageSize = 20
);

public record PaginatedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
