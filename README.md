# DVLD Web

Web version of the Driving & Vehicle License Department (DVLD) system. It reuses the business and data access layers of the [desktop application](https://github.com/M-Kamal33/DVLD-Project).

## Stack
- ASP.NET Core Web API (.NET 10), cookie authentication
- Web interface in HTML, CSS and JavaScript (Arabic and English), served by the API
- ADO.NET and SQL Server
- Automated API and browser tests with GitHub Actions

## Features
People, users, license applications, vision, written and street tests, and license issue, renewal, replacement, detention, release and international licenses.

## Run
1. Create the database by running `Database/DVLD.sql`. If you already have a `DVLD` database from the desktop app, run `Database/upgrade_missing_objects.sql` instead.
2. Store your connection string outside the code:
   `dotnet user-secrets set "ConnectionStrings:DVLD" "Server=.;Database=DVLD;Integrated Security=True;" --project DVLD.Api`
3. `dotnet run --project DVLD.Api`, then open http://localhost:5080
4. Sample login: `Msaqer77` / `12345`

The interactive API reference is at http://localhost:5080/swagger.

## Limitations
This is a learning project for local use. Passwords are stored as plain text and every signed-in user has full access, so do not expose it to the internet.

**Developed by Mohammed Al Shaqaa**
