using System.ComponentModel.DataAnnotations;

namespace pbl3.Models;
public class Person {
    [Required, Key]
    public string CCCD {get; set;}

    [Required]
    public string Hoten {get; set;}

    [Required]
    public string DiaChi {get; set;}

    [Required, Phone]
    public string SDT {get; set;}
}

