import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Manage Rentals", layout="wide")
auth.require_login(["staff", "admin"])
st.title("Manage Rentals")

BACKEND_DOWN = "Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi."


def label(r):
    return f"#{r['rentalId']}  {r['customer']}  -  {r['regNo']} {r['make']} {r['model']}  ({r['startDate']} to {r['endDate']})"


if "flash" in st.session_state:
    st.success(st.session_state.pop("flash"))

if "summary" in st.session_state:
    s = st.session_state.pop("summary")
    st.success(f"Rental #{s['rentalId']} was returned. Days late: {s['daysLate']}.")
    c1, c2, c3, c4 = st.columns(4)
    c1.metric("Rent due", f"Rs {s['rentDue']:,.0f}")
    c2.metric("Fines", f"Rs {s['totalFines']:,.0f}")
    c3.metric("Deposit refund", f"Rs {s['depositRefund']:,.0f}")
    c4.metric("Extra to collect", f"Rs {s['extraToCollect']:,.0f}")
    st.caption(f"Your commission on this rental: Rs {s['commissionAmount']:,.0f}")

try:
    everything = api.get_rentals()
except requests.exceptions.RequestException:
    st.error(BACKEND_DOWN)
    st.stop()

booked = [r for r in everything if r["status"] == "booked"]
active = [r for r in everything if r["status"] == "active"]

tab_all, tab_pickup, tab_return, tab_cancel = st.tabs(["All rentals", "Pick up", "Return", "Cancel"])

# ---------- All rentals ----------
with tab_all:
    choice = st.selectbox("Show", ["all", "booked", "active", "returned", "cancelled"])
    shown = everything if choice == "all" else [r for r in everything if r["status"] == choice]
    if shown:
        table = pd.DataFrame(shown)[["rentalId", "customer", "regNo", "make", "model", "startDate", "endDate", "status", "amountDue", "depositAmount"]]
        table.columns = ["Rental", "Customer", "Reg no", "Make", "Model", "Start", "End", "Status", "Amount due", "Deposit"]
        st.dataframe(table, use_container_width=True, hide_index=True)
    else:
        st.info("No rentals to show.")

# ---------- Pick up ----------
with tab_pickup:
    st.write("Hand the vehicle to the customer. A booked rental becomes active.")
    if not booked:
        st.info("There are no booked rentals waiting for pick-up.")
    else:
        options = {label(r): r["rentalId"] for r in booked}
        pick = st.selectbox("Booked rental", list(options.keys()), key="pickup_choice")
        if st.button("Confirm pick-up"):
            ok, data = api.pickup(options[pick])
            if ok:
                st.session_state["flash"] = f"Rental #{options[pick]} was picked up. It is now active."
                st.rerun()
            else:
                st.error(auth.error_text(data))

# ---------- Return ----------
with tab_return:
    st.write("Take the vehicle back. Fines, the deposit refund and your commission are worked out automatically.")
    if not active:
        st.info("There are no active rentals to return.")
    else:
        options = {label(r): r["rentalId"] for r in active}
        pick = st.selectbox("Active rental", list(options.keys()), key="return_choice")
        return_date = st.date_input("Return date", datetime.date.today())
        damage = st.number_input("Damage charge (Rs)", min_value=0.0, step=500.0)
        notes = st.text_input("Condition notes", "No damage")
        if st.button("Confirm return"):
            ok, data = api.return_vehicle(options[pick], {
                "returnDate": return_date.isoformat(),
                "damageCharge": damage,
                "conditionNotes": notes,
            })
            if ok:
                st.session_state["summary"] = data
                st.rerun()
            else:
                st.error(auth.error_text(data))

# ---------- Cancel ----------
with tab_cancel:
    st.write("Cancel a booked rental. Cancelling the day before the start date or later costs 20% of the rent.")
    if not booked:
        st.info("There are no booked rentals to cancel.")
    else:
        options = {label(r): r["rentalId"] for r in booked}
        pick = st.selectbox("Booked rental", list(options.keys()), key="cancel_choice")
        if st.button("Confirm cancellation"):
            ok, data = api.cancel(options[pick])
            if ok:
                st.session_state["flash"] = f"Rental #{options[pick]} was cancelled."
                st.rerun()
            else:
                st.error(auth.error_text(data))
