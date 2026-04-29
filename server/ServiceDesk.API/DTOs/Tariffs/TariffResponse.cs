namespace ServiceDesk.API.DTOs.Tariffs;

public record TariffResponse(int Id, string Name, string Description, decimal Price, bool IsActive);
