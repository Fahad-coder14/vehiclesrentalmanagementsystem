# Car and Bike Rental Management System

OOP Lab (CSC-103L), UET Lahore. Instructor: Mr. Muhammad Osama Moazzam.

Team: Muhammad Fahad ud-Din, Munazam Aslam, Ahmad Mehmood

## Tech stack
- Backend: C# .NET 8, ASP.NET Core Web API
- Database: SQL Server (SSMS), with triggers, views and stored procedures
- Frontend: Streamlit (Python), in `frontend/`

## What you need installed
- .NET 8 SDK
- SQL Server and SSMS
- Python 3.10+ (for the frontend)
- Git

## 1. Create the database
1. Open SSMS and connect to your server.
2. Open `database/database.sql` and run it (F5). It creates `RentalDB` with sample data.

## 2. Set up the connection string
1. In `backend/RentalApi/`, copy `appsettings.example.json` to `appsettings.Development.json`.
2. Edit the connection string if your server is not `localhost`.

## 3. Run the backend
```powershell
cd backend\RentalApi
dotnet run
```
Open http://localhost:5295/swagger to try every endpoint.

## 4. Run the frontend
In a second terminal, with the backend still running:
```powershell
cd frontend
python -m pip install -r requirements.txt
python -m streamlit run app.py
```
Open http://localhost:8501. The sidebar has pages for booking, managing rentals, customers and vehicles.

## 5. Run the tests
Stop the backend first (it locks the build files), then:
```powershell
cd backend\RentalApi.Tests
dotnet test
```

## Main endpoints
| Area | Endpoints |
|------|-----------|
| Vehicles | `GET /api/vehicles`, `POST /api/vehicles`, `PUT /api/vehicles/{id}/rate`, `POST /api/vehicles/{id}/deactivate`, `POST /api/vehicles/{id}/maintenance` |
| Customers | `GET/POST /api/customers` |
| Rentals | `GET /api/rentals/available`, `POST /api/rentals`, `POST /api/rentals/{id}/pickup`, `/return`, `/cancel` |
| Auth (OTP) | `POST /api/auth/signup`, `/verify-otp`, `/login` |
| Reports | `GET /api/reports/kpis`, `/monthly-income`, `/most-rented`, `/overdue`, `/utilisation` |

## OOP design
- Abstract `Vehicle` with `Car`, `Bike`, `Van` overriding rent and deposit.
- Strategy interfaces: `IFinePolicy` (late return, damage, cancellation), `IDiscountPolicy`, `ICommissionPolicy`.
- `INotificationSender` with `EmailSender` and `SmsSender`.
- Layers: Models, Repositories (all SQL), Services (business rules), Controllers.
- Custom exceptions, transactions, double-booking prevention by database triggers.
- `ReminderWorker` background service sends return reminders and overdue alerts.

## Notes
- OTP codes and reminders are printed in the console (no real email or SMS is sent yet).
- `appsettings.Development.json` is not committed, because it holds local settings.