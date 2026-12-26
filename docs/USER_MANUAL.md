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

**Create your profile (first time only)**
1. Log in as a customer and open **My Rentals** from the menu.
2. Fill in your full name, CNIC (like 35202-1234567-1), phone, email (optional), driving licence number and the licence expiry date. The expiry date must be in the future.
3. Click **Save my profile**. If something is wrong, red messages tell you what to fix.

**Book a vehicle**
1. Open **Browse Vehicles**.
2. Choose a start date and an end date. If your licence expires before the end date, the page warns you.
3. The table lists the vehicles that are free on those dates, with the daily rate, number of days, total rent and deposit.
4. Choose a vehicle in the box and click **Book this vehicle**. A green message shows your rental number, the amount due and the deposit.
5. Longer rentals get a discount automatically: 5% from 3 days, 10% from 5 days and 15% from 7 days.

**See and cancel your rentals**
1. **My Rentals** lists your rentals with the status (booked, active, returned or cancelled), rent, discount, amount due and deposit.
2. To cancel a booked rental, choose it in the **Cancel a booking** box and click **Cancel this booking**.
3. Cancelling the day before the start date or later costs 20% of the rent. Cancelling earlier is free.
4. The deposit is refunded when the vehicle is returned, minus any fines.
## 4. Staff: booking for a customer

Staff and the admin book vehicles for customers who come to the rental desk.

1. Log in as staff and open **Book a Rental**.
2. Choose the **Start date** and the **End date**. Past dates cannot be chosen.
3. The table shows the vehicles that are free on those dates, with the daily rate, number of days, total rent and deposit.
4. Under **Choose the customer and the vehicle**, pick the customer from the list. Customers with an expired licence or a blocked account are not listed. If the customer is new, add them first on the **Customers** page.
5. Pick the vehicle from the second list.
6. Click **Book now**. A green message shows the rental number, the amount due and the deposit.
7. The rental is recorded under your own login. This is how the staff member who completes a rental later gets the commission.

If a booking is refused, a red message explains why. Common reasons:
- The vehicle is already booked, or under maintenance, on those dates.
- The customer's licence expires before the rental ends.
- The start date is in the past.

Discounts for longer rentals are added automatically: 5% from 3 days, 10% from 5 days and 15% from 7 days.
## 5. Staff: picking up and returning a vehicle

Log in as a staff member and open **Manage Rentals** in the left menu. The page has four tabs: All rentals, Pick up, Return and Cancel.

### Picking up a vehicle

1. Click the **Pick up** tab.
2. Choose the rental from the list. Each line shows the rental number, the customer, the vehicle and the dates.
3. Click **Confirm pick-up**.
4. A green message says the rental is now active. The vehicle is with the customer.

Only rentals with the status **booked** appear in this list.

### Returning a vehicle

1. Click the **Return** tab.
2. Choose the active rental from the list.
3. Check the **Return date**. It is today by default.
4. Type the **Damage charge** in rupees. Leave it as 0 if there is no damage.
5. Write a short note in **Condition notes**, for example "No damage".
6. Click **Confirm return**.

The system then shows:

- **Rent due**: the rent after the long-rental discount.
- **Fines**: the late fine plus the damage charge.
- **Deposit refund**: the deposit given back to the customer.
- **Extra to collect**: money the customer still has to pay if the fines are bigger than the deposit.
- **Your commission**: 5% of the rent, saved for the staff member who did the return.

Example: a Toyota Corolla rented for 3 days costs Rs 30,400. Returned on time with no damage, the fines are Rs 0, the deposit refund is Rs 10,000 and the commission is Rs 1,520.

Only rentals with the status **active** appear in the Return list.

## 6. Staff: cancelling a rental

A staff member can cancel a rental that has not been picked up yet.

1. Log in as staff and open **Manage Rentals**.
2. Click the **Cancel** tab.
3. Choose the booked rental from the list.
4. Click **Confirm cancellation**.
5. A green message says the rental was cancelled. In the **All rentals** tab its status is now **cancelled**.

### Cancellation fee

- If the rental is cancelled **before the day before the start date**, there is no fee.
- If it is cancelled **the day before the start date or later**, the fee is 20% of the rent.

Only rentals with the status **booked** appear in the Cancel list. A rental that is already active or returned cannot be cancelled. A cancelled vehicle becomes free again, so another customer can book it for the same dates.

Customers can also cancel their own booked rentals. They do this on the **My Rentals** page (see section 3).

## 7. Managing customers and vehicles

### Customers (staff and admin)

Open **Customers** in the left menu. The page has an **Add a customer** form on top and an **All customers** table below it.

To add a customer, fill in the form and click **Save customer**:

- **Full name**: letters only.
- **CNIC**: in the form `35202-1234567-1`.
- **Phone**: in the form `03XXXXXXXXX` (or starting with `+92`).
- **Email**: optional.
- **Licence number**: the number on the driving licence.
- **Licence expiry**: must be a date in the future.

If something is wrong, a red message tells you which field to fix. Nothing is saved until every field is correct.

The **All customers** table shows every customer. Two columns are important:

- **isBlacklisted**: ticked when the customer is not allowed to rent.
- **canRent**: ticked when the customer may rent now. It is not ticked if the customer is blacklisted or the licence has expired.

### Vehicles (admin only)

Open **Vehicles** in the left menu. The page has four tabs.

**All vehicles**: a table of every vehicle with its registration number, make, model, type, daily rate, deposit and the price for 3 days. The **isActive** column shows whether the vehicle can be rented.

**Add a vehicle**: choose the **Type** (car, bike or van), then fill in the registration number (for example `LHR-1234`), make, model, daily rate, seats and transmission. Click **Save vehicle**. The deposit is worked out automatically from the daily rate.

**Activate / deactivate**: type the vehicle id and click **Deactivate** to stop the vehicle being rented, for example when it is broken. Click **Activate** to make it available again.

**Maintenance**: type the vehicle id, the start and end dates, a short description (for example "Service") and the cost in rupees. Click **Save maintenance** to record the work done on the vehicle.

Staff members cannot see the Vehicles page. If a staff member or customer tries to open it, the app sends them away.

## 8. Reports and dashboard

The dashboard is for the admin only. Log in as admin and click **Reports** in the left menu. The page is called **Car and Bike Rental Dashboard**.

### The three numbers at the top

- **Total revenue**: all the rent the business has earned.
- **On-time returns**: the percentage of vehicles that were returned on or before the end date.
- **Overdue rentals**: how many active rentals are past their end date right now.

### Monthly income

A bar chart with one bar for each month. A taller bar means more money earned in that month.

### Most rented vehicles

A bar chart of the vehicles that were rented most often. Each bar is labelled with the registration number and the make.

### Overdue rentals

A table of rentals that should have been returned already. For each one it shows the rental id, the customer, the customer's phone number, the registration number, the end date and how many days it is overdue. Staff can use the phone number to call the customer.

### Vehicle utilisation

This chart shows how busy each vehicle was in a period.

1. Choose the **From** date and the **To** date.
2. The chart updates and shows one bar for each vehicle.
3. A bar close to 100 means the vehicle was rented almost every day in that period. A low bar means the vehicle was mostly waiting for a customer.

The admin can use this chart to see which vehicles earn the most and which ones are not used enough.

Staff and customers cannot open the Reports page.

## 9. Admin: approving staff

New staff accounts cannot log in until the admin approves them.

1. A person signs up as **Staff** and verifies their code. They now wait for approval. If they try to log in, they see "Your staff account is waiting for admin approval."
2. Log in as the admin and open **Staff Approvals** from the menu.
3. Each waiting person is shown with their name, email and phone.
4. Click **Approve** to let them log in. They can use the staff pages straight away.
5. Click **Reject** to remove the account. The person can sign up again later.
6. If nobody is waiting, the page says "No staff are waiting for approval."

Only people who verified their code appear in the list.
