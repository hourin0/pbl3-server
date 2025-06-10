using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MiyakoController : ControllerBase {
    public MiyakoController(
        ToLam db,
        Services.FineCalculatorService fine)
    {
        _db = db;
        _fine = fine;
    }

    [HttpGet("purge")]
    public async Task<int> PurgeReports()
    {
        int count = 0;

        // Remove Reports without associated ReportInfo here.

        return count;
    }

    [HttpGet("recalc")]
    public async Task<int> RecalcFine()
    {
        int count = 0;

        // Recalulate fine amount for all reports here.

        return count;
    }

    private ToLam _db;
    private Services.FineCalculatorService _fine;
}

