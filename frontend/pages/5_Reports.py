import datetime

import pandas as pd
import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Rental Dashboard", layout="wide")
auth.require_login(["admin"])
st.title("Car and Bike Rental Dashboard")

try:
    kpis = api.get_kpis()
    income = api.get_monthly_income()
    most_rented = api.get_most_rented()
    overdue = api.get_overdue()
except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
    st.stop()

# --- KPI cards ---
col1, col2, col3 = st.columns(3)
col1.metric("Total revenue", f"Rs {kpis['total_revenue']:,.0f}")
col2.metric("On-time returns", f"{kpis['on_time_return_pct'] or 0:.1f} %")
col3.metric("Overdue rentals", kpis["overdue_count"])

# --- Monthly income ---
st.subheader("Monthly income")
if income:
    df_income = pd.DataFrame(income).set_index("month")
    st.bar_chart(df_income["income"])
else:
    st.info("No income yet.")

# --- Most rented vehicles ---
st.subheader("Most rented vehicles")
if most_rented:
    df_rented = pd.DataFrame(most_rented)
    df_rented["vehicle"] = df_rented["reg_no"] + " (" + df_rented["make"] + " " + df_rented["model"] + ")"
    st.bar_chart(df_rented.set_index("vehicle")["times_rented"])

# --- Overdue rentals ---
st.subheader("Overdue rentals")
if overdue:
    st.dataframe(pd.DataFrame(overdue), use_container_width=True)
else:
    st.success("No overdue rentals.")

# --- Utilisation ---
st.subheader("Vehicle utilisation")
today = datetime.date.today()
start = st.date_input("From", today.replace(day=1))
end = st.date_input("To", today)
if end >= start:
    util = api.get_utilisation(start.isoformat(), end.isoformat())
    if util:
        df_util = pd.DataFrame(util).set_index("reg_no")
        st.bar_chart(df_util["utilisation_pct"])
else:
    st.warning("'To' must not be before 'From'.")
