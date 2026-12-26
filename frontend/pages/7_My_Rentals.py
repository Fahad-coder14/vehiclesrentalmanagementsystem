import datetime
import re

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="My Rentals", layout="wide")
auth.require_login(["customer"])

st.title("My Rentals")

BACKEND_DOWN = "Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi."
NAME_RE = r"^[A-Za-z][A-Za-z .'-]{2,59}$"
CNIC_RE = r"^\d{5}-\d{7}-\d$"
PHONE_RE = r"^(\+92|0)3\d{9}$"
EMAIL_RE = r"^[^@\s]+@[^@\s]+\.[^@\s]+$"
LICENCE_RE = r"^[A-Za-z0-9-]{5,30}$"


def profile_problems(name, cnic, phone, email, licence_no, licence_expiry):
    problems = []
    if not re.match(NAME_RE, name.strip()):
        problems.append("Name must be 3 to 60 letters (spaces and . ' - are allowed).")
    if not re.match(CNIC_RE, cnic.strip()):
        problems.append("CNIC must look like 35202-1234567-1.")
    if not re.match(PHONE_RE, phone.strip()):
        problems.append("Phone must look like 03001234567 or +923001234567.")
    if email.strip() and not re.match(EMAIL_RE, email.strip()):
        problems.append("Email is not valid.")
    if not re.match(LICENCE_RE, licence_no.strip()):
        problems.append("Licence number must be 5 to 30 letters, numbers or -.")
    if licence_expiry <= datetime.date.today():
        problems.append("Licence expiry must be a future date.")
    return problems


try:
    profile = api.get_my_profile()
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

if "flash" in st.session_state:
    st.success(st.session_state.pop("flash"))

# ---------- No profile yet: show the form once ----------
if profile is None:
    st.info("You have no customer profile yet. Fill in this form once, then you can book vehicles.")

    with st.form("profile_form"):
        name = st.text_input("Full name", value=st.session_state.get("full_name", ""))
        cnic = st.text_input("CNIC", placeholder="35202-1234567-1")
        phone = st.text_input("Phone", placeholder="03001234567")
        email = st.text_input("Email (optional)")
        licence_no = st.text_input("Driving licence number")
        licence_expiry = st.date_input(
            "Licence expiry date", datetime.date.today() + datetime.timedelta(days=365)
        )
        submitted = st.form_submit_button("Save my profile")

    if submitted:
        problems = profile_problems(name, cnic, phone, email, licence_no, licence_expiry)
        if problems:
            for p in problems:
                st.error(p)
        else:
            try:
                ok, data = api.create_my_profile({
                    "name": name.strip(),
                    "cnic": cnic.strip(),
                    "phone": phone.strip(),
                    "email": email.strip() or None,
                    "licenceNo": licence_no.strip(),
                    "licenceExpiry": licence_expiry.isoformat(),
                })
            except requests.exceptions.RequestException:
                st.error(BACKEND_DOWN)
            else:
                if ok:
                    st.session_state["flash"] = "Your profile was saved. You can book vehicles now."
                    st.rerun()
                else:
                    st.error(auth.error_text(data))
    st.stop()

# ---------- Profile ----------
st.subheader("Your profile")
col1, col2, col3 = st.columns(3)
col1.write(f"**Name:** {profile['name']}")
col2.write(f"**CNIC:** {profile['cnic']}")
col3.write(f"**Phone:** {profile['phone']}")
st.write(f"**Licence:** {profile['licenceNo']} (expires {profile['licenceExpiry'][:10]})")
if not profile["canRent"]:
    st.warning("Your account cannot rent right now (licence expired or account blocked). Please contact the staff.")

# ---------- Rentals ----------
st.subheader("Your rentals")
try:
    rentals = api.get_my_rentals()
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

if not rentals:
    st.info("You have no rentals yet. Use Browse Vehicles to book one.")
    st.stop()

st.dataframe(pd.DataFrame(rentals), use_container_width=True)

# ---------- Cancel ----------
st.subheader("Cancel a booking")
booked = [r for r in rentals if r["status"] == "booked"]
if not booked:
    st.write("You have no booked rentals that can be cancelled.")
else:
    st.caption("Cancelling the day before the start date or later costs 20% of the rent. Earlier is free.")
    options = {
        f"#{r['rentalId']}  {r['regNo']}  ({r['startDate']} to {r['endDate']})": r["rentalId"]
        for r in booked
    }
    choice = st.selectbox("Choose a booking", list(options.keys()))
    if st.button("Cancel this booking"):
        ok, data = api.cancel_my_rental(options[choice])
        if ok:
            st.session_state["flash"] = "Your booking was cancelled."
            st.rerun()
        else:
            st.error(auth.error_text(data))
