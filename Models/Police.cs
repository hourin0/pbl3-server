namespace pbl3.Models;
public class Police {
    public string Id {get; set;}
    public string CapBac {get; set;}
    public string SoThe {get; set;}
    public string DonVi {get; set;}

    public virtual Person Person {get; set;}
    public virtual ICollection<Report> Reports {get; set;}
}

