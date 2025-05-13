namespace pbl3.Models;
public class Type {
    public int Id {get; set;}
    public string Ten { get; set; }
}

public class Brand {
    public int Id {get; set;}
    public string Ten { get; set; }
}

public class Vehicle {
    public string Id {get; set;}
    public int BrandId {get; set;}
    public int TypeId {get; set;}
    public int OwnerId {get; set;}
}

