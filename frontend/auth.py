"""Login helpers shared by every page."""
import streamlit as st


def error_text(data):
    """Turns a backend error reply into one readable sentence."""
    if isinstance(data, dict):
        for key in ("error", "message"):
            if key in data:
                return str(data[key])
        if "errors" in data:
            return " ".join(m for msgs in data["errors"].values() for m in msgs)
    return str(data)


def is_logged_in():
    return "token" in st.session_state


def current_role():
    return st.session_state.get("role")


def show_sidebar():
    """Shows who is logged in and a Log out button."""
    st.sidebar.write(f"Logged in as **{st.session_state['full_name']}**")
    st.sidebar.write(f"Role: {st.session_state['role']}")
    if st.sidebar.button("Log out"):
        st.session_state.clear()
        st.rerun()


def require_login(allowed_roles):
    """Call this at the top of a page. Stops the page if the user may not see it."""
    if not is_logged_in():
        st.warning("Please log in first. Open the Home page from the left menu.")
        st.stop()

    show_sidebar()

    if current_role() not in allowed_roles:
        st.error("You are not allowed to open this page.")
        st.stop()
