import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Book a Rental", layout="wide")
auth.require_login(["staff", "admin"])
st.title("Book a Rental")

BACKEND_DOWN = "Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi."

# ---------- 1. Choose the dates ----------
st.subheader("1. Choose the dates")
today = datetime.date.today()
col1, col2 = st.columns(2)
start = col1.date_input("Start date", today + datetime.timedelta(days=1), min_value=today)
end = col2.date_input("End date", today + datetime.timedelta(days=3), min_value=today)

if end < start:
    st.warning("The end date must not be before the start date.")
    st.stop()

try:
    available = api.get_available(start.isoformat(), end.isoformat())
    customers = api.get_customers()
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

if not available:
    st.info("No vehicles are available on those dates. Try other dates.")
    st.stop()

st.write("Vehicles available on these dates:")
table = pd.DataFrame(available)[["regNo", "make", "model", "vehicleType", "dailyRate", "days", "rent", "deposit"]]
table.columns = ["Reg no", "Make", "Model", "Type", "Daily rate", "Days", "Rent", "Deposit"]
st.dataframe(table, use_container_width=True, hide_index=True)

# ---------- 2. Choose the customer and the vehicle ----------
st.subheader("2. Choose the customer and the vehicle")
rentable = [c for c in customers if c["canRent"]]
if not rentable:
    st.warning("There is no customer who can rent. Add one on the Customers page first.")
    st.stop()

customer_options = {f"#{c['customerId']}  {c['name']}  ({c['cnic']})": c["customerId"] for c in rentable}
vehicle_options = {
    f"{v['regNo']}  -  {v['make']} {v['model']} ({v['vehicleType']})  -  Rs {v['rent']:,.0f}": v["vehicleId"]
    for v in available
}

with st.form("book_form"):
    customer_label = st.selectbox("Customer", list(customer_options.keys()))
    vehicle_label = st.selectbox("Vehicle", list(vehicle_options.keys()))
    st.caption("The rental is recorded under your login. Customers with an expired licence or a blocked account are not listed.")
    submitted = st.form_submit_button("Book now")

if submitted:
    ok, data = api.book({
        "customerId": customer_options[customer_label],
        "vehicleId": vehicle_options[vehicle_label],
        "userId": st.session_state["user_id"],
        "startDate": start.isoformat(),
        "endDate": end.isoformat(),
    })
    if ok:
        st.success(
            f"Rental #{data['rentalId']} booked. "
            f"Amount due Rs {data['amountDue']:,.0f}, deposit Rs {data['depositAmount']:,.0f}."
        )
    else:
        st.error(auth.error_text(data))
