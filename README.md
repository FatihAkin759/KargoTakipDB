# KargoTakipDB — Cargo, Courier & Branch Tracking Desktop Automation

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET WinForms](https://img.shields.io/badge/.NET_WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![MS SQL Server](https://img.shields.io/badge/MS_SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

> Multi-form desktop cargo tracking and branch operations system built with **C# WinForms**, **ADO.NET**, and a 7-table relational **MS SQL Server** database using parameterized queries for SQL injection protection.

---

## Screenshots

| Main Dashboard & Cargo Operations | Cargo Movement & Tracking Search |
| :---: | :---: |
| ![Main Menu](Ekran_Goruntuleri/01_AnaMenu_KargoIslemleri.png) | ![Cargo Movements](Ekran_Goruntuleri/02_KargoHareketleri_Arama.png) |

| Customers & Branches | Statistics Dashboard |
| :---: | :---: |
| ![Customers and Branches](Ekran_Goruntuleri/03_MusteriVeSubeler.png) | ![Statistics](Ekran_Goruntuleri/05_Istatistikler_Dashboard.png) |

| Shipping Fee Calculator | Courier & Vehicle Management |
| :---: | :---: |
| ![Fee Calculator](Ekran_Goruntuleri/06_UcretHesaplayiciFormu.png) | ![Courier & Fleet](Ekran_Goruntuleri/07_KuryeAracYonetimiFormu.png) |

---

## Database Schema & SQL Modules (`Veritabani_SQL_Dosyalari/`)

- **7 Normalized Tables** with `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, and `CHECK` constraints (`Subeler`, `Araclar`, `Kuryeler`, `Musteriler`, `Kargolar`, `KargoHareketleri`, `Odemeler`).
- Modular T-SQL script suite covering:
  - `01_Veritabani_ve_Tablolar.sql` — Database & table DDL
  - `02_Ornek_Veriler.sql` — Realistic sample seed dataset
  - `03_Alter_Sorgulari.sql` — Schema alterations & constraints
  - `04_Select_Insert_Update.sql` — CRUD query operations
  - `05_Where_OrderBy.sql` — Filtered & sorted queries
  - `06_Fonksiyonlar.sql` — String, numeric & date SQL functions
  - `07_Takip_ve_Istatistik_Sorgulari.sql` — Aggregate tracking & KPI reports

---

## Application Architecture (`KargoTakipWinForms/`)

- **`Form1.cs`** — 4-tab main workspace (Cargo Management, Cargo Movements, Customers/Branches, Analytics & Reporting)
- **`KargoHesaplayici.cs` & `UcretHesaplaForm.cs`** — Weight/desi & distance shipping fee calculator
- **`KuryeAracForm.cs`** — Courier & vehicle assignment management
- **`RaporListViewForm.cs`** — Structured ListView reporting form
- **`Baglanti.cs`** — Centralized SQL Server (`SqlConnection`) helper configured for `.\SQLEXPRESS`

---

## Setup

1. Run `Veritabani_SQL_Dosyalari/01_Veritabani_ve_Tablolar.sql` and `02_Ornek_Veriler.sql` in **SSMS** (`.\SQLEXPRESS`).
2. Open `KargoTakipWinForms/KargoTakipWinForms.sln` in **Visual Studio** and press **F5**.

---

## Author

**Fatih Akın** · [GitHub](https://github.com/FatihAkin759)
