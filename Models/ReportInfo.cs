using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pbl3.Models;
public class ReportInfo {
    [Key, ForeignKey("Report")]
    public int ReportId {get; set;}

    [Key, ForeignKey("Violation")]
    public int ViolationId {get; set;}
}

