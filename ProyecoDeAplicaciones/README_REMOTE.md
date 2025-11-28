INSTRUCTIONS FOR REMOTE BACKEND (generated)

1) Backend:
   - Folder: ProyecoDeAplicaciones_Backend
   - Edit appsettings.json connection string.
   - From that folder run:
       dotnet restore
       dotnet tool install --global dotnet-ef
       dotnet ef migrations add Init
       dotnet ef database update
       dotnet run
   - Publish to Azure App Service from Visual Studio (Publish -> Azure -> App Service).

2) MAUI App:
   - Update Services.ApiService base URL in MauiProgram.cs (replace https://<YOUR_API_URL>).
   - The app keeps SQLite local. To use remote, call ApiService methods (examples created).
   - Build and deploy MAUI app.

This package was generated automatically. Verify and adapt connection strings and secrets before publishing.