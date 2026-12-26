# Test Report

Car and Bike Rental Management System

Tested by: Ahmad Mehmood

## 1. Automated unit tests

Command: `dotnet test` in `backend/RentalApi.Tests`

| Result | Count |
|--------|-------|
| Total | 84 |
| Passed | 84 |
| Failed | 0 |

The tests cover:
- the vehicle rent and deposit rules
- the fine policies, and the discount and commission policies
- the validation rules for sign-up, customers, vehicles and maintenance (good data accepted, bad data rejected)
- login token creation (user id, name, role, issuer, audience, expiry and signature)

## 2. Manual API tests (Swagger)

Tests 1 to 6 were run on 25 December 2026 and tests 7 to 12 on 26 December 2026, at http://localhost:5295/swagger

| No. | Test | Expected | Actual | Pass/Fail |
|-----|------|----------|--------|-----------|
| 1 | GET /api/vehicles | List of vehicles | 200, list of vehicles returned | Pass |
| 2 | POST /api/customers with a new customer | Customer created | 201, customerId 1002 created | Pass |
| 3 | POST /api/rentals for a customer whose licence expires before the rental ends | Booking refused | 422, "The customer's licence expires before the rental ends." | Pass |
| 4 | POST /api/rentals with a valid customer and free dates (3 days, vehicle 1) | Rental created with correct amounts | 201, rent 24000, discount 1200 (5%), amount due 22800, deposit 10000, status booked | Pass |
| 5 | POST /api/rentals again for the same vehicle and dates | Booking refused (double booking) | 409 Conflict | Pass |
| 6 | POST /api/auth/signup | Account created and a 6-digit code sent | Account created, code received by email | Pass |
| 7 | POST /api/auth/signup with the weak password "abc" | Refused, password rule shown | 400 Bad Request | Pass |
| 8 | POST /api/auth/signup with accountType "admin" | Refused, only customer or staff allowed | 400 Bad Request | Pass |
| 9 | POST /api/auth/login with a wrong password | Refused | 401, "Wrong login or password." | Pass |
| 10 | GET /api/vehicles without a login token | Refused | 401 Unauthorized | Pass |
| 11 | GET /api/reports/kpis with a staff token (Sara) | Refused, reports are admin only | 403 Forbidden | Pass |
| 12 | GET /api/customers with the same staff token | Allowed, staff manage customers | 200, list of customers | Pass |

## 3. Problems found

None. All tests gave the expected result. The only slow point was downloading the test packages on a slow internet connection.
