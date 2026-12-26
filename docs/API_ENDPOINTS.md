# API Endpoints

Base address: `http://localhost:5295/api`

Every endpoint except sign-up, verify-otp, resend-otp, login and the health check needs a login token. Send it as `Authorization: Bearer <token>`. The server checks the role inside the token on every request.

Roles: **customer**, **staff**, **admin**. "Any user" means any logged-in person.

## Accounts

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| POST | `/auth/signup` | Anyone | Creates a customer or staff account and sends a 6-digit code |
| POST | `/auth/verify-otp` | Anyone | Confirms the code. Customers can then log in. Staff wait for the admin |
| POST | `/auth/resend-otp` | Anyone | Sends a new 6-digit code. Allowed once every 60 seconds |
| POST | `/auth/login` | Anyone | Returns a token, the user id, name and role |
| GET | `/auth/pending-staff` | Admin | Lists staff who are waiting for approval |
| POST | `/auth/approve-staff/{id}` | Admin | Approves a waiting staff account |
| POST | `/auth/reject-staff/{id}` | Admin | Rejects and removes a waiting staff account |

## Customer self-service

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/me/profile` | Customer | Shows the customer's own profile |
| POST | `/me/profile` | Customer | Creates the profile (CNIC, phone, licence) |
| GET | `/me/rentals` | Customer | Lists the customer's own rentals |
| POST | `/me/rentals` | Customer | Books a vehicle for themselves |
| POST | `/me/rentals/{id}/cancel` | Customer | Cancels their own booking |

## Vehicles

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/vehicles` | Any user | Lists all vehicles |
| GET | `/vehicles/{id}` | Any user | Shows one vehicle |
| POST | `/vehicles` | Admin | Adds a car, bike or van |
| PUT | `/vehicles/{id}/rate` | Admin | Changes the daily rate |
| POST | `/vehicles/{id}/deactivate` | Admin | Takes a vehicle out of service |
| POST | `/vehicles/{id}/activate` | Admin | Puts a vehicle back in service |
| POST | `/vehicles/{id}/maintenance` | Admin | Schedules maintenance dates and cost |

## Customers

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/customers` | Staff, admin | Lists all customers |
| GET | `/customers/{id}` | Staff, admin | Shows one customer |
| POST | `/customers` | Staff, admin | Adds a customer |

## Rentals

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/rentals/available?start=&end=` | Any user | Lists vehicles free between two dates, with rent and deposit |
| GET | `/rentals?status=` | Staff, admin | Lists all rentals. The status can be booked, active, returned or cancelled |
| POST | `/rentals` | Staff, admin | Books a vehicle for a customer. The staff id comes from the token |
| POST | `/rentals/{id}/pickup` | Staff, admin | The customer collects the vehicle (booked to active) |
| POST | `/rentals/{id}/return` | Staff, admin | The vehicle comes back: fines, deposit refund and staff commission |
| POST | `/rentals/{id}/cancel` | Staff, admin | Cancels a booked rental |

## Reports

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/reports/kpis` | Admin | Total revenue, on-time returns, overdue count |
| GET | `/reports/monthly-income` | Admin | Income for each month |
| GET | `/reports/most-rented` | Admin | The most rented vehicles |
| GET | `/reports/overdue` | Admin | Rentals that are overdue |
| GET | `/reports/utilisation?start=&end=` | Admin | How much each vehicle was used between two dates |

## Health

| Method | Path | Who | What it does |
|--------|------|-----|--------------|
| GET | `/health/db` | Anyone | Checks that the database connection works |

## Common replies

| Code | Meaning |
|------|---------|
| 200 / 201 | Done / created |
| 400 | The data was not valid (the message says which field) |
| 401 | Not logged in, or the token expired |
| 403 | Logged in, but this role may not do it |
| 404 | The record was not found |
| 409 | Conflict, for example a double booking or a duplicate CNIC |
| 422 | A business rule refused it, for example a licence that expires before the rental ends |
