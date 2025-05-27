namespace pbl3;
public class Seed {
    public static void Database(ToLam db)
    {
        db.Database.EnsureCreated();

        db.Add(new Models.Type() { Ten = "Xe may" });
        db.Add(new Models.Type() { Ten = "Xe o to" });
        db.Add(new Models.Type() { Ten = "Xe tai" });
        db.Add(new Models.Type() { Ten = "Xe container" });
        db.Add(new Models.Type() { Ten = "May bay truc thang" });
        db.Add(new Models.Type() { Ten = "Dive bomber" });
        db.Add(new Models.Type() { Ten = "Xe tang" });

        db.Add(new Models.Brand() { Ten = "Honda" });
        db.Add(new Models.Brand() { Ten = "Toyota"});

        db.Add(new Models.Violation {
            MoTa = "Khung bo",
            MucPhat = 900000000,
            DiemTru = 10
        });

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

    public static string Name(Random r)
    {
        string first_name = _first_names[r.Next(_first_names.Length)];
        string last_name = _last_names[r.Next(_last_names.Length)];

        int part_count = r.Next(2, 5);

        // History buffer to avoid repeating characters in name.
        HashSet<int> hist = new HashSet<int>();

        List<string> name = new List<string>{ last_name };
        for (int i=1; i<part_count-1; i++) {
            int rand;
            do {
                rand = r.Next(_middle_names.Length);
            } while (!hist.Add(rand));

            string middle_name = _middle_names[rand];
            name.Add(middle_name);
        }
        name.Add(first_name);

        return String.Join(" ", name);
    }

    public static Models.Person Person(Random r)
    {
        return new Models.Person {
            CCCD = CitizenId(r),
            HoTen = Name(r),
            DiaChi = "Da Nang",
            SDT = "0000000000",
        };
    }

    private static string[] _last_names = new string[] {
        "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan",
        "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương",
        "Lý", "Đào", "Mai", "Trịnh"
    };

    private static string[] _middle_names = new string[] {
        "Văn", "Thị", "Hữu", "Đức", "Hoàng", "Minh", "Quang",
        "Thành", "Thanh", "Tuấn", "Công", "Xuân", "Hồng", "Thị",
        "Ngọc", "Quốc", "Anh", "Đình", "Đức", "Thu", "Phương",
        "Hải", "Viết", "Kim", "Trọng", "Tấn"
    };

    private static string[] _first_names = new string[] {
        "An", "Bình", "Cường", "Dũng", "Em", "Phúc", "Giang", "Hà",
        "Hải", "Hưng", "Khoa", "Linh", "Minh", "Nam", "Phong", "Quân",
        "Sơn", "Thắng", "Tú", "Uy", "Việt", "Xuân", "Yến", "Anh",
        "Bảo", "Châu", "Duy", "Đạt", "Huy", "Khánh", "Lâm", "Mai",
        "Nhung", "Phương", "Quỳnh", "Thảo", "Uyên"
    };
}

