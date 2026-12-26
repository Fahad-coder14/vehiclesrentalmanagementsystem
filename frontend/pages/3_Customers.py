import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Customers", layout="wide")
auth.require_login(["staff", "admin"])
st.title("Customers")


def error_text(data):
    """Turns the backend's error reply into one readable line."""
    if isinstance(data, dict):
        if "error" in data:
            return data["error"]
        if "errors" in data:
            return " ".join(m for msgs in data["errors"].values() for m in msgs)
    return str(data)


try:
    # --- Add a customer ---
    st.subheader("Add a customer")
    with st.form("customer_form", clear_on_submit=True):
        name = st.text_input("Full name")
        cnic = st.text_input("CNIC", placeholder="35202-1234567-1")
        phone = st.text_input("Phone")
        email = st.text_input("Email (optional)")
        licence_no = st.text_input("Licence number")
        licence_expiry = st.date_input("Licence expiry", datetime.date.today() + datetime.timedelta(days=365))
        submitted = st.form_submit_button("Save customer")

    if submitted:
        ok, data = api.create_customer({
            "name": name,
            "cnic": cnic,
            "phone": phone,
            "email": email or None,
            "licenceNo": licence_no,
            "licenceExpiry": licence_expiry.isoformat(),
        })
        if ok:
            st.success("Customer saved.")
            st.json(data)
        else:
            st.error(error_text(data))

    # --- List ---
    st.subheader("All customers")
    customers = api.get_customers()
    if customers:
        st.dataframe(pd.DataFrame(customers), use_container_width=True)
    else:
        st.info("No customers yet.")

except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
