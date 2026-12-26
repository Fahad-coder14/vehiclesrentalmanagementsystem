import re

import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Car and Bike Rental", layout="wide")
st.title("Car and Bike Rental Management System")

NAME_RE = r"^[A-Za-z][A-Za-z .'-]{2,59}$"
EMAIL_RE = r"^[^@\s]+@[^@\s]+\.[^@\s]+$"
PHONE_RE = r"^(\+92|0)3\d{9}$"
PASSWORD_RE = r"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$"

BACKEND_DOWN = "Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi."


def signup_problems(name, email, phone, password, confirm):
    """Checks the sign-up form before sending it. Returns a list of problems."""
    problems = []
    if not re.match(NAME_RE, name.strip()):
        problems.append("Full name must be 3 to 60 letters (spaces and . ' - are allowed).")
    if not email.strip() and not phone.strip():
        problems.append("Give an email or a phone number.")
    if email.strip() and not re.match(EMAIL_RE, email.strip()):
        problems.append("Email is not valid.")
    if phone.strip() and not re.match(PHONE_RE, phone.strip()):
        problems.append("Phone must look like 03001234567 or +923001234567.")
    if not re.match(PASSWORD_RE, password):
        problems.append("Password must be 8 to 64 characters with a small letter, a capital letter and a number.")
    if password != confirm:
        problems.append("The two passwords do not match.")
    return problems


# ---------------- Already logged in ----------------
if auth.is_logged_in():
    auth.show_sidebar()
    role = auth.current_role()
    st.success(f"Welcome, {st.session_state['full_name']}!")

    if role == "customer":
        st.write("Use **Browse Vehicles** and **My Rentals** from the left menu.")
    elif role == "staff":
        st.write("Use **Book a Rental**, **Manage Rentals** and **Customers** from the left menu.")
    else:
        st.write("You are the admin. You can use every page, including **Vehicles**, **Reports** and **Staff Approvals**.")
    st.stop()


# ---------------- Not logged in ----------------
tab_login, tab_signup, tab_verify = st.tabs(["Log in", "Sign up", "Verify code"])

with tab_login:
    with st.form("login_form"):
        login_id = st.text_input("Email or phone")
        password = st.text_input("Password", type="password")
        submitted = st.form_submit_button("Log in")

    if submitted:
        if not login_id.strip() or not password:
            st.error("Enter your email or phone and your password.")
        else:
            try:
                ok, data = api.login({"login": login_id.strip(), "password": password})
            except requests.exceptions.RequestException:
                st.error(BACKEND_DOWN)
            else:
                if ok:
                    st.session_state["token"] = data["token"]
                    st.session_state["user_id"] = data["userId"]
                    st.session_state["full_name"] = data["fullName"]
                    st.session_state["role"] = data["role"]
                    st.rerun()
                else:
                    st.error(auth.error_text(data))

with tab_signup:
    with st.form("signup_form"):
        name = st.text_input("Full name")
        kind = st.selectbox("I am a", ["Customer", "Staff (the admin must approve me)"])
        email = st.text_input("Email (optional if you give a phone)")
        phone = st.text_input("Phone (optional if you give an email)", placeholder="03001234567")
        new_password = st.text_input("Password", type="password")
        confirm = st.text_input("Confirm password", type="password")
        signup_clicked = st.form_submit_button("Create account")

    if signup_clicked:
        problems = signup_problems(name, email, phone, new_password, confirm)
        if problems:
            for p in problems:
                st.error(p)
        else:
            body = {
                "fullName": name.strip(),
                "email": email.strip() or None,
                "phone": phone.strip() or None,
                "password": new_password,
                "accountType": "customer" if kind == "Customer" else "staff",
            }
            try:
                ok, data = api.signup(body)
            except requests.exceptions.RequestException:
                st.error(BACKEND_DOWN)
            else:
                if ok:
                    st.success(data["message"])
                    st.session_state["pending_login"] = body["email"] or body["phone"]
                    st.info("Now open the 'Verify code' tab and enter the 6-digit code.")
                else:
                    st.error(auth.error_text(data))

with tab_verify:
    with st.form("verify_form"):
        verify_login = st.text_input("Your email or phone", value=st.session_state.get("pending_login", ""))
        code = st.text_input("6-digit code", max_chars=6)
        verify_clicked = st.form_submit_button("Verify")

    if verify_clicked:
        if not verify_login.strip():
            st.error("Enter the email or phone you signed up with.")
        elif not re.fullmatch(r"\d{6}", code.strip()):
            st.error("The code must be exactly 6 digits.")
        else:
            try:
                ok, data = api.verify_otp({"login": verify_login.strip(), "code": code.strip()})
            except requests.exceptions.RequestException:
                st.error(BACKEND_DOWN)
            else:
                if ok:
                    st.success(data["message"])
                else:
                    st.error(auth.error_text(data))

    st.divider()
    st.caption("Code expired or did not arrive? You can ask for a new one once every 60 seconds.")
    resend_login = st.text_input(
        "Email or phone to send the new code to",
        value=st.session_state.get("pending_login", ""),
        key="resend_login",
    )
    if st.button("Send a new code"):
        if not resend_login.strip():
            st.error("Enter the email or phone you signed up with.")
        else:
            try:
                ok, data = api.resend_otp({"login": resend_login.strip()})
            except requests.exceptions.RequestException:
                st.error(BACKEND_DOWN)
            else:
                if ok:
                    st.success(data["message"])
                else:
                    st.error(auth.error_text(data))
