import datetime

import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Manage Rentals", layout="wide")
auth.require_login(["staff", "admin"])
st.title("Manage Rentals")


def show_result(ok, data, success_text):
    if ok:
        st.success(success_text)
        st.json(data)
    else:
        message = data.get("error") if isinstance(data, dict) and "error" in data else data
        st.error(message)


rental_id = st.number_input("Rental id", min_value=1, step=1)

tab_pickup, tab_return, tab_cancel = st.tabs(["Pick up", "Return", "Cancel"])

try:
    with tab_pickup:
        st.write("Hand the vehicle to the customer (a booked rental becomes active).")
        if st.button("Confirm pick-up"):
            ok, data = api.pickup(int(rental_id))
            show_result(ok, data, "Picked up.")

    with tab_return:
        st.write("Take the vehicle back. Fines, deposit refund and commission are worked out automatically.")
        return_date = st.date_input("Return date", datetime.date.today())
        damage = st.number_input("Damage charge (Rs)", min_value=0.0, step=500.0)
        notes = st.text_input("Condition notes", "No damage")
        if st.button("Confirm return"):
            ok, data = api.return_vehicle(int(rental_id), {
                "returnDate": return_date.isoformat(),
                "damageCharge": damage,
                "conditionNotes": notes,
            })
            show_result(ok, data, "Vehicle returned.")

    with tab_cancel:
        st.write("Cancel a booked rental. Cancelling on or after the start date costs 20% of the rent.")
        if st.button("Confirm cancellation"):
            ok, data = api.cancel(int(rental_id))
            show_result(ok, data, "Rental cancelled.")

except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
