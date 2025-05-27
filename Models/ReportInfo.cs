namespace pbl3.Models;
public class ReportInfo {
    required public int ReportId {get; set;}
    required public int ViolationId {get; set;}

    public Report? Report {get; set;}
    public Violation? Violation {get; set;}
}

