namespace pbl3;
public class Connect {
    public Connect()
    {
        str = Environment.GetEnvironmentVariable("HR_CON");
        if (str != null)
            return;

        server = Environment
            .GetEnvironmentVariable("HR_SERVER") ?? "localhost";
        database = Environment.GetEnvironmentVariable("HR_DATABASE");
        user = Environment.GetEnvironmentVariable("HR_USER");
        pass = Environment.GetEnvironmentVariable("HR_PASS");
    }

    public bool is_valid()
    {
        return database != null && user != null && pass != null;
    }

    // Returns string can be used for connection.
    override public string ToString()
    {
        if (str != null)
            return str;

        return "Server=" + server + ";Database=" + database
            + ";User ID=" + user + ";Password=" + pass + ";";
    }

    string? server, database, user, pass;
    string? str;
}

