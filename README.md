# Car and Bike Rental Management System

OOP Lab (CSC-103L), UET Lahore. Instructor: Mr. Muhammad Osama Moazzam.

Team: Muhammad Fahad ud-Din, Munazam Aslam, Ahmad Mehmood

A web application where **customers** book vehicles for themselves, **staff** run the rental desk, and the **admin** manages vehicles, reports and staff accounts.

## Tech stack
- Backend: C# .NET 8, ASP.NET Core Web API, JWT login
- Database: SQL Server (SSMS), with triggers, views and stored procedures
- Frontend: Streamlit (Python), in `frontend/`

## What you need installed
- .NET 8 SDK
- SQL Server and SSMS
- Python 3.12 (the pinned Streamlit packages need it)
- Git

## 1. Create the database
1. Open SSMS and connect to your server.
2. Open `database/database.sql` and run it (F5). It creates `RentalDB` with sample data and two demo accounts.

## 2. Set up the settings file
1. In `backend/RentalApi/`, copy `appsettings.example.json` to `appsettings.Development.json`.
2. Edit the connection string if your server is not `localhost`.
3. The `Jwt` section is the secret used to sign login tokens. Use a long text of your own (at least 32 characters).
4. Optional, for real verification emails: add an `Email` section with your Gmail address and a Gmail App Password:

```json
"Email": {
  "Address": "your-gmail-address",
  "AppPassword": "your-16-letter-app-password"
}
```

Without it, emails are only printed in the backend console. SMS codes are always printed in the console.
`appsettings.Development.json` is never committed, because it holds secrets.

## 3. Run the backend
```powershell
cd backend\RentalApi
dotnet run
```
Open http://localhost:5295/swagger. To try protected endpoints, log in with `POST /api/auth/login`, click **Authorize**, and paste the token.

## 4. Run the frontend
In a second terminal, with the backend still running:
```powershell
cd frontend
py -3.12 -m venv .venv
.venv\Scripts\python.exe -m pip install -r requirements.txt
.venv\Scripts\python.exe -m streamlit run app.py
```
Open http://localhost:8501.

## 5. Run the tests
Stop the backend first (it locks the build files), then:
```powershell
cd backend\RentalApi.Tests
dotnet test
```

## Demo accounts
| Role | Login | Password |
|------|-------|----------|
| Admin | `admin@rental.pk` | `Admin@123` |
| Staff | `sara@rental.pk` | `Staff@123` |

Customers sign up on the Home page, verify the 6-digit code, then create their customer profile. If the code expires, they can ask for a new one after 60 seconds. Email codes are sent through Gmail. SMS codes are simulated: they are printed in the backend window.

## Roles
| Role | What they can do |
|------|------------------|
| Customer | Sign up, browse vehicles, create their profile, book for themselves, see and cancel their own rentals |
| Staff | Book for customers, pick up and return vehicles, manage customers, cancel rentals. Earns commission on each return they process |
| Admin | Everything staff can do, plus vehicles, maintenance, reports, and approving or rejecting new staff accounts |

New staff accounts must be approved by the admin before they can log in.

## Security and validation
- Passwords are hashed with BCrypt. OTP codes are hashed, expire in 5 minutes and allow 5 attempts.
- Login returns a signed JWT token. Every endpoint except sign-up, verify and login needs it, and roles are checked on the server.
- All SQL is parameterised.
- Request models are validated (names, CNIC, phone, email, password strength, licence expiry, vehicle fields), and the booking rules are checked again in the service layer.
- A customer can only see and cancel their own rentals.
- Double booking is blocked in code and by a database trigger.

## Main endpoints
| Area | Endpoints |
|------|-----------|
| Auth | `POST /api/auth/signup`, `/verify-otp`, `/resend-otp`, `/login` |
| Admin approvals | `GET /api/auth/pending-staff`, `POST /api/auth/approve-staff/{id}`, `/reject-staff/{id}` |
| Customer self-service | `GET/POST /api/me/profile`, `GET/POST /api/me/rentals`, `POST /api/me/rentals/{id}/cancel` |
| Vehicles | `GET /api/vehicles` (any user), `POST /api/vehicles`, `PUT /api/vehicles/{id}/rate`, `POST /api/vehicles/{id}/deactivate`, `/maintenance` (admin) |
| Customers | `GET/POST /api/customers` (staff, admin) |
| Rentals | `GET /api/rentals/available`, `GET /api/rentals?status=` (staff, admin), `POST /api/rentals` (staff, admin), `POST /api/rentals/{id}/pickup`, `/return`, `/cancel` (staff, admin) |
| Reports | `GET /api/reports/kpis`, `/monthly-income`, `/most-rented`, `/overdue`, `/utilisation` (admin) |

## OOP design
- Abstract `Vehicle` with `Car`, `Bike`, `Van` overriding rent and deposit.
- Strategy interfaces: `IFinePolicy` (late return, damage, cancellation), `IDiscountPolicy`, `ICommissionPolicy`.
- `INotificationSender` with `EmailSender` and `SmsSender`.
- Layers: Models, Repositories (all SQL), Services (business rules), Controllers.
- Custom exceptions, transactions, double-booking prevention by database triggers.
- `ReminderWorker` background service sends return reminders and overdue alerts.
