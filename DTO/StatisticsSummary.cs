namespace pbl3.Dto;

public class StatisticSummary {
    public int TotalReports { get; set; }
    public int OpenReports { get; set; }
    public int ClosedReports { get; set; }
    public int TotalFineAmount { get; set; }
    public int TotalViolations { get; set; }
}

public class DateRangeQuery {
    required public DateOnly StartDate { get; set; }
    required public DateOnly EndDate { get; set; }
}

