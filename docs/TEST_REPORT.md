# Test Report

Car and Bike Rental Management System

Tested by: Ahmad Mehmood

## 1. Automated unit tests

Command: `dotnet test` in `backend/RentalApi.Tests`

| Result | Count |
|--------|-------|
| Total | 32 |
| Passed | 32 |
| Failed | 0 |

The tests cover the vehicle rent and deposit rules, the fine policies, and the discount and commission policies.

## 2. Manual API tests (Swagger)

(Ahmad: run each test at http://localhost:5295/swagger and write the result.)

| No. | Test | Expected | Actual | Pass/Fail |
|-----|------|----------|--------|-----------|
| 1 | GET /api/vehicles | List of vehicles | | |
| 2 | POST /api/customers with a new customer | Customer created | | |
| 3 | POST /api/rentals with free dates | Rental created | | |
| 4 | POST /api/rentals with dates already booked | Booking refused | | |
| 5 | POST /api/auth/signup | Code sent by email | | |

## 3. Problems found

(Ahmad: write any bug you found, or write "None".)