namespace pbl3.Models;
public class Person {
    required public string CCCD {get; set;}
    required public string HoTen {get; set;}
    required public string DiaChi {get; set;}
    required public string SDT {get; set;}

    public virtual ICollection<Report> Reports {get; set;}
    = new List<Report>();

    public virtual ICollection<Vehicle> Vehicles {get; set;}
    = new List<Vehicle>();
}

