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

        Random r = new Random();
        for (int i=0; i<10; i++)
            db.Add(Person(r));

        db.SaveChanges();
    }

    public static string CitizenId(Random r)
    {
        string province = "0" + (r.NextInt64(40) + 10).ToString();
        string rest = "";

        for (int i = 0; i < 9; i++)
            rest += r.Next(10).ToString();

        return province + rest;
    }

    public static Models.Person Person(Random r)
    {
        string[] first_names = {"Nanashi"};
        string[] last_names = {"Nanashi"};

        return new Models.Person {
            CCCD = CitizenId(r),

            HoTen = first_names[r.NextInt64(first_names.Length)]
                + " " + last_names[r.NextInt64(last_names.Length)],

            DiaChi = "Da Nang",
            SDT = "0000000000",
        };
    }
}

