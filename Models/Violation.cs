using System.ComponentModel.DataAnnotations;

namespace pbl3.Models;
public class Violation {
    [Key]
    public int Id {get; set;}

    [Required]
    public string MoTa {get; set;}

    [Required]
    public int MucPhat {get; set;}

    [Required]
    public int DiemTru {get; set;}
}

