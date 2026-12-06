"""All calls to the C# backend live here, so the pages stay simple."""
import requests

BASE_URL = "http://localhost:5295/api"


def _get(path, params=None):
    response = requests.get(f"{BASE_URL}{path}", params=params, timeout=10)
    response.raise_for_status()
    return response.json()


def _post(path, body=None):
    response = requests.post(f"{BASE_URL}{path}", json=body, timeout=10)
    return response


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


def get_vehicles():
    return _get("/vehicles")