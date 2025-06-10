namespace pbl3.Dto;

public class ViolationDto {
    public int Id { get; set; }
    public string MoTa { get; set; } = string.Empty;
    public int MucPhat { get; set; }
    public int DiemTru { get; set; }
}

public class ViolationDetailDto : ViolationDto {
    public List<ReportSummaryDto> Reports { get; set; } = new();
}

public class ViolationCreateDto {
    public required string MoTa { get; set; }
    public required int MucPhat { get; set; }
    public required int DiemTru { get; set; }
}

public class ViolationUpdateDto {
    public required string MoTa { get; set; }
    public required int MucPhat { get; set; }
    public required int DiemTru { get; set; }
}

public class ReportInfoDto {
    public int Id { get; set; }
    public int ReportId { get; set; }
    public int ViolationId { get; set; }
    public ViolationDto? Violation { get; set; }
    public ReportSummaryDto? Report { get; set; }
}

public class ReportInfoCreateDto {
    public required int ReportId { get; set; }
    public required int ViolationId { get; set; }
}
