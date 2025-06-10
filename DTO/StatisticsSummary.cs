namespace pbl3.Dto;

public class StatisticSummary {
    public int TotalReports { get; set; }
    public int OpenReports { get; set; }
    public int ClosedReports { get; set; }
    public int TotalFineAmount { get; set; }
    public int TotalViolations { get; set; }
}

public class DateRangeQuery {
    required public DateTime StartDate { get; set; }
    required public DateTime EndDate { get; set; }
}

public class ReportFilterQuery {
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public pbl3.Models.Report.Status? PaymentStatus { get; set; }
    public long? Timestamp { get; set; }
}

public class FilteredStatistics {
    public int TotalReports { get; set; }
    public int PaidReports { get; set; }
    public int UnpaidReports { get; set; }
    public int TotalFineAmount { get; set; }
    public int TotalViolations { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public pbl3.Models.Report.Status? PaymentStatus { get; set; }
}

