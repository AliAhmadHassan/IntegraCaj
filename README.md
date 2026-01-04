# IntegraCaj

Legacy backoffice automation for Itau Bank CAJ.
This Windows desktop app logs into the CAJ portal, navigates the terminal screens,
extracts contract and delinquency data, and persists structured results to SQL Server.

The goal was to remove manual copy/paste work from analysts and turn repetitive CAJ
consultas into a reliable batch process.

## Highlights
- End-to-end automation of CAJ terminal screens (CAJD/F, CAJD/G, CAJD/V) using IE COM interop.
- Structured parsing of fixed-width screen output into DTOs (Contrato, Parcela, Garantia).
- Layered architecture (UI -> BLL -> DAL -> DTO) with clear separation of concerns.
- Database persistence through stored procedures and reflection-based parameter mapping.
- XML serialization of contract data for downstream systems.

## Architecture
The solution is split into five projects:

- `IntegraCaj.UI`: WinForms launcher and operator controls (Processar/Login).
- `IntegraCaj.BLL`: Business logic and automation flow (browser attach, navigation, parsing).
- `IntegraCaj.DAL`: SQL Server access via stored procedures (select/insert/update).
- `IntegraCaj.DTO`: Data transfer objects representing CAJ entities and results.
- `IntegraCAJ.Contratos`: WCF contract interface for service-based integration.

This keeps UI concerns isolated from automation rules and data persistence, and
allows the DTOs to be reused across layers or services.

## How the automation works
1. Opens Internet Explorer and logs into the CAJ portal.
2. Navigates to the terminal URL and submits operation + contract numbers.
3. Reads terminal screens, waits for document completion, and handles navigation
   with PF keys (via scripts and SendKeys).
4. Parses fixed-position text into typed objects (Contrato, Parcelas, Garantias).
5. Writes results and "last screen" snapshots back to SQL Server.

## Tech stack
- C# / .NET Framework 2.0
- WinForms UI
- COM interop: `SHDocVw` + `MSHTML` (IE automation)
- Windows API calls (`user32.dll`) for focus, keys, and mouse control
- SQL Server + stored procedures
- XML serialization for output

## Configuration
The app expects an `App.config` with connection strings and CAJ credentials.
Do not commit real credentials to GitHub.

Example:
```xml
<connectionStrings>
  <add name="IntegraCajConnectionString"
       connectionString="Data Source=SERVER;Initial Catalog=IntegraCaj;User ID=USER;Password=PASSWORD"
       providerName="System.Data.SqlClient"/>
</connectionStrings>
<appSettings>
  <add key="application.Caj.Usuario" value="YOUR_USER"/>
  <add key="application.Caj.Senha" value="YOUR_PASSWORD"/>
  <add key="application.Robo" value="1"/>
</appSettings>
```

## Build and run
- Open `IntegraCaj.sln` in Visual Studio 2010 or newer.
- Target: .NET Framework 2.0, x86.
- Run the `IntegraCaj.UI` project.

## Project structure
```
IntegraCaj.UI/        WinForms UI
IntegraCaj.BLL/       Automation + business rules
IntegraCaj.DAL/       SQL Server integration
IntegraCaj.DTO/       Data transfer objects
IntegraCAJ.Contratos/ WCF service contract
```

## Notes for recruiters
This is a legacy automation project that integrates directly with a bank backoffice
terminal, handling screen navigation, synchronization, and parsing. It demonstrates:

- Practical automation with legacy systems (IE/terminal interfaces).
- Careful parsing of fixed-width output into structured data models.
- Layered architecture and data-driven design.
- Real-world data persistence with stored procedures and DTO mapping.
