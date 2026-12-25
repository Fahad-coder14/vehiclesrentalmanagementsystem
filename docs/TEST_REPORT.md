# Test Report

Car and Bike Rental Management System

Tested by: Ahmad Mehmood

## 1. Automated unit tests

Command: `dotnet test` in `backend/RentalApi.Tests`

| Result | Count |
|--------|-------|
| Total | 48 |
| Passed | 48 |
| Failed | 0 |

The tests cover the vehicle rent and deposit rules, the fine policies, and the discount and commission policies.

## 2. Manual API tests (Swagger)

Tested on 25 December 2026 at http://localhost:5295/swagger

| No. | Test | Expected | Actual | Pass/Fail |
|-----|------|----------|--------|-----------|
| 1 | GET /api/vehicles | List of vehicles | 200, list of vehicles returned | Pass |
| 2 | POST /api/customers with a new customer | Customer created | 201, customerId 1002 created | Pass |
| 3 | POST /api/rentals for a customer whose licence expires before the rental ends | Booking refused | 422, "The customer's licence expires before the rental ends." | Pass |
| 4 | POST /api/rentals with a valid customer and free dates (3 days, vehicle 1) | Rental created with correct amounts | 201, rent 24000, discount 1200 (5%), amount due 22800, deposit 10000, status booked | Pass |
| 5 | POST /api/rentals again for the same vehicle and dates | Booking refused (double booking) | 409 Conflict | Pass |
| 6 | POST /api/auth/signup | Account created and a 6-digit code sent | Account created, code received by email | Pass |

## 3. Problems found

None. All tests gave the expected result. The only slow point was downloading the test packages on a slow internet connection.