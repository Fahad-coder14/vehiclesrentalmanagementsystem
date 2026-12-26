import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Book a Rental", layout="wide")
auth.require_login(["staff", "admin"])
st.title("Book a Rental")


def show_result(ok, data, success_text):
    if ok:
        st.success(success_text)
        st.json(data)
    else:
        message = data.get("error") if isinstance(data, dict) and "error" in data else data
        st.error(message)


try:
    # --- 1. Search available vehicles ---
    st.subheader("1. Find available vehicles")
    today = datetime.date.today()
    col1, col2 = st.columns(2)
    start = col1.date_input("Start date", today + datetime.timedelta(days=1))
    end = col2.date_input("End date", today + datetime.timedelta(days=3))

    if end < start:
        st.warning("End date must not be before the start date.")
    else:
        available = api.get_available(start.isoformat(), end.isoformat())
        if available:
            st.dataframe(pd.DataFrame(available), use_container_width=True)
        else:
            st.info("No vehicles are available on those dates.")

    # --- 2. Customers (to look up the id) ---
    with st.expander("Customers (look up an id)"):
        st.dataframe(pd.DataFrame(api.get_customers()), use_container_width=True)

except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
    st.stop()

# --- 3. Book ---
st.subheader("2. Book")
with st.form("book_form"):
    customer_id = st.number_input("Customer id", min_value=1, step=1)
    vehicle_id = st.number_input("Vehicle id", min_value=1, step=1)
    user_id = st.number_input("Staff user id", min_value=1, step=1, value=2)
    submitted = st.form_submit_button("Book now")

if submitted:
    ok, data = api.book({
        "customerId": int(customer_id),
        "vehicleId": int(vehicle_id),
        "userId": int(user_id),
        "startDate": start.isoformat(),
        "endDate": end.isoformat(),
    })
    show_result(ok, data, "Rental booked.")
