# GigLens
### Workforce Analytics & Job Market Intelligence System

**Turning job-market data into meaningful insights.**

GigLens is a desktop-based workforce analytics application developed using **C#, Windows Forms, and Microsoft SQL Server**. It helps users explore job-market information through interactive dashboards, job search and filtering, salary analysis, and location-based insights.

The application brings different aspects of job-market data together in one interface, making it easier to explore employment trends, compare salary information, and understand workforce distributions.

<p align="center">
  <img src="https://img.shields.io/badge/Language-C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"/>
  <img src="https://img.shields.io/badge/Framework-.NET%204.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework"/>
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server"/>
  <img src="https://img.shields.io/badge/Interface-Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms"/>
</p>

---

## Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Application Modules](#application-modules)
- [Technology Stack](#technology-stack)
- [Project Architecture](#project-architecture)
- [Getting Started](#getting-started)
- [Database Configuration](#database-configuration)
- [Demo Access](#demo-access)
- [Project Scope and Limitations](#project-scope-and-limitations)
- [Learning Outcomes](#learning-outcomes)

---

## Overview

Understanding the job market involves more than simply viewing job listings. Information about salaries, employment types, experience requirements, companies, and hiring locations can provide valuable insights into workforce trends.

GigLens was developed to organize and present this information through a centralized desktop application.

It connects to a Microsoft SQL Server database, retrieves job-related records, and transforms them into dashboard statistics, searchable job listings, and analytical visualizations.

**The primary objective is to make job-market information easier to explore, compare, and understand.**

---

## Key Features

### 01. Interactive Dashboard
- Overview of total job postings.
- Total number of companies.
- Senior-level job statistics.
- Remote job statistics.
- Centralized job listing with searchable records.

### 02. Job Exploration
- View available job records in a structured data grid.
- Search jobs by job title, location, and required skills.
- Filter job listings according to experience level.
- Refresh displayed job information.

### 03. Salary Analytics
- Calculate average and highest salaries.
- Identify the highest-paying job title.
- Analyze average salaries across different job roles.
- Compare salary distributions by employment type.

### 04. Workforce and Experience Analysis
- Visualize job distributions across experience levels.
- Explore employment-type salary comparisons.
- Analyze average salary by job title.

### 05. Location-Based Insights
- Identify the location with the highest number of job postings.
- View the total number of distinct locations.
- Explore job distribution through doughnut and bar charts.
- Identify the top 10 locations by job count.
- Visualize the most frequently requested skills.

---

## Application Modules

| Module | Description |
|---|---|
| Login | Provides a basic login interface for application access. |
| Dashboard | Displays key workforce statistics and job records. |
| Analytics | Presents salary, employment-type, and experience-level analysis. |
| Jobs | Provides location-based and skill-related visualizations. |
| Settings | Provides a settings interface; additional settings functionality is not yet implemented. |

---

## Technology Stack

| Category | Technologies |
|---|---|
| Programming Language | C# |
| Framework | .NET Framework 4.7.2 |
| Desktop Development | Windows Forms |
| Database | Microsoft SQL Server |
| Database Connectivity | ADO.NET |
| Data Visualization | Windows Forms Chart Controls |
| Development Environment | Visual Studio |
| Version Control | Git and GitHub |

---

## Project Architecture

GigLens follows a modular structure that separates application forms, database operations, data models, and theme-related functionality.

```text
GigLens/
│
├── README.md
├── .gitignore
├── GiglensApp.sln
│
└── GiglensApp/
    │
    ├── Classes/
    │   ├── BaseEntity.cs
    │   ├── Job.cs
    │   ├── SalaryInfo.cs
    │   └── Skill.cs
    │
    ├── Database/
    │   └── DatabaseHelper.cs
    │
    ├── forms/
    │   ├── LoginForm.cs
    │   ├── DashboardForm.cs
    │   ├── AnalyticsForm.cs
    │   ├── JobsForm.cs
    │   └── SettingsForm.cs
    │
    ├── Theme/
    │   └── ThemeManager.cs
    │
    ├── Properties/
    │
    ├── App.config
    ├── Program.cs
    └── GiglensApp.csproj
```

### Understanding the Structure

- **Classes:** Contains the application's core data models and entity classes.
- **Database:** Handles SQL Server connectivity and data retrieval.
- **Forms:** Contains the graphical user interface and application modules.
- **Theme:** Contains reusable styling and theme-management functionality.
- **Properties:** Stores application and assembly information.
- **Program.cs:** Defines the application entry point.
- **App.config:** Contains .NET runtime and assembly configuration.

---

## Getting Started

Follow these steps to set up GigLens on your local machine.

### Prerequisites

Make sure you have the following installed:

- Windows operating system.
- Visual Studio 2022 (or a compatible Visual Studio version).
- .NET Framework 4.7.2 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recommended for database management.

### 1. Clone the Repository

Open your terminal and run:

```bash
git clone https://github.com/NoorRauf005/GigLens.git
```

### 2. Open the Project

1. Navigate to the cloned repository.
2. Open `GiglensApp.sln` in Visual Studio.
3. Allow Visual Studio to load the project and restore required dependencies.

### 3. Configure the Database

Create and configure the required SQL Server database before running the application.

See [Database Configuration](#database-configuration) below.

### 4. Build and Run

1. Select the appropriate build configuration in Visual Studio.
2. Build the solution.
3. Run the application using `F5` or the Start button.

---

## Database Configuration

GigLens currently connects to a local Microsoft SQL Server database.

**Database name:** `GiglensDB`

**Required table:** `Jobs`

The application retrieves job-market information using SQL queries through ADO.NET.

The database operations expect the following core columns:

| Column | Purpose |
|---|---|
| JobTitle | Job role or position |
| CompanyName | Hiring company |
| Salary | Salary information |
| ExperienceLevel | Required experience level |
| EmploymentType | Type of employment |
| Location | Job location |
| Skills | Skills associated with the job |

**Connection Configuration**

The current connection string is defined in `Database/DatabaseHelper.cs`:

```csharp
Server=localhost;
Database=GiglensDB;
Trusted_Connection=True;
TrustServerCertificate=True;
```

This configuration uses Windows Authentication.

**Important:** A database creation script and dataset are not included in this repository. You must create and populate the `GiglensDB` database and its `Jobs` table locally before using the application's database-dependent features. Adjust the connection string if your SQL Server instance differs.

---

## Demo Access

The current academic version includes basic demonstration login credentials.

| Field | Value |
|---|---|
| Username | admin |
| Password | 123 |

These credentials are hardcoded for demonstration purposes and do not represent production-grade authentication.

---

## Project Scope and Limitations

GigLens is an academic desktop application developed to demonstrate workforce analytics and object-oriented programming concepts.

Current limitations include:

- Requires a locally configured SQL Server database.
- Database setup and sample data must be provided separately.
- The application currently uses hardcoded demonstration login credentials.
- The Settings module does not yet include functional configuration options.
- It is a desktop application rather than a web-based or cloud-hosted platform.

---

## Learning Outcomes

Developing GigLens provided practical experience in:

- Applying Object-Oriented Programming principles in C#.
- Designing desktop applications using Windows Forms.
- Connecting applications to SQL Server databases.
- Retrieving and processing database records using ADO.NET.
- Writing SQL queries for data aggregation and analysis.
- Developing dashboards and analytical charts.
- Implementing search and filtering functionality.
- Organizing software projects using modular architecture.

---

## Project Information

| Detail | Information |
|---|---|
| Project Name | GigLens |
| Project Category | Workforce Analytics |
| Project Type | Academic OOP Project |
| Platform | Windows Desktop |
| Repository Owner | Noor Rauf |

**GigLens — Making workforce data easier to explore and understand.**