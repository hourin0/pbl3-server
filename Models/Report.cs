namespace pbl3.Models;
public class Report {
    public enum Status {
        Open,   // Chua nop tien.
        Closed, // Da nop tien.
    };

    public int Id {get; set;}
    required public string PersonId {get; set;}
    required public string PoliceId {get; set;}
    required public string VehicleId {get; set;}
    required public DateTime NgayLap {get; set;}
    public DateTime? NgayNopPhat {get; set;}
    required public string DiaDiem {get; set;}
    required public Status TrangThai {get; set;}
    public int TongPhat {get; set;}

    public virtual Person? Person {get; set;}
    public virtual Vehicle? Vehicle {get; set;}
    public virtual Police? Police {get; set;}
    public virtual ICollection<ReportInfo> ReportInfos {get; set;}
    = new List<ReportInfo>();
}

