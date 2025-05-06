namespace pbl3.Models;
public class Report {
    public int Id {get; set;}
    public string PersonId {get; set;}
    public string PoliceId {get; set;}
    public int VehicleId {get; set;}
    public DateOnly NgayLap;
    public string DiaDiem;
    public int TongPhat;
}

