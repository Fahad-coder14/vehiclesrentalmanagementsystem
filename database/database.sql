/* ============================================================
   Car and Bike Rental Management System  -  database.sql
   Target : Microsoft SQL Server (run in SSMS)
   Run    : open this file in SSMS and click Execute (F5)
   WARNING: drops and recreates the database RentalDB.
   ============================================================ */

USE master;
GO
IF DB_ID('RentalDB') IS NOT NULL
BEGIN
    ALTER DATABASE RentalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RentalDB;
END
GO
CREATE DATABASE RentalDB;
GO
USE RentalDB;
GO

/* ------------------------------------------------------------
   1. USERS  (admin / staff who log in)
   ------------------------------------------------------------ */
CREATE TABLE users (
    user_id        INT IDENTITY(1,1) PRIMARY KEY,
    full_name      NVARCHAR(100) NOT NULL,
    email          NVARCHAR(100) NULL,
    phone          NVARCHAR(20)  NULL,
    password_hash  NVARCHAR(255) NOT NULL,
    role           NVARCHAR(10)  NOT NULL DEFAULT 'staff',
    is_verified    BIT           NOT NULL DEFAULT 0,
    is_approved    BIT           NOT NULL DEFAULT 1,   -- staff accounts wait for admin approval (0 until approved)
    created_at     DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT chk_user_role    CHECK (role IN ('admin','staff','customer')),
    CONSTRAINT chk_user_contact CHECK (email IS NOT NULL OR phone IS NOT NULL)
);
-- Unique only when present (a plain UNIQUE would allow just one NULL in SQL Server)
CREATE UNIQUE INDEX ux_users_email ON users(email) WHERE email IS NOT NULL;
CREATE UNIQUE INDEX ux_users_phone ON users(phone) WHERE phone IS NOT NULL;

/* ------------------------------------------------------------
   2. OTP_CODES
   ------------------------------------------------------------ */
CREATE TABLE otp_codes (
    otp_id      INT IDENTITY(1,1) PRIMARY KEY,
    user_id     INT           NOT NULL,
    code_hash   NVARCHAR(255) NOT NULL,
    channel     NVARCHAR(10)  NOT NULL,
    expires_at  DATETIME2     NOT NULL,
    attempts    INT           NOT NULL DEFAULT 0,
    is_used     BIT           NOT NULL DEFAULT 0,
    CONSTRAINT fk_otp_user FOREIGN KEY (user_id)
        REFERENCES users(user_id) ON DELETE CASCADE,
    CONSTRAINT chk_otp_channel  CHECK (channel IN ('email','sms')),
    CONSTRAINT chk_otp_attempts CHECK (attempts >= 0)
);

/* ------------------------------------------------------------
   3. CUSTOMERS
   ------------------------------------------------------------ */
CREATE TABLE customers (
    customer_id     INT IDENTITY(1,1) PRIMARY KEY,
    name            NVARCHAR(100) NOT NULL,
    cnic            NVARCHAR(15)  NOT NULL UNIQUE,   -- e.g. 35202-1234567-1
    phone           NVARCHAR(20)  NOT NULL,
    email           NVARCHAR(100) NULL,
    licence_no      NVARCHAR(30)  NOT NULL,
    licence_expiry  DATE          NOT NULL,
    is_blacklisted  BIT           NOT NULL DEFAULT 0,
    user_id         INT           NULL,              -- login account of a customer (NULL for walk-in customers)
    CONSTRAINT fk_customer_user FOREIGN KEY (user_id) REFERENCES users(user_id)
);
-- One login account can own only one customer profile
CREATE UNIQUE INDEX ux_customers_user ON customers(user_id) WHERE user_id IS NOT NULL;

/* ------------------------------------------------------------
   4. VEHICLES + CARS / BIKES / VANS
   ------------------------------------------------------------ */
CREATE TABLE vehicles (
    vehicle_id    INT IDENTITY(1,1) PRIMARY KEY,
    reg_no        NVARCHAR(20)  NOT NULL UNIQUE,
    make          NVARCHAR(50)  NOT NULL,
    model         NVARCHAR(50)  NOT NULL,
    vehicle_type  NVARCHAR(10)  NOT NULL,
    daily_rate    DECIMAL(10,2) NOT NULL,
    is_active     BIT           NOT NULL DEFAULT 1,
    CONSTRAINT chk_vehicle_type CHECK (vehicle_type IN ('car','bike','van')),
    CONSTRAINT chk_vehicle_rate CHECK (daily_rate > 0)
);

CREATE TABLE cars (
    vehicle_id    INT PRIMARY KEY,
    seats         INT          NOT NULL,
    transmission  NVARCHAR(10) NOT NULL,
    CONSTRAINT fk_car_vehicle FOREIGN KEY (vehicle_id)
        REFERENCES vehicles(vehicle_id) ON DELETE CASCADE,
    CONSTRAINT chk_car_trans CHECK (transmission IN ('manual','automatic'))
);

CREATE TABLE bikes (
    vehicle_id       INT PRIMARY KEY,
    engine_cc        INT NOT NULL,
    helmet_included  BIT NOT NULL DEFAULT 1,
    CONSTRAINT fk_bike_vehicle FOREIGN KEY (vehicle_id)
        REFERENCES vehicles(vehicle_id) ON DELETE CASCADE
);

CREATE TABLE vans (
    vehicle_id        INT PRIMARY KEY,
    load_capacity_kg  INT NOT NULL,
    seats             INT NOT NULL,
    CONSTRAINT fk_van_vehicle FOREIGN KEY (vehicle_id)
        REFERENCES vehicles(vehicle_id) ON DELETE CASCADE
);

/* ------------------------------------------------------------
   5. MAINTENANCE
   ------------------------------------------------------------ */
CREATE TABLE maintenance (
    maintenance_id  INT IDENTITY(1,1) PRIMARY KEY,
    vehicle_id      INT NOT NULL,
    start_date      DATE NOT NULL,
    end_date        DATE NOT NULL,
    description     NVARCHAR(255) NULL,
    cost            DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_maint_vehicle FOREIGN KEY (vehicle_id)
        REFERENCES vehicles(vehicle_id),
    CONSTRAINT chk_maint_dates CHECK (end_date >= start_date)
);

/* ------------------------------------------------------------
   6. RENTALS
   ------------------------------------------------------------ */
CREATE TABLE rentals (
    rental_id           INT IDENTITY(1,1) PRIMARY KEY,
    customer_id         INT NOT NULL,
    vehicle_id          INT NOT NULL,
    user_id             INT NOT NULL,          -- staff member who completes the rental
    start_date          DATE NOT NULL,
    end_date            DATE NOT NULL,
    actual_return_date  DATE NULL,             -- NULL until returned
    status              NVARCHAR(10)  NOT NULL DEFAULT 'booked',
    rent_amount         DECIMAL(10,2) NOT NULL DEFAULT 0,
    discount            DECIMAL(10,2) NOT NULL DEFAULT 0,
    deposit_amount      DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_rental_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_rental_vehicle  FOREIGN KEY (vehicle_id)  REFERENCES vehicles(vehicle_id),
    CONSTRAINT fk_rental_user     FOREIGN KEY (user_id)     REFERENCES users(user_id),
    CONSTRAINT chk_rental_status  CHECK (status IN ('booked','active','returned','cancelled')),
    CONSTRAINT chk_rental_dates   CHECK (end_date >= start_date),
    CONSTRAINT chk_rental_money   CHECK (rent_amount >= 0 AND discount >= 0 AND deposit_amount >= 0)
);
CREATE INDEX idx_rental_vehicle_dates ON rentals(vehicle_id, start_date, end_date);

/* ------------------------------------------------------------
   7. PAYMENTS
   ------------------------------------------------------------ */
CREATE TABLE payments (
    payment_id    INT IDENTITY(1,1) PRIMARY KEY,
    rental_id     INT NOT NULL,
    payment_type  NVARCHAR(10)  NOT NULL,
    amount        DECIMAL(10,2) NOT NULL,
    method        NVARCHAR(15)  NOT NULL DEFAULT 'cash',
    paid_at       DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT fk_payment_rental FOREIGN KEY (rental_id)
        REFERENCES rentals(rental_id) ON DELETE CASCADE,
    CONSTRAINT chk_payment_type   CHECK (payment_type IN ('deposit','rent','fine','refund')),
    CONSTRAINT chk_payment_method CHECK (method IN ('cash','card','bank_transfer')),
    CONSTRAINT chk_payment_amount CHECK (amount > 0)
);

/* ------------------------------------------------------------
   8. INSPECTIONS  (at most one per rental)
   ------------------------------------------------------------ */
CREATE TABLE inspections (
    inspection_id    INT IDENTITY(1,1) PRIMARY KEY,
    rental_id        INT NOT NULL UNIQUE,
    inspected_at     DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    condition_notes  NVARCHAR(255) NULL,
    damage_charge    DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_insp_rental FOREIGN KEY (rental_id)
        REFERENCES rentals(rental_id) ON DELETE CASCADE,
    CONSTRAINT chk_insp_charge CHECK (damage_charge >= 0)
);

/* ------------------------------------------------------------
   9. FINES  (late return, damage, cancellation)
   ------------------------------------------------------------ */
CREATE TABLE fines (
    fine_id               INT IDENTITY(1,1) PRIMARY KEY,
    rental_id             INT NOT NULL,
    fine_type             NVARCHAR(15)  NOT NULL,
    amount                DECIMAL(10,2) NOT NULL,
    reason                NVARCHAR(255) NULL,
    deducted_from_deposit BIT           NOT NULL DEFAULT 1,
    created_at            DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT fk_fine_rental FOREIGN KEY (rental_id)
        REFERENCES rentals(rental_id) ON DELETE CASCADE,
    CONSTRAINT chk_fine_type   CHECK (fine_type IN ('late_return','damage','cancellation')),
    CONSTRAINT chk_fine_amount CHECK (amount > 0)
);

/* ------------------------------------------------------------
   10. COMMISSIONS  (one per rental, earned by the staff member)
   ------------------------------------------------------------ */
CREATE TABLE commissions (
    commission_id  INT IDENTITY(1,1) PRIMARY KEY,
    rental_id      INT NOT NULL UNIQUE,
    user_id        INT NOT NULL,
    rate_percent   DECIMAL(5,2)  NOT NULL,
    amount         DECIMAL(10,2) NOT NULL,
    calculated_at  DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT fk_comm_rental FOREIGN KEY (rental_id)
        REFERENCES rentals(rental_id) ON DELETE CASCADE,
    CONSTRAINT fk_comm_user FOREIGN KEY (user_id) REFERENCES users(user_id),
    CONSTRAINT chk_comm_values CHECK (rate_percent >= 0 AND amount >= 0)
);

/* ------------------------------------------------------------
   11. REMINDERS  (created by trigger when a rental is booked)
   ------------------------------------------------------------ */
CREATE TABLE reminders (
    reminder_id    INT IDENTITY(1,1) PRIMARY KEY,
    rental_id      INT NOT NULL,
    reminder_type  NVARCHAR(20) NOT NULL DEFAULT 'return_reminder',
    channel        NVARCHAR(10) NOT NULL,
    scheduled_for  DATE         NOT NULL,
    status         NVARCHAR(10) NOT NULL DEFAULT 'pending',
    sent_at        DATETIME2    NULL,
    CONSTRAINT fk_rem_rental FOREIGN KEY (rental_id)
        REFERENCES rentals(rental_id) ON DELETE CASCADE,
    CONSTRAINT chk_rem_type    CHECK (reminder_type IN ('return_reminder','overdue_alert')),
    CONSTRAINT chk_rem_channel CHECK (channel IN ('email','sms')),
    CONSTRAINT chk_rem_status  CHECK (status IN ('pending','sent','failed'))
);
GO

/* ============================================================
   TRIGGERS
   ============================================================ */

/* Block double booking and bookings during maintenance (FR-04) */
CREATE TRIGGER trg_rentals_no_overlap
ON rentals
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN rentals r
          ON r.vehicle_id = i.vehicle_id
         AND r.rental_id <> i.rental_id
         AND r.status IN ('booked','active')
         AND r.start_date <= i.end_date
         AND r.end_date   >= i.start_date
        WHERE i.status IN ('booked','active')
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50001, 'Vehicle is already booked for these dates.', 1;
    END

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN maintenance m
          ON m.vehicle_id = i.vehicle_id
         AND m.start_date <= i.end_date
         AND m.end_date   >= i.start_date
        WHERE i.status IN ('booked','active')
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50002, 'Vehicle is under maintenance for these dates.', 1;
    END
END;
GO

/* Block maintenance that overlaps an existing booking (FR-02) */
CREATE TRIGGER trg_maintenance_no_overlap
ON maintenance
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN rentals r
          ON r.vehicle_id = i.vehicle_id
         AND r.status IN ('booked','active')
         AND r.start_date <= i.end_date
         AND r.end_date   >= i.start_date
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50003, 'Maintenance overlaps an existing booking for this vehicle.', 1;
    END
END;
GO

/* Create a return reminder when a rental is booked (FR-09)
   Scheduled for the day before the return date. */
CREATE TRIGGER trg_rentals_create_reminder
ON rentals
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO reminders (rental_id, reminder_type, channel, scheduled_for)
    SELECT i.rental_id,
           'return_reminder',
           CASE WHEN c.email IS NOT NULL THEN 'email' ELSE 'sms' END,
           DATEADD(DAY, -1, i.end_date)
    FROM inserted i
    JOIN customers c ON c.customer_id = i.customer_id
    WHERE i.status = 'booked';
END;
GO

/* ============================================================
   VIEWS AND PROCEDURES  (reports and KPIs, FR-10)
   ============================================================ */

/* Available vehicles for a date range (FR-04) */
CREATE PROCEDURE sp_GetAvailableVehicles
    @start_date DATE,
    @end_date   DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT v.*
    FROM vehicles v
    WHERE v.is_active = 1
      AND NOT EXISTS (SELECT 1 FROM rentals r
                      WHERE r.vehicle_id = v.vehicle_id
                        AND r.status IN ('booked','active')
                        AND r.start_date <= @end_date
                        AND r.end_date   >= @start_date)
      AND NOT EXISTS (SELECT 1 FROM maintenance m
                      WHERE m.vehicle_id = v.vehicle_id
                        AND m.start_date <= @end_date
                        AND m.end_date   >= @start_date);
END;
GO

/* Monthly income = rent + fines (deposits are refundable, refunds subtract) */
CREATE VIEW vw_monthly_income AS
SELECT FORMAT(paid_at, 'yyyy-MM') AS [month],
              SUM(CASE WHEN payment_type IN ('rent','fine') THEN amount ELSE 0 END) AS income
FROM payments
GROUP BY FORMAT(paid_at, 'yyyy-MM');
GO

/* Most-rented vehicles */
CREATE VIEW vw_most_rented AS
SELECT v.vehicle_id, v.reg_no, v.make, v.model, COUNT(*) AS times_rented
FROM rentals r
JOIN vehicles v ON v.vehicle_id = r.vehicle_id
WHERE r.status <> 'cancelled'
GROUP BY v.vehicle_id, v.reg_no, v.make, v.model;
GO

/* Overdue rentals: still active after the end date */
CREATE VIEW vw_overdue_rentals AS
SELECT r.rental_id, c.name AS customer, c.phone, v.reg_no, r.end_date,
       DATEDIFF(DAY, r.end_date, CAST(GETDATE() AS DATE)) AS days_overdue
FROM rentals r
JOIN customers c ON c.customer_id = r.customer_id
JOIN vehicles  v ON v.vehicle_id  = r.vehicle_id
WHERE r.status = 'active'
  AND r.actual_return_date IS NULL
  AND r.end_date < CAST(GETDATE() AS DATE);
GO

/* Utilisation: rented days / days in the period, per vehicle */
CREATE PROCEDURE sp_VehicleUtilisation
    @from_date DATE,
    @to_date   DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @days INT = DATEDIFF(DAY, @from_date, @to_date) + 1;

    ;WITH x AS (
        SELECT v.vehicle_id, v.reg_no,
               ISNULL(SUM(DATEDIFF(DAY,
                    CASE WHEN r.start_date > @from_date THEN r.start_date ELSE @from_date END,
                    CASE WHEN r.end_date   < @to_date   THEN r.end_date   ELSE @to_date   END) + 1), 0) AS rented_days
        FROM vehicles v
        LEFT JOIN rentals r
               ON r.vehicle_id = v.vehicle_id
              AND r.status IN ('active','returned')
              AND r.start_date <= @to_date
              AND r.end_date   >= @from_date
        GROUP BY v.vehicle_id, v.reg_no
    )
    SELECT reg_no, rented_days, @days AS period_days,
           CAST(100.0 * rented_days / @days AS DECIMAL(5,1)) AS utilisation_pct
    FROM x
    ORDER BY utilisation_pct DESC;
END;
GO

/* Dashboard KPIs: revenue, on-time return rate, overdue count */
CREATE VIEW vw_kpis AS
SELECT
        (SELECT ISNULL(SUM(amount), 0)
     FROM payments WHERE payment_type IN ('rent','fine')) AS total_revenue,
    (SELECT CAST(100.0 * SUM(CASE WHEN actual_return_date <= end_date THEN 1 ELSE 0 END)
                 / NULLIF(COUNT(*), 0) AS DECIMAL(5,1))
     FROM rentals WHERE status = 'returned') AS on_time_return_pct,
    (SELECT COUNT(*) FROM vw_overdue_rentals) AS overdue_count;
GO

/* ============================================================
   SAMPLE DATA
   password_hash values are placeholders; the C# app must store real hashes.
   ============================================================ */
INSERT INTO users (full_name, email, phone, password_hash, role, is_verified) VALUES
(N'Admin Ali',  N'admin@rental.pk', N'03001234567', N'$2b$11$y1wRRRfTXfzVb8HiZCicKuH9tZLnJGdsKe4tnl8yXc8Qxq5sHzEcW', 'admin', 1),
(N'Staff Sara', N'sara@rental.pk',  N'03111234567', N'$2b$11$I64Wjh7U8B6.jgAKfJWY8uq4/8wUc7FKR/S8znADABO/emWVSMdRC', 'staff', 1);

INSERT INTO customers (name, cnic, phone, email, licence_no, licence_expiry, is_blacklisted) VALUES
(N'Bilal Khan',  N'35202-1111111-1', N'03211111111', N'bilal@mail.com', N'LHR-1001', '2028-05-01', 0),
(N'Hina Raza',   N'35202-2222222-2', N'03222222222', N'hina@mail.com',  N'LHR-1002', '2027-09-15', 0),
(N'Usman Tariq', N'35202-3333333-3', N'03233333333', NULL,              N'LHR-1003', '2025-01-01', 0),  -- expired licence
(N'Zain Malik',  N'35202-4444444-4', N'03244444444', NULL,              N'LHR-1004', '2029-03-20', 1);  -- blacklisted

INSERT INTO vehicles (reg_no, make, model, vehicle_type, daily_rate) VALUES
(N'LEA-1234', N'Toyota', N'Corolla', 'car',  8000),
(N'LEB-5678', N'Honda',  N'Civic',   'car',  9500),
(N'LHR-9001', N'Honda',  N'CD-70',   'bike', 1500),
(N'LHR-9002', N'Yamaha', N'YBR-125', 'bike', 2200),
(N'LEV-4321', N'Suzuki', N'Bolan',   'van',  7000);

INSERT INTO cars  (vehicle_id, seats, transmission) VALUES (1, 5, 'automatic'), (2, 5, 'automatic');
INSERT INTO bikes (vehicle_id, engine_cc, helmet_included) VALUES (3, 70, 1), (4, 125, 1);
INSERT INTO vans  (vehicle_id, load_capacity_kg, seats) VALUES (5, 800, 8);

INSERT INTO maintenance (vehicle_id, start_date, end_date, description, cost) VALUES
(2, '2026-12-20', '2026-12-24', N'Engine service', 15000);

INSERT INTO rentals (customer_id, vehicle_id, user_id, start_date, end_date, actual_return_date,
                     status, rent_amount, discount, deposit_amount) VALUES
(1, 1, 2, '2026-11-01', '2026-11-04', '2026-11-04', 'returned', 24000,    0, 10000),  -- on time
(2, 3, 2, '2026-11-05', '2026-11-07', '2026-11-09', 'returned',  3000,    0,  2000),  -- 2 days late
(1, 4, 2, '2026-11-30', '2026-12-03', NULL,         'active',    8800,    0,  3000),  -- overdue
(2, 5, 2, '2026-12-10', '2026-12-15', NULL,         'booked',   35000, 3500,  8000);  -- gets a reminder

INSERT INTO payments (rental_id, payment_type, amount, method, paid_at) VALUES
(1, 'deposit', 10000, 'cash',          '2026-11-01 10:00'),
(1, 'rent',    24000, 'card',          '2026-11-04 12:00'),
(1, 'refund',  10000, 'cash',          '2026-11-04 12:10'),
(2, 'deposit',  2000, 'cash',          '2026-11-05 09:30'),
(2, 'rent',     3000, 'cash',          '2026-11-09 18:00'),
(2, 'fine',     2000, 'cash',          '2026-11-09 18:05'),
(3, 'deposit',  3000, 'cash',          '2026-11-30 11:00'),
(4, 'deposit',  8000, 'bank_transfer', '2026-12-02 15:00');

INSERT INTO inspections (rental_id, inspected_at, condition_notes, damage_charge) VALUES
(1, '2026-11-04 12:00', N'No damage', 0),
(2, '2026-11-09 18:00', N'Minor scratch on tank', 500);

INSERT INTO fines (rental_id, fine_type, amount, reason, deducted_from_deposit) VALUES
(2, 'late_return', 1500, N'2 days late after grace period', 1),
(2, 'damage',       500, N'Scratch on fuel tank',           1);

INSERT INTO commissions (rental_id, user_id, rate_percent, amount) VALUES
(1, 2, 5.00, 1200),
(2, 2, 5.00,  150);
GO

/* ============================================================
   QUICK CHECKS  (run these after the script finishes)
   ============================================================ */
-- SELECT * FROM vw_monthly_income;
-- SELECT * FROM vw_most_rented ORDER BY times_rented DESC;
-- SELECT * FROM vw_overdue_rentals;
-- SELECT * FROM vw_kpis;
-- EXEC sp_VehicleUtilisation '2026-11-01', '2026-11-30';
-- EXEC sp_GetAvailableVehicles '2026-12-10', '2026-12-12';   -- van 5 should be missing
-- SELECT * FROM reminders;                                    -- 1 pending reminder for rental 4
--
-- Test the double-booking trigger (should fail with error 50001):
-- INSERT INTO rentals (customer_id, vehicle_id, user_id, start_date, end_date, status)
-- VALUES (1, 5, 2, '2026-12-12', '2026-12-14', 'booked');

