using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pbl3.Models;
public class Police {
    [Key, ForeignKey("Person")]
    public int Id {get; set;}

    [Required]
    public string CapBac {get; set;}

    [Required]
    public string SoThe {get; set;}
    [Required]
    public string DonVi {get; set;}
}

