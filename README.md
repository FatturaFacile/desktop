# FatturaFacile ERP Desktop

[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF%20XAML-blue?logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/wpf/)
[![SQLite](https://img.shields.io/badge/Database-SQLite%20(Offline--First)-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Syncfusion](https://img.shields.io/badge/Controls-Syncfusion%20WPF-orange)](https://www.syncfusion.com/wpf-controls)

FatturaFacile is a Windows desktop ERP application for small and medium businesses, accountants, and freelancers operating in Switzerland and Italy. It combines invoicing and accounting workflows with payroll, VAT, inventory, purchasing, field service, project management, manufacturing, and other operational modules in an offline-first WPF interface backed by SQLite.

> **Development status:** the application is under active development and has not reached a stable release.

## Key Features

- **Invoicing for CH and IT:** Swiss QR-bill data and Italian FatturaPA XML generation, with country-specific VAT, rounding, withholding, split-payment, reverse-charge, and stamp-duty handling.
- **Accounting and finance:** chart of accounts, journal and ledger workflows, bank reconciliation, assets, receivables, supplier fulfilment, and VAT/compliance views.
- **Payroll and working time:** Swiss and Italian payroll previews, with working-time, payroll settings, certificates, and holiday data.
- **Sales and purchasing:** contacts, products, invoices, rebates, purchase fulfilment, receivables, and customer lifecycle workflows.
- **Operations and inventory:** manufacturing workbench, work orders, field service, maintenance, equipment history, helpdesk, physical inventory, and shop-floor synchronization.
- **Planning and reporting:** project portfolio and EVM, resource planning, SLA monitoring, analytical accounting, executive decision support, and document/PDF/export views.
- **Desktop security and tenancy:** first-run setup and password sign-in, tenant switching, Windows Hello integration, local credential protection, and SQLite field/database protection components.
- **Optional synchronization:** synchronization and Copilot integration can use an external API, but local operation remains available with synchronization disabled.
- **Localization:** English, Italian, French, and German resource files are included.

## Architecture and Tech Stack

The repository contains a single WPF executable project and one xUnit test project. The solution is organized around Clean Architecture boundaries documented in [ARCHITECTURE.md](ARCHITECTURE.md), with Domain, Application, Infrastructure, and WPF responsibilities supplied through project NuGet references:

- **Presentation:** WPF on Windows, XAML views, the Syncfusion WPF control library, and CommunityToolkit.Mvvm with MVVM view models.
- **Application:** MediatR-style CQRS, validation, mappings, country strategies, and application contracts from `FatturaFacile.Application`.
- **Infrastructure:** EF Core and SQLite persistence, tenant scoping/interceptors, Windows Hello, field encryption, synchronization, reporting/export, and adapters from `FatturaFacile.Infrastructure`.
- **Domain:** POCO entities, country and status enums, tenant interfaces, and value records from `FatturaFacile.Domain`.
- **Desktop framework:** .NET 11, Microsoft Generic Host dependency injection, and Windows targeting for builds at least `19041`.
- **Main UI dependency:** Syncfusion WPF 35.2.17, including charts, grids, Gantt, PDF viewer/export, inputs, shared controls, tools, and FluentDark themes.
- **Testing:** xUnit 2.9.3, Microsoft.NET.Test.Sdk, Moq, EF Core InMemory, and Coverlet.

The current source checkout does not contain the Domain, Application, or Infrastructure projects; it consumes their NuGet packages at version `1.0.1-preview.101`. The desktop project is the presentation and bootstrapping project at `src/FatturaFacile.Wpf`.

Database files use SQLite. The ERP database is `fattura-facile.sqlite` in the local application data area, and the manufacturing database is `fattura-facile-manufacturing.sqlite` beside it.

## Prerequisites

- **Operating system:** Windows 10 build 19041 or later, or Windows 11.
- **.NET SDK:** the exact SDK configured by [global.json](global.json) is `11.0.101`, with `latestFeature` roll-forward.
- **Build target:** `net11.0-windows10.0.19041.0`, with `win-x64`, `win-x86`, and `win-arm64` runtime identifiers in the desktop project.
- **IDE:** Visual Studio 2026 or Visual Studio 2022 17.12+, JetBrains Rider 2024.3+, or VS Code with C# tooling.
- **Git:** required for cloning and Git contributions.
- **Windows Hello:** hardware or Windows PIN support is required by the application's authentication flow in release builds.
- **Optional:** a Syncfusion license key for licensed builds, an external API for synchronization/Copilot, and Inno Setup for building the Windows installer.

No external database server is required. Optional external services are not enabled by the default configuration.

## Getting Started

The examples use PowerShell.

1. Clone the repository and enter it:

   ```powershell
   git clone https://github.com/FatturaFacile/desktop.git
   cd desktop
   ```

2. Restore the solution dependencies:

   ```powershell
   dotnet restore FatturaFacile.slnx
   ```

3. Optionally initialize and set development user secrets:

   ```powershell
   dotnet user-secrets init --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   dotnet user-secrets set "Syncfusion:LicenseKey" "YOUR_LICENSE_KEY" --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   dotnet user-secrets set "Sync:BaseUrl" "https://YOUR_OPTIONAL_API/" --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   dotnet user-secrets set "Copilot:BaseUrl" "https://YOUR_OPTIONAL_API/api/" --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   dotnet user-secrets set "Copilot:AccessToken" "YOUR_OPTIONAL_ACCESS_TOKEN" --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   ```

   Secret names use double underscores for environment variables, such as `Syncfusion__LicenseKey`.

4. Build the solution:

   ```powershell
   dotnet build FatturaFacile.slnx --configuration Release
   ```

5. Run the desktop application:

   ```powershell
   dotnet run --project src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj
   ```

   On the first launch, the application creates the local database and displays first-run administrator setup. Later launches require local sign-in.

### Configuration

The desktop configuration template is [src/FatturaFacile.Wpf/appsettings.json](src/FatturaFacile.Wpf/appsettings.json). Its supported settings are:

| Setting | Environment-variable form | Default | Purpose |
| --- | --- | --- | --- |
| `Sync:BaseUrl` | `Sync__BaseUrl` | empty | Optional API base URL for synchronization |
| `Sync:IntervalSeconds` | `Sync__IntervalSeconds` | `300` | Synchronization interval |
| `Copilot:BaseUrl` | `Copilot__BaseUrl` | empty | Optional Copilot API base URL |
| `Copilot:AccessToken` | `Copilot__AccessToken` | empty | Optional Copilot bearer token |
| `Syncfusion:LicenseKey` | `Syncfusion__LicenseKey` | empty | Syncfusion license key |

Leave optional URLs empty to keep synchronization and Copilot unavailable. Italian SDI transmission also supports a folder queue or HTTP intermediary; see [docs/SDI-Intermediario.md](docs/SDI-Intermediario.md). Manufacturing uses a separate offline SQLite store and an optional API outbox, documented in [docs/manufacturing-offline-sync.md](docs/manufacturing-offline-sync.md).

There is no `.env.example` file in the repository.

### Build an Installer

The release workflow publishes a self-contained `win-x64` build and uses Inno Setup. To build locally after creating the publish output:

```powershell
dotnet publish src/FatturaFacile.Wpf/FatturaFacile.Wpf.csproj `
  --configuration Release `
  --runtime win-x64 `
  --self-contained true
choco install innosetup -y
$env:VERSION = "1.0.0"
ISCC installer\FatturaFacile.iss
```

The generated installer is written to `installer\Output`.

## Testing and CI

Run the complete xUnit test project:

```powershell
dotnet test FatturaFacile.slnx --configuration Release
```

To mirror the CI test invocation:

```powershell
dotnet test --configuration Release --no-build --collect:"XPlat Code Coverage" --results-directory TestResults --logger trx
```

The test suite includes unit, integration-style SQLite, security, tenant-isolation, invoicing, payroll, manufacturing, synchronization, and view-model coverage under `tests/FatturaFacile.UnitTests`.

GitHub Actions include:

- **CI:** builds the solution, runs tests, collects Coverlet coverage, uploads TRX/Cobertura artifacts, and runs ReSharper InspectCode on Windows runners.
- **Qodana:** runs the configured JetBrains Qodana scan and uploads SARIF results.
- **Release:** builds and publishes a `win-x64` installer when a `v*` tag is pushed.
- **Publish NuGet:** packs available projects and publishes with NuGet trusted publishing from tags or `dev`.
- **main-source:** requires pull requests targeting `main` to come from the repository's `dev` branch.
- **Telegram:** sends push, pull-request, and issue notifications through the organization reusable workflow.
- **Dependabot:** manages grouped NuGet and GitHub Actions updates weekly.

## Project Structure

```text
FatturaFacile/
├── src/FatturaFacile.Wpf/       WPF executable, XAML views, view models, services, localization, and startup
├── tests/FatturaFacile.UnitTests/
│                                xUnit tests and test data
├── assets/                      Icons and Shared StyleCop configuration
├── docs/                        Architecture notes and integration/offline synchronization documentation
├── installer/                   Inno Setup installer script
├── .github/workflows/           CI, release, NuGet, security, and notification workflows
├── FatturaFacile.slnx           Solution definition
├── Directory.Build.props        Shared build, analyzer, and package settings
├── global.json                  Required .NET SDK configuration
└── src/FatturaFacile.Wpf/appsettings.json
                                 Desktop runtime configuration template
```

The main implementation areas are:

- `src/FatturaFacile.Wpf/Views/` for XAML screens.
- `src/FatturaFacile.Wpf/ViewModels/` for MVVM state and commands.
- `src/FatturaFacile.Wpf/Services/` for shell and platform adapters.
- `src/FatturaFacile.Wpf/Localization/` for localized resources.
- `src/FatturaFacile.Wpf/Styles/` and `Themes/` for WPF styling.

## License and Contributing

FatturaFacile is distributed under the [MIT License](LICENSE).

Please read [CONTRIBUTING.md](CONTRIBUTING.md) for the repository's architectural rules, coding standards, development setup, and pull-request workflow. Additional implementation guidance is available in [ARCHITECTURE.md](ARCHITECTURE.md) and [COMPLIANCE.md](COMPLIANCE.md).
