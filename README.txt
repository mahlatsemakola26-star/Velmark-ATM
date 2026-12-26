Velmark BANK — ATM RECEIPT SIMULATION
Originally built: 2025 | Improved: 2025 | Rebuilt & Uploaded: 2026
======================================

REQUIREMENTS
- Windows 10/11
- .NET 11 SDK
- Visual Studio 2026 or Visual Studio Code
- No database installation or NuGet packages required

RUN IT
1. Extract the ZIP file to a folder, for example Desktop\ATM_Receipt_Simulation.
2. Open that folder in Visual Studio or Visual Studio Code.
3. Open a terminal in the project folder (the folder containing ATM_Receipt_Simulation.csproj).
4. Run:
       dotnet --version
   Confirm it reports an 11.x SDK.
5. Then run:
       dotnet restore
       dotnet run
6. Open this address in Chrome or Edge:
       http://localhost:5097

If port 5097 is already in use, close the other application using it or change
UseUrls in Program.cs to another free port and use that address in your browser.

Originally built: 2025 | Improved: 2026 | Uploaded:2026


WHAT THE SIMULATION DOES
- Check account balance.
- Record a simulated deposit.
- Request a withdrawal.
- Issues a receipt after an approved withdrawal.
- Shows note breakdown using R200, R100, R50 and R20 notes.
- Rejects amounts that require unavailable denominations (including R10 notes)
  or cannot be made from the supported notes.
- Enforces a maximum withdrawal of R2,000 per transaction.
- Rejects withdrawals above the available account balance.
- Updates the account balance and recent transaction history.
- Saves demo account information in atm-data.json in the project folder.
- Reset demo account returns the balance to R5,000 and clears transaction history.

IMPORTANT PROJECT RULE
This ATM DOES NOT hold or dispense cash. An approved withdrawal produces a
collection receipt. The customer takes that receipt to a participating shop,
store or bank counter to collect the cash. The receipt is a simulation receipt,
not a real payment instrument.

DEMO LOGIN
No PIN/login is included in this version because it is a service-flow prototype.
The account is a demo account ending in 4821 and starts with R5,000.

For a project demonstration only. Do not connect to real banking systems.
