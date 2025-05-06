namespace pbl3;
public class Seed {
    public static void Database(ToLam db)
    {
        db.Database.EnsureCreated();

        db.Add(new Models.Type() { Ten = "Xe may" });
        db.Add(new Models.Type() { Ten = "Xe o to" });
        db.Add(new Models.Type() { Ten = "Xe tai" });
        db.Add(new Models.Type() { Ten = "Xe container" });
        db.Add(new Models.Type() { Ten = "Xe tang" });

        db.SaveChanges();
    }
}

