namespace pbl3.Models;
public class Report {
    public int Id {get; set;}
    public string PersonId {get; set;}
    public string PoliceId {get; set;}
    public string VehicleId {get; set;}
    public DateOnly NgayLap {get; set;}
    public string DiaDiem {get; set;}
    public int TongPhat {get; set;}

    public virtual Person Person {get; set;}
    public virtual Vehicle Vehicle {get; set;}
    public virtual Police Police {get; set;}
}

