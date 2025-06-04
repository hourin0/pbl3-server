namespace pbl3.Dto;

public class LoginRequest {
    required public string PoliceId { get; set; }
    required public string Password { get; set; }
}

public class LoginResponse {
    required public string Token {get; set;}
    required public string Id { get; set; }
    required public string HoTen { get; set; }
    required public string CapBac { get; set; }
    required public string DonVi { get; set; }
    public DateTime LoginTime {get; set;}
    public DateTime ExpirationTime {get; set;}
}

