# 🌴 SunSeeker Holidays — C# Developer Bootcamp

**From Tester to Coder** — A structured, practical bootcamp for manual testers learning C# and .NET.

---

## 🎓 Start Here — The Interactive Curriculum

👉 **[Open the Bootcamp →](https://RC117.github.io/sunseeker-bootcamp)**

The curriculum is a fully interactive website. No account needed, no software to install — just click and go. It covers 19 modules across 9 weeks, with exercises that progressively build a real .NET 10 API from scratch.

---

## What Is This?

This bootcamp teaches C# and .NET by building **SunSeeker Holidays** — a real holiday booking API — from the ground up, one module at a time. Every exercise produces code that becomes part of the final application.

| | |
|---|---|
| **Who it's for** | Manual testers with little to no coding experience |
| **What you'll build** | A fully working .NET 10 REST API with a browser frontend |
| **How long it takes** | ~9 weeks at your own pace |
| **Languages/frameworks** | C#, .NET 10, .NET Framework 4.8, xUnit, EF Core, SQLite |

---

## 📋 Curriculum at a Glance

The bootcamp has two parallel tracks — pick yours or do both:

### 🟢 .NET 10 Track (recommended for new projects)
| Part | Modules | Topics |
|------|---------|--------|
| Week 0 | Module 0 | Machine setup, solution structure, Git |
| Part 1 | Modules 1–4 | C# types, control flow, methods, factory patterns |
| Part 1 | Modules 5–8 | OOP, interfaces, LINQ, application services |
| Part 2 | Modules 9–12 | Error handling, unit testing, TDD, SOLID |
| Part 4 | Modules 16–18 | Minimal APIs, EF Core + SQLite, complete API |

### 🔴 .NET Framework 4.8 Track (for existing legacy codebases)
| Part | Modules | Topics |
|------|---------|--------|
| Weeks 0–2 | Modules 0–12 | All of Part 1 & 2 above (shared foundation) |
| Part 3 | Modules 13–15 | ASP.NET MVC 5, Entity Framework 6, Autofac |

---

## 🗂️ What's in This Repository

```
/
├── index.html                  ← The interactive bootcamp curriculum
├── SunSeekerHolidays/
│   ├── setup-windows.html      ← Step-by-step Windows setup guide
│   ├── Verify-Setup.ps1        ← PowerShell script to check your machine is ready
│   ├── README.md               ← Architecture docs for the reference app
│   ├── SunSeekerHolidays.sln   ← The complete .NET solution
│   ├── src/
│   │   ├── SunSeeker.Domain/       ← Business rules (no external dependencies)
│   │   ├── SunSeeker.Application/  ← Use cases, DTOs, service interfaces
│   │   ├── SunSeeker.Infrastructure/ ← EF Core + SQLite repositories
│   │   └── SunSeeker.Api/          ← Minimal API endpoints + HTML frontend
│   └── tests/
│       └── SunSeeker.Tests/        ← Unit, domain, and integration tests
```

---

## 🚀 Quick Start — Run the Finished Application

Want to see the finished product before starting the bootcamp?

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) installed ([setup guide](SunSeekerHolidays/setup-windows.html))

```powershell
# Clone the repo
git clone https://github.com/RC117/sunseeker-bootcamp.git
cd sunseeker-bootcamp/SunSeekerHolidays

# Run the API (database is created automatically)
cd src/SunSeeker.Api
dotnet run

# Then open your browser:
# Frontend:  http://localhost:5000
# Swagger:   http://localhost:5000/swagger
```

```powershell
# Run all tests
cd SunSeekerHolidays
dotnet test
```

---

## 💡 Tips for Bootcamp Students

- **Use the track filter** — Click "🟢 .NET 10 Track" or "🔴 .NET FW 4.8 Track" in the curriculum to see only what's relevant to you.
- **Stuck? buttons** — Every exercise has one. Try it yourself first, but don't stay stuck for long.
- **Git checkpoints** — Commit at the end of every module. If you break something, `git checkout` saves you.
- **Tester's Insight boxes** — These connect each concept to your existing testing skills. Don't skip them!
- **The why boxes** — Before writing any code, read the 💡 box. Understanding why is more important than the syntax.

---

## 🔧 Checking Your Machine

Run the verification script to confirm everything is installed correctly:

```powershell
# In PowerShell, from the SunSeekerHolidays folder:
.\Verify-Setup.ps1
```

All checks should show `[PASS]`. The `setup-windows.html` guide walks through fixing any failures.

---

## 📚 Further Reading

- [Microsoft Learn: C# for Beginners](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/)
- [Microsoft Learn: Build .NET apps with C#](https://learn.microsoft.com/en-us/training/paths/build-dotnet-applications-csharp/)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api)
- [xUnit Documentation](https://xunit.net/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
