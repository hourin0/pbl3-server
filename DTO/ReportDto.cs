namespace pbl3.Dto;

public class ReportDto {
    public int Id { get; set; }
    public string PersonId { get; set; } = string.Empty;
    public string PoliceId { get; set; } = string.Empty;
    public string VehicleId { get; set; } = string.Empty;
    public DateTime NgayLap { get; set; }
    public string DiaDiem { get; set; } = string.Empty;
    public pbl3.Models.Report.Status TrangThai { get; set; }
    public int TongPhat { get; set; }
}

public class ReportDetailDto : ReportDto {
    public PersonDto? Person { get; set; }
    public PoliceDto? Police { get; set; }
    public VehicleDto? Vehicle { get; set; }
    public List<ViolationDto> Violations { get; set; } = new();
}

public class ReportSummaryDto {
    public int Id { get; set; }
    public DateTime NgayLap { get; set; }
    public string DiaDiem { get; set; } = string.Empty;
    public pbl3.Models.Report.Status TrangThai { get; set; }
    public int TongPhat { get; set; }
    public string? PersonName { get; set; }
    public string? PoliceName { get; set; }
    public string? VehicleId { get; set; }
    public int ViolationCount { get; set; }
}

public class ReportCreateDto {
    public required string PersonId { get; set; }
    public required string PoliceId { get; set; }
    public required string VehicleId { get; set; }
    public required DateTime NgayLap { get; set; }
    public required string DiaDiem { get; set; }
    public pbl3.Models.Report.Status TrangThai { get; set; } = pbl3.Models.Report.Status.Open;
    public int TongPhat { get; set; } = 0;
}

public class ReportUpdateDto {
    public required DateTime NgayLap { get; set; }
    public required string DiaDiem { get; set; }
    public required pbl3.Models.Report.Status TrangThai { get; set; }
    public int TongPhat { get; set; }
}
