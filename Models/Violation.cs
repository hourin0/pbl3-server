namespace pbl3.Models;
public class Violation {
    public int Id {get; set;}
    required public string MoTa {get; set;}
    required public int MucPhat {get; set;}
    required public int DiemTru {get; set;}

    public virtual ICollection<ReportInfo> ReportInfos {get; set;}
    = new List<ReportInfo>();
}

