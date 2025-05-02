using System.ComponentModel.DataAnnotations;

namespace pbl3.Models;
public class Type {
    [Required, Key]
    public int Id {get; set;}

    [Required]
    public string Ten { get; set; }
}

public class Brand {
    [Required, Key]
    public int Id {get; set;}

    [Required]
    public string Ten { get; set; }
}

