USE RentalDB;
SELECT * FROM vw_kpis;
SELECT * FROM vw_overdue_rentals;
SELECT * FROM reminders;
EXEC sp_GetAvailableVehicles '2026-12-10', '2026-12-12';