using Microsoft.EntityFrameworkCore;

namespace pbl3.Services;
public class FineCalculatorService {
    public FineCalculatorService(ToLam db)
    {
        _db = db;
    }

    public async Task<int> GetFineForViolation(
        int violation,
        int vehicle)
    {
        var vio = await _db.Violations
            .FirstOrDefaultAsync(v => v.Id == violation);
        if (vio == null)
            return -1;

        var veh = await _db.Types
            .FirstOrDefaultAsync(t => t.Id == vehicle);
        if (veh == null)
            return -1;

        int fine = vio.MucPhat;
        return fine * veh.Id;
    }

    private readonly ToLam _db;
}

