namespace pbl3.Models;
public class Person {
    public string CCCD {get; set;}
    public string HoTen {get; set;}
    public string DiaChi {get; set;}
    public string SDT {get; set;}

    public virtual ICollection<Report> Reports {get; set;}
}

