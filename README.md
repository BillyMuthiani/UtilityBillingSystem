# Utility Billing System

A VB.NET Windows Forms project for a university utility-billing application covering water and electricity usage.

## Project

- Solution: `UtilityBillingSystem.slnx`
- Project: `UtilityBillingSystem/UtilityBillingSystem.vbproj`
- Framework: `net10.0-windows`
- Language: VB.NET
- UI: Windows Forms

The project currently includes splash and login screens, a dashboard, billing estimates, in-memory budget/expenditure tracking, and a Debug-only development preview launcher. Database selection has not been confirmed, so the application does not connect to a database or persist billing and expenditure data.

## Build

Open `UtilityBillingSystem.slnx` in Visual Studio, or run:

```powershell
dotnet build .\UtilityBillingSystem.slnx
```

To open the development preview launcher in a Debug build, set the Visual Studio Debug command-line argument to `--preview`. Release builds ignore this option.
