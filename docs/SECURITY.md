# Security

How the system protects accounts, data and actions.

## 1. Accounts and passwords
- Anyone can sign up as a **customer** or as **staff**. The admin account only exists in the database; nobody can ask for it through sign-up.
- Passwords must be 8 to 64 characters with a small letter, a capital letter and a number.
- Passwords are never stored. Only a BCrypt hash is stored.

## 2. Email and phone check (OTP)
- After sign-up a 6-digit code is sent by email or SMS.
- The code is stored as a hash, expires in 5 minutes and allows 5 wrong attempts.
- An account cannot log in until its code is verified.

## 3. Staff approval
- A new staff account is created as "not approved".
- The admin sees waiting staff on the Staff Approvals page and approves or rejects them.
- Staff cannot log in until the admin approves them.

## 4. Login token (JWT)
- A successful login returns a signed token that holds the user id, name and role.
- The token is checked on every request: signature, issuer, audience and expiry (8 hours).
- A missing or expired token gives 401.

## 5. Roles
| Role | Can do |
|------|--------|
| Customer | Own profile, book for themselves, see and cancel their own rentals, browse vehicles |
| Staff | Book for customers, pick up and return, manage customers, cancel rentals |
| Admin | Everything staff can do, plus vehicles, maintenance, reports and staff approval |

- The server checks the role on every endpoint. A wrong role gives 403.
- The website also hides pages a role cannot use, but the server is what enforces it.
- A customer can only cancel a rental that belongs to them. Other rentals look like "not found".

## 6. Input validation
- Names, CNIC, phone, email, password, licence number and expiry, vehicle fields and maintenance costs are validated on the server.
- The website checks the same rules first so users see problems before sending.
- Business rules are checked again in the booking service: no past dates, no blacklisted customers, licence must be valid until the rental ends, no double booking.

## 7. Database
- All SQL uses parameters, so typed text cannot change the query.
- Double booking is blocked in code and by a database trigger.
- Money steps (booking, return, cancellation) run in a transaction, so they either finish fully or not at all.

## 8. Secrets
- The database connection, the token secret and the Gmail app password live in `appsettings.Development.json`, which is never committed to GitHub.
- `appsettings.example.json` shows the shape of the file without real secrets.

## 9. Staff commission
- The commission on a return goes to the staff member who is logged in when they process the return, taken from the token and not from anything typed.
