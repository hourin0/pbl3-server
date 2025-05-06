namespace pbl3.Models;
public class Report {
    public int Id {get; set;}
    public int PersonId {get; set;}
    public int PoliceId {get; set;}
    public int VehicleId {get; set;}
    public DateOnly NgayLap;
    public string DiaDiem;
    public int TongPhat;
}

