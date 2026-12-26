import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Vehicles", layout="wide")
auth.require_login(["admin"])
st.title("Vehicles")


def error_text(data):
    if isinstance(data, dict):
        if "error" in data:
            return data["error"]
        if "errors" in data:
            return " ".join(m for msgs in data["errors"].values() for m in msgs)
    return str(data)


def show(ok, data, success_text):
    if ok:
        st.success(success_text)
    else:
        st.error(error_text(data))


try:
    tab_list, tab_add, tab_status, tab_maint = st.tabs(
        ["All vehicles", "Add a vehicle", "Activate / deactivate", "Maintenance"])

    with tab_list:
        vehicles = api.get_vehicles()
        if vehicles:
            st.dataframe(pd.DataFrame(vehicles), use_container_width=True)

    with tab_add:
        vehicle_type = st.selectbox("Type", ["car", "bike", "van"])
        reg_no = st.text_input("Registration number", placeholder="LHR-1234")
        make = st.text_input("Make")
        model = st.text_input("Model")
        daily_rate = st.number_input("Daily rate (Rs)", min_value=0.0, step=500.0)

        seats, transmission, engine_cc, helmet, load_kg = 0, "manual", 0, True, 0
        if vehicle_type == "car":
            seats = st.number_input("Seats", min_value=1, value=5, step=1)
            transmission = st.selectbox("Transmission", ["manual", "automatic"])
        elif vehicle_type == "bike":
            engine_cc = st.number_input("Engine (cc)", min_value=50, value=125, step=25)
            helmet = st.checkbox("Helmet included", value=True)
        else:
            seats = st.number_input("Seats", min_value=1, value=2, step=1)
            load_kg = st.number_input("Load capacity (kg)", min_value=100, value=1000, step=100)

        if st.button("Save vehicle"):
            ok, data = api.add_vehicle({
                "regNo": reg_no,
                "make": make,
                "model": model,
                "vehicleType": vehicle_type,
                "dailyRate": daily_rate,
                "seats": int(seats),
                "transmission": transmission,
                "engineCc": int(engine_cc),
                "helmetIncluded": helmet,
                "loadCapacityKg": int(load_kg),
            })
            show(ok, data, "Vehicle saved.")

    with tab_status:
        vid = st.number_input("Vehicle id", min_value=1, step=1, key="status_id")
        col1, col2 = st.columns(2)
        if col1.button("Deactivate"):
            ok, data = api.deactivate_vehicle(int(vid))
            show(ok, data, "Vehicle deactivated.")
        if col2.button("Activate"):
            ok, data = api.activate_vehicle(int(vid))
            show(ok, data, "Vehicle activated.")

    with tab_maint:
        mid = st.number_input("Vehicle id", min_value=1, step=1, key="maint_id")
        m_start = st.date_input("Start", datetime.date.today() + datetime.timedelta(days=30), key="m_start")
        m_end = st.date_input("End", datetime.date.today() + datetime.timedelta(days=31), key="m_end")
        desc = st.text_input("Description", "Service")
        cost = st.number_input("Cost (Rs)", min_value=0.0, step=500.0)
        if st.button("Save maintenance"):
            ok, data = api.add_maintenance(int(mid), {
                "startDate": m_start.isoformat(),
                "endDate": m_end.isoformat(),
                "description": desc,
                "cost": cost,
            })
            show(ok, data, "Maintenance saved.")

except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
