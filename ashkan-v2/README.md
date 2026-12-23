# Ashkan Contract Intelligence — Frontend

The frontend requires the ASP.NET Core API for login. Start both processes; `npm run dev` alone starts only Vite.

Recommended on Windows: run `Start-Ashkan-Development.bat` from the extracted project root. It starts the API on `https://localhost:7001`, waits for the host, checks database health, and then starts Vite on `http://127.0.0.1:5173`.

Manual start:
1. Run `backend/src/Ashkan.ContractIntelligence.Api` from Visual Studio using its launch profile.
2. Open `https://localhost:7001/health`.
3. Run `npm install` and `npm run dev` in this folder.

HTTP 502 from Vite usually means the API upstream is unreachable. HTTP 503 from `/health` means the API is reachable but SQL Server is unavailable. The proxy target can be overridden with `VITE_API_PROXY_TARGET` in `.env.local`.
