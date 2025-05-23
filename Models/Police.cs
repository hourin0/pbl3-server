namespace pbl3.Models;
public class Police {
    required public string Id {get; set;}
    required public string CapBac {get; set;}
    required public string SoThe {get; set;}
    required public string DonVi {get; set;}
    required public string Pass {get; set;}

    required public virtual Person Person {get; set;}
    public virtual ICollection<Report> Reports {get; set;}
    = new List<Report>();
}

