import requests
import streamlit as st

import api
import auth

st.set_page_config(page_title="Staff Approvals", layout="wide")
auth.require_login(["admin"])

st.title("Staff Approvals")
st.write("New staff accounts wait here until the admin approves them. Only staff who verified their code are shown.")

if "flash" in st.session_state:
    st.success(st.session_state.pop("flash"))

try:
    pending = api.get_pending_staff()
except requests.exceptions.RequestException:
    st.error("Cannot reach the backend. Start it with `dotnet run` in backend/RentalApi.")
    st.stop()

if not pending:
    st.info("No staff are waiting for approval.")

for person in pending:
    with st.container(border=True):
        st.subheader(person["fullName"])
        st.caption(f"Email: {person['email'] or '-'}   |   Phone: {person['phone'] or '-'}")

        col_approve, col_reject = st.columns(2)

        if col_approve.button("Approve", key=f"approve_{person['userId']}"):
            ok, data = api.approve_staff(person["userId"])
            if ok:
                st.session_state["flash"] = f"{person['fullName']} was approved."
                st.rerun()
            else:
                st.error(auth.error_text(data))

        if col_reject.button("Reject", key=f"reject_{person['userId']}"):
            ok, data = api.reject_staff(person["userId"])
            if ok:
                st.session_state["flash"] = f"{person['fullName']} was rejected and removed."
                st.rerun()
            else:
                st.error(auth.error_text(data))
