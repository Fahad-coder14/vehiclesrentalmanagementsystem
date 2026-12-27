# Demo Script

Car and Bike Rental Management System. About 10 minutes.

## Before the demo
1. SQL Server is running and `database/database.sql` was executed (fresh data).
2. Terminal 1: `cd backend\RentalApi` then `dotnet run` (wait for "Now listening on http://localhost:5295").
3. Terminal 2: `cd frontend` then `.venv\Scripts\python.exe -m streamlit run app.py`.
4. Browser tab 1: http://localhost:8501 (the app). Browser tab 2: http://localhost:5295/swagger.
5. Demo accounts: admin `admin@rental.pk` / `Admin@123`, staff `sara@rental.pk` / `Staff@123`.
6. Email codes are sent through Gmail. SMS codes are simulated: read them in the backend window.

## Part 1: Customer (2 minutes)
1. On the Home page open **Sign up**, choose Customer, fill the form. Show that a wrong phone or a weak password is refused before anything is sent.
2. Enter the 6-digit code on **Verify code**. Then **Log in**. Show **Send a new code** (allowed once every 60 seconds). Sign up again with the same phone or email: it is refused.
3. Open **My Rentals**, create the customer profile (CNIC, licence).
4. Open **Browse Vehicles**, pick dates, book a vehicle. Show the rent, discount and deposit.

## Part 2: Staff approval (2 minutes)
1. Log out. Sign up a new account as **Staff** and verify the code.
2. Try to log in. Show "waiting for admin approval".
3. Log in as the admin, open **Staff Approvals**, approve the new staff.
4. Log in as the new staff. Show that the menu pages work.

## Part 3: Staff desk (3 minutes)
1. **Book a Rental** for a customer. Try the same vehicle and dates again: it is refused (no double booking).
2. **Manage Rentals**: pick up the vehicle, then return it late with damage. Show the late fine, damage fine, deposit refund and the commission for the logged-in staff.
3. **Customers**: add a customer. Show the CNIC and licence validation.

## Part 4: Admin (2 minutes)
1. **Vehicles**: add a vehicle, set a rate, put one into maintenance.
2. **Reports**: revenue, on-time returns, overdue rentals, most rented vehicles, utilisation.

## Part 5: Security and tests (1 minute)
1. In Swagger, call `GET /api/vehicles` without a token: 401.
2. Log in as staff and call `GET /api/reports/kpis`: 403.
3. Show `dotnet test`: 100 tests pass.

## Questions the instructor may ask
- **Where is inheritance?** Abstract `Vehicle` with `Car`, `Bike`, `Van`; each calculates its own rent and deposit.
- **Where is polymorphism?** `IFinePolicy`, `IDiscountPolicy`, `ICommissionPolicy` and `INotificationSender` each have several implementations.
- **How is the password stored?** Hashed with BCrypt. OTP codes are hashed too and expire in 5 minutes.
- **How is access controlled?** A signed JWT token carries the role. The server checks it on every request.
- **How is double booking stopped?** In the booking service and again by a database trigger.
