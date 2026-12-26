# User Manual

Car and Bike Rental Management System

## 1. Starting the app
Before starting, install .NET 8 SDK, SQL Server with SSMS, Python 3.12 and Git.

**A. Create the database**
1. Open SSMS and connect to your server.
2. Open `database/database.sql` and press F5. It creates the database `RentalDB` with sample data and two demo accounts.

**B. Start the backend**
1. In `backend/RentalApi`, copy `appsettings.example.json` and name the copy `appsettings.Development.json`.
2. Open PowerShell and run:
   `cd backend\RentalApi`
   `dotnet run`
3. Wait for the message "Now listening on: http://localhost:5295".

**C. Start the web app (Streamlit)**
1. Keep the backend running. Open a second PowerShell window and run:
   `cd frontend`
   `py -3.12 -m venv .venv`
   `.venv\Scripts\python.exe -m pip install -r requirements.txt`
   `.venv\Scripts\python.exe -m streamlit run app.py`
2. Open http://localhost:8501 in the browser.

## 2. Creating an account and logging in
Everyone starts on the **Home** page. Before you log in, the menu shows only Home.

**Sign up**
1. Open the **Sign up** tab.
2. Type your full name.
3. Choose **Customer** (to rent vehicles) or **Staff** (to work at the rental desk; the admin must approve you).
4. Type an email or a phone number, or both.
5. Choose a password with 8 to 64 characters, a small letter, a capital letter and a number. Type it again in **Confirm password**.
6. Click **Create account**. If something is wrong, red messages tell you what to fix.

**Verify your code**
1. A 6-digit code is sent to your email (check Spam too) or phone. It is valid for 5 minutes and allows 5 tries.
2. Open the **Verify code** tab, type your email or phone and the code, and click **Verify**.

**Log in**
1. Open the **Log in** tab, type your email or phone and your password, and click **Log in**.
2. Customers can log in as soon as they have verified the code. Staff see "waiting for admin approval" until the admin approves them.
3. After login the menu shows only the pages for your role. Your name and role are shown in the sidebar, with a **Log out** button.

Demo accounts: admin `admin@rental.pk` with password `Admin@123`, staff `sara@rental.pk` with password `Staff@123`.

## 3. Customer: profile, booking and my rentals
(to be written)

## 4. Staff: booking for a customer
(to be written)

## 5. Staff: picking up and returning a vehicle
(to be written)

## 6. Staff: cancelling a rental
(to be written)

## 7. Managing customers and vehicles
(to be written)

## 8. Reports and dashboard
(to be written)

## 9. Admin: approving staff
(to be written)
