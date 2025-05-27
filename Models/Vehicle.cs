namespace pbl3.Models;
public class Type {
    public int Id {get; set;}
    required public string Ten { get; set; }

    public virtual ICollection<Vehicle> Vehicles {get; set;}
    = new List<Vehicle>();
}

public class Brand {
    public int Id {get; set;}
    required public string Ten { get; set; }

    public virtual ICollection<Vehicle> Vehicles {get; set;}
    = new List<Vehicle>();
}

public class Vehicle {
    required public string Id {get; set;}
    required public int BrandId {get; set;}
    required public int TypeId {get; set;}
    required public string OwnerId {get; set;}

    public virtual Brand? Brand {get; set;}
    public virtual Type? Type {get; set;}
    public virtual Person? Owner {get; set;}

    public virtual ICollection<Report> Reports {get; set;}
    = new List<Report>();
}

