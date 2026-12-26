"""All calls to the C# backend live here, so the pages stay simple."""
import requests
import streamlit as st

BASE_URL = "http://localhost:5295/api"


def _headers():
    token = st.session_state.get("token")
    return {"Authorization": f"Bearer {token}"} if token else {}


def _expired(response):
    """If the login token ran out, clear the session and stop the page."""
    if response.status_code == 401 and st.session_state.get("token"):
        st.session_state.clear()
        st.error("Your login has expired. Please log in again from the Home page.")
        st.stop()


def _get(path, params=None):
    response = requests.get(f"{BASE_URL}{path}", params=params, headers=_headers(), timeout=10)
    _expired(response)
    response.raise_for_status()
    return response.json()


def _post(path, body=None):
    """Returns (ok, data). data is the JSON reply or an error message."""
    response = requests.post(f"{BASE_URL}{path}", json=body, headers=_headers(), timeout=10)
    _expired(response)
    try:
        data = response.json()
    except ValueError:
        data = response.text
    if not data and not response.ok:
        if response.status_code == 403:
            data = "You are not allowed to do this."
        else:
            data = f"Request failed (code {response.status_code})."
    return response.ok, data


# --- accounts ---
def signup(body):
    return _post("/auth/signup", body)


def verify_otp(body):
    return _post("/auth/verify-otp", body)


def login(body):
    return _post("/auth/login", body)


def get_pending_staff():
    return _get("/auth/pending-staff")


def approve_staff(user_id):
    return _post(f"/auth/approve-staff/{user_id}")


def reject_staff(user_id):
    return _post(f"/auth/reject-staff/{user_id}")


# --- customer self-service ---
def get_my_profile():
    """The customer's own profile, or None if there is none yet."""
    response = requests.get(f"{BASE_URL}/me/profile", headers=_headers(), timeout=10)
    _expired(response)
    return response.json() if response.ok else None


def create_my_profile(body):
    return _post("/me/profile", body)


def get_my_rentals():
    return _get("/me/rentals")


def book_my_rental(body):
    return _post("/me/rentals", body)


def cancel_my_rental(rental_id):
    return _post(f"/me/rentals/{rental_id}/cancel")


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


def get_rentals(status=None):
    """All rentals for the staff desk. status can be booked, active, returned or cancelled."""
    return _get("/rentals", {"status": status} if status else None)


def resend_otp(body):
    return _post("/auth/resend-otp", body)
