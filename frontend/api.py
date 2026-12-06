"""All calls to the C# backend live here, so the pages stay simple."""
import requests

BASE_URL = "http://localhost:5295/api"


def _get(path, params=None):
    response = requests.get(f"{BASE_URL}{path}", params=params, timeout=10)
    response.raise_for_status()
    return response.json()


def _post(path, body=None):
    """Returns (ok, data). data is the JSON reply or an error message."""
    response = requests.post(f"{BASE_URL}{path}", json=body, timeout=10)
    try:
        data = response.json()
    except ValueError:
        data = response.text
    return response.ok, data


# --- reports ---
def get_kpis():
    return _get("/reports/kpis")


def get_monthly_income():
    return _get("/reports/monthly-income")


def get_most_rented():
    return _get("/reports/most-rented")


def get_overdue():
    return _get("/reports/overdue")


def get_utilisation(start, end):
    return _get("/reports/utilisation", {"start": start, "end": end})


# --- vehicles and customers ---
def get_vehicles():
    return _get("/vehicles")


def get_customers():
    return _get("/customers")


def create_customer(body):
    return _post("/customers", body)


# --- rentals ---
def get_available(start, end):
    return _get("/rentals/available", {"start": start, "end": end})


def book(body):
    return _post("/rentals", body)


def pickup(rental_id):
    return _post(f"/rentals/{rental_id}/pickup")


def return_vehicle(rental_id, body):
    return _post(f"/rentals/{rental_id}/return", body)


def cancel(rental_id):
    return _post(f"/rentals/{rental_id}/cancel")

# --- vehicle management ---
def add_vehicle(body):
    return _post("/vehicles", body)


def deactivate_vehicle(vehicle_id):
    return _post(f"/vehicles/{vehicle_id}/deactivate")


def activate_vehicle(vehicle_id):
    return _post(f"/vehicles/{vehicle_id}/activate")


def add_maintenance(vehicle_id, body):
    return _post(f"/vehicles/{vehicle_id}/maintenance", body)