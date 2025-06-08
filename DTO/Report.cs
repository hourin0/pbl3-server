namespace pbl3.Dto;
public class ReportDto {
    // This info will not include Person, Police and Vehicle.
    required public ICollection<Models.ReportInfo> Infos {get; set;}
    required public Models.Person Person {get; set;}
    required public Models.Police Police {get; set;}
    required public Models.Vehicle Vehicle {get; set;}
    required public int TongPhat {get; set;}
}

