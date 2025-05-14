namespace pbl3.Models;
public class ReportInfo {
    required public int ReportId {get; set;}
    required public int ViolationId {get; set;}

    required public Report Report {get; set;}
    required public Violation Violation {get; set;}
}

