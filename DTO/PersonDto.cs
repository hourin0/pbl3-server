namespace pbl3.Dto;

public class PersonDto {
    public string CCCD { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
}

public class PersonDetailDto : PersonDto {
    public List<VehicleDto> Vehicles { get; set; } = new();
    public List<ReportSummaryDto> Reports { get; set; } = new();
}

public class PersonCreateDto {
    public required string CCCD { get; set; }
    public required string HoTen { get; set; }
    public required string DiaChi { get; set; }
    public required string SDT { get; set; }
}

public class PersonUpdateDto {
    public required string HoTen { get; set; }
    public required string DiaChi { get; set; }
    public required string SDT { get; set; }
}
