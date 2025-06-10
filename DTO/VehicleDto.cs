namespace pbl3.Dto;

public class VehicleDto {
    public string Id { get; set; } = string.Empty;
    public int BrandId { get; set; }
    public int TypeId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? TypeName { get; set; }
    public string? OwnerName { get; set; }
}

public class VehicleDetailDto : VehicleDto {
    public PersonDto? Owner { get; set; }
    public BrandDto? Brand { get; set; }
    public TypeDto? Type { get; set; }
    public List<ReportSummaryDto> Reports { get; set; } = new();
}

public class VehicleCreateDto {
    public required string Id { get; set; }
    public required int BrandId { get; set; }
    public required int TypeId { get; set; }
    public required string OwnerId { get; set; }
}

public class VehicleUpdateDto {
    public required int BrandId { get; set; }
    public required int TypeId { get; set; }
    public required string OwnerId { get; set; }
}

public class BrandDto {
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
}

public class TypeDto {
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
}
