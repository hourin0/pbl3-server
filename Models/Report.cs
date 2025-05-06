using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pbl3.Models;
public class Report {
    [Key]
    public int Id {get; set;}

    [Required, ForeignKey("Person")]
    public int PersonId {get; set;}

    [Required, ForeignKey("Police")]
    public int PoliceId {get; set;}

    [Required, ForeignKey("Vehicle")]
    public int VehicleId {get; set;}

    [Required]
    public DateOnly NgayLap;

    [Required]
    public string DiaDiem;

    [Required]
    public int TongPhat;
}

