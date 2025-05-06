# PBL3 server (backend) part
## Requirements
Working computer with MySQL/MariaDB installed.

## Build instructions
```
dotnet build
```
If you're missing anything, `dotnet` will tell. Code is always compiled
before pushing and is guaranteed to not fail during compilation.

## Running
Instead of using a config file, this program uses global variables to
connect to the DB.
- `HR_CON`: if this is defined, its value will be used as connection
string, and all other options are ignored.
- `HR_SERVER`: defaulted to localhost.
- `HR_DATABASE`: database name.
- `HR_USER` and `HR_PASS`: username and password to log into the database.

If running for the first time without a DB, also use `HR_DB_MODE=seed`
to create and seed the database (inserting random rows).

For example,
```
HR_CON="your MySQL connection string" HR_DB_MODE=seed dotnet run
```
then
```
HR_CON="your MySQL connection string" dotnet run
```

