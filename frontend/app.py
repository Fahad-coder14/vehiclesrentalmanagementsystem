import os

import streamlit as st

HERE = os.path.dirname(os.path.abspath(__file__))

# (file, menu title, roles that may see it)
ALL_PAGES = [
    ("pages/6_Browse_Vehicles.py", "Browse Vehicles", ["customer"]),
    ("pages/7_My_Rentals.py", "My Rentals", ["customer"]),
    ("pages/1_Book_a_Rental.py", "Book a Rental", ["staff", "admin"]),
    ("pages/2_Manage_Rentals.py", "Manage Rentals", ["staff", "admin"]),
    ("pages/3_Customers.py", "Customers", ["staff", "admin"]),
    ("pages/4_Vehicles.py", "Vehicles", ["admin"]),
    ("pages/5_Reports.py", "Reports", ["admin"]),
    ("pages/8_Staff_Approvals.py", "Staff Approvals", ["admin"]),
]

role = st.session_state.get("role")

pages = [st.Page("home.py", title="Home", default=True)]
for path, title, roles in ALL_PAGES:
    if role in roles and os.path.exists(os.path.join(HERE, path)):
        pages.append(st.Page(path, title=title))

st.navigation(pages).run()
