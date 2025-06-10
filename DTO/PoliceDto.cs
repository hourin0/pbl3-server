namespace pbl3.Dto;

public class PoliceDto {
    public string Id { get; set; } = string.Empty;
    public string CapBac { get; set; } = string.Empty;
    public string SoThe { get; set; } = string.Empty;
    public string DonVi { get; set; } = string.Empty;
    public PersonDto? Person { get; set; }
}

public class PoliceDetailDto : PoliceDto {
    public List<ReportSummaryDto> Reports { get; set; } = new();
}

public class PoliceCreateDto {
    public required string Id { get; set; }
    public required string CapBac { get; set; }
    public required string SoThe { get; set; }
    public required string DonVi { get; set; }
    public required string Pass { get; set; }
}

public class PoliceUpdateDto {
    public required string CapBac { get; set; }
    public required string SoThe { get; set; }
    public required string DonVi { get; set; }
    public string? Pass { get; set; }
}
