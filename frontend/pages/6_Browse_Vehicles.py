import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Browse Vehicles", layout="wide")
auth.require_login(["customer"])

st.title("Browse Vehicles")

BACKEND_DOWN = "Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi."

try:
    profile = api.get_my_profile()
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

if profile is None:
    st.warning("You need a customer profile before you can book. Open **My Rentals** from the menu and save your profile first.")
    st.stop()

if not profile["canRent"]:
    st.error("Your account cannot rent right now (licence expired or account blocked). Please contact the staff.")
    st.stop()

if "flash" in st.session_state:
    st.success(st.session_state.pop("flash"))

# ---------- 1. Choose the dates ----------
st.subheader("1. Choose your dates")
today = datetime.date.today()
col1, col2 = st.columns(2)
start = col1.date_input("Start date", today + datetime.timedelta(days=1), min_value=today)
end = col2.date_input("End date", today + datetime.timedelta(days=3), min_value=today)

if end < start:
    st.warning("The end date must not be before the start date.")
    st.stop()

licence_expiry = datetime.date.fromisoformat(profile["licenceExpiry"][:10])
if licence_expiry < end:
    st.warning(f"Your licence expires on {licence_expiry}, before the rental ends. Please choose earlier dates.")
    st.stop()

# ---------- 2. Available vehicles ----------
st.subheader("2. Available vehicles")
try:
    available = api.get_available(start.isoformat(), end.isoformat())
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

if not available:
    st.info("No vehicles are available on those dates. Try other dates.")
    st.stop()

table = pd.DataFrame(available)[["regNo", "make", "model", "vehicleType", "dailyRate", "days", "rent", "deposit"]]
table.columns = ["Reg no", "Make", "Model", "Type", "Daily rate", "Days", "Rent", "Deposit"]
st.dataframe(table, use_container_width=True, hide_index=True)

# ---------- 3. Book ----------
st.subheader("3. Book a vehicle")
options = {
    f"{v['regNo']}  -  {v['make']} {v['model']} ({v['vehicleType']})  -  Rs {v['rent']:,.0f} for {v['days']} days, deposit Rs {v['deposit']:,.0f}": v["vehicleId"]
    for v in available
}
choice = st.selectbox("Choose a vehicle", list(options.keys()))
st.caption("A discount is added automatically for longer rentals. The deposit is paid at pick-up and refunded on return, minus any fines.")

if st.button("Book this vehicle"):
    ok, data = api.book_my_rental({
        "vehicleId": options[choice],
        "startDate": start.isoformat(),
        "endDate": end.isoformat(),
    })
    if ok:
        st.session_state["flash"] = (
            f"Booked! Rental #{data['rentalId']}. "
            f"Amount due Rs {data['amountDue']:,.0f}, deposit Rs {data['depositAmount']:,.0f}. "
            "See it in My Rentals."
        )
        st.rerun()
    else:
        st.error(auth.error_text(data))
