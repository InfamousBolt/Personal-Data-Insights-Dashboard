# Personal Data Insights Dashboard

A full-stack **Blazor Server** application that allows users to upload CSV data, store it locally, and visualize insights through interactive charts and summary statistics.  
The MVP focuses on **expense tracking**, but the architecture is designed to support additional data types in the future.

> Built as a weekend project to demonstrate modern .NET, Blazor, and data visualization skills.

---

## ✨ Features

### Core (MVP)
- 📂 CSV Upload with validation and error handling
- 🗄️ Persistent Storage using SQLite + EF Core
- 📊 Interactive Dashboard
  - Summary cards (total, average, count, date range)
  - Line chart for spending trends
  - Pie chart for category breakdown
- 📋 Sortable & filterable data grid
- 🧹 Clear all data with confirmation

---

## 🧰 Tech Stack

- **Framework:** .NET 8, Blazor Server
- **UI:** MudBlazor, ApexCharts
- **Data:** SQLite, Entity Framework Core
- **Utilities:** CsvHelper

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK

### Run Locally
```bash
git clone https://github.com/your-username/personal-data-insights-dashboard.git
cd PersonalDataDashboard
dotnet run
```

---

## 📑 CSV Format

```csv
Date,Category,Amount,Description
2024-01-15,Food,45.50,Grocery shopping
2024-01-16,Transport,12.00,Uber ride
```

---

## 🗃️ Database

- SQLite (file-based)
- EF Core migrations
- Data persists across restarts

---

## 👤 Author

**Keshav Agarwal**

