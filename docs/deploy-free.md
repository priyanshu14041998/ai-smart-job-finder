# Put the project online for free

One free [MonsterASP.NET](https://www.monsterasp.net/ASP.NET-Freehosting/) plan runs everything, without a bank card:

| Part | Where it runs |
|---|---|
| React app | Built to static files and served by the API, so there is one address and no CORS setup |
| ASP.NET Core API | The free website (IIS, 256 MB memory, HTTPS subdomain) |
| SQL Server | The free database (1 GB) |

## First time

1. Create a free account and a free website. Choose .NET 10.
2. Create a free MSSQL database and copy its connection string.
3. Paste it over `PASTE_CONNECTION_STRING_HERE` in `deploy/appsettings.Production.json`. Git ignores this file, because it holds the live site's secrets. It looks like this:

   ```json
   {
     "ConnectionStrings": { "Default": "..." },
     "Database": { "MigrateOnStartup": true },
     "Jwt": { "Key": "at least 32 random characters" },
     "SeedAdmin": { "Email": "admin@jobfinder.local", "Password": "a strong password" },
     "Gemini": { "ApiKey": "" }
   }
   ```

4. In the website's settings, turn on Web Deploy and download the publish settings file.
5. Install [Web Deploy](https://www.iis.net/downloads/microsoft/web-deploy) if needed, then run:

   ```powershell
   powershell -ExecutionPolicy Bypass -File deploy\deploy.ps1 -PublishSettings "$HOME\Downloads\<file>.publishSettings"
   ```

The first start creates the tables and the administrator, then imports the jobs in the background within a few minutes.

## Later updates

Run the command from step 5 again. Uploaded resumes and the database are kept.

## Good to know

- Everyone who registers uses the same Gemini key, so visitors can use up its free quota. Leave `ApiKey` empty to turn the AI off.
- The host archives free sites that are unused for 6 months.
- If the site restarts often, it is probably over the memory limit. Set `"JobSync": { "Enabled": false }` after the first import.

## Alternative without any account

Double-click `deploy/go-live.cmd`. It runs a separate copy of the site on this PC, with its own database (`JobFinder_Live`), and gives it a public address through a free Cloudflare quick tunnel. The window shows the link once it works, which can take up to 15 minutes.

- The site is online only while that window is open, the PC is on and connected to the internet.
- The link changes at every start, and Cloudflare offers these links for testing, without any guarantee.
- It needs `deploy/tools/cloudflared.exe`, from the [official releases](https://github.com/cloudflare/cloudflared/releases).
