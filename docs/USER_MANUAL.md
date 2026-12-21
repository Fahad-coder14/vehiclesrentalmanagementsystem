# User Manual

Car and Bike Rental Management System

## 1. Starting the app
Before starting, install .NET 8 SDK, SQL Server with SSMS, Python 3.10 or newer, and Git.

**A. Create the database**
1. Open SSMS and connect to your server.
2. Open `database/database.sql` and press F5. It creates the database `RentalDB` with sample data.

**B. Start the backend**
1. In `backend/RentalApi`, copy `appsettings.example.json` and name the copy `appsettings.Development.json`.
2. Open PowerShell and run:
   `cd backend\RentalApi`
   `dotnet run`
3. Wait for the message "Now listening on: http://localhost:5295".
4. To test the API, open http://localhost:5295/swagger in the browser.

**C. Start the web app (Streamlit)**
1. Keep the backend running. Open a second PowerShell window and run:
   `cd frontend`
   `python -m pip install -r requirements.txt`
   `python -m streamlit run app.py`
2. Open http://localhost:8501 in the browser.
3. Use the left sidebar to open the pages: Book a Rental, Manage Rentals, Customers and Vehicles.

## 2. Booking a rental
(Munazam: write the steps and add a screenshot.)

## 3. Returning a vehicle
(Munazam: write the steps and add a screenshot.)

## 4. Cancelling a rental
(Munazam: write the steps and add a screenshot.)

## 5. Managing customers and vehicles
(Munazam: write the steps and add a screenshot.)

## 6. Reports and dashboard
(Munazam: describe the dashboard numbers.)