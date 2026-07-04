# M-TAG APPLICATION PORTAL

M-Tag Application Portal is a web-based application designed to make the M-Tag registration process in Pakistan simple, fast, and fully online.

## ❌ The Problem

Currently, people have to visit physical motorway booths to get an M-Tag. This creates many problems such as:
* Long waiting lines
* Time wastage
* Heavy traffic at booths
* Manual paperwork and verification
* Extra travel just for registration

*Many citizens spend hours standing in queues before getting their turn.*

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-03-13 132836.png" width="600">
</p>

## 💡 The Solution

M-Tag Express solves this problem by moving the entire registration process online. 

With this system, users can:
* Apply for M-Tag from home
* Upload vehicle documents online
* Receive approval notifications
* Choose home delivery or booth pickup

*This reduces crowding, saves time, and makes the process easier for both citizens and administration.*

## 🛠️ Technologies Used

* ASP.NET Core MVC
* C#
* SQL Management Studio (Local Database)
* HTML
* CSS
* Bootstrap
* JavaScript

---

## 🚀 Features & User Interface

### 🏠 Home Page
* Displays the latest news and announcements.
* Shows user notifications (e.g., application approvals, complaints).
* Features a custom AI Chatbot designed specifically for M-Tag application assistance.
* A looping background video is playing continuously on the home page.
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041129.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041247.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 050140.png" width="700">
</p>

### 📊 User Dashboard
* Central hub for users.
* Displays all vehicles registered or applied for an M-Tag.
* Users can also access trip calculator and multiple quick tools directly from the dashboard.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 040843.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041619.png" width="700">
</p>



### 🧮 M-Tag Trip Calculator
* Calculates toll costs for single and round trips.
* **Adventure Trip Feature:** Calculates total toll costs for multiple destinations.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 050333.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041809.png" width="700">
</p>
### 🏷️ M-Tag Application Instructions
* Provides clear, visual instructions on how to properly apply the M-Tag sticker to the vehicle's windscreen.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 050248.png" width="700">
</p>

### 💳 Recharge Wallet
* A simulated M-Tag recharge option is available in the application.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041919.png" width="700">
</p>

### 📜 History & Export
* View complete wallet balance history and toll usage.
* Ability to export transaction data directly to an Excel file.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 050014.png" width="700">
</p>

### 🚗 Add Vehicle (AI & OCR Verification)
* Enter required vehicle details (Number Plate, Engine No, Chassis No).
* **Smart OCR:** Upload the vehicle card. The system checks patterns, verifies it is an actual vehicle card (rejects random images), and cross-matches data.
* **Gemini Vision API:** Upload photos of the physical Engine and Chassis numbers. The AI ensures the numbers are engraved on metal (preventing paper fakes) and match the registered data.

<p align="center">
  <img src="./screen shots mtag/apply now.png" width="700">
</p>


### 📝 Apply for M-Tag
* Upload CNIC images (OCR verifies visibility, checks authenticity, and rejects fake/random images).
* Choose fulfillment method:
  * **Home Delivery:** Requires an address and includes additional delivery charges.
  * **Booth Pickup:** Collect it directly from the toll plaza.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 042406.png" width="700">
</p>

### 📧 Email Notifications
* Users receive automated emails upon successful application submission.
* Follow-up emails are sent when an application is either approved or rejected.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045335.png" width="700">
</p>

### 👁️ High Visibility Mode
* Accessibility feature for users struggling with glassmorphism UI.
* Turns all transparent/glass boxes into solid colors for better readability.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041437.png" width="700">
</p>

### 📄 View Application
* Check the current status of the M-Tag application.
* Print a final receipt containing the generated M-Tag ID once approved.
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 042521.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/remove 1.png" width="700">
</p>   
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 043120.png" width="700">
</p>
### 🗺️ Booth Maps
* Integrated maps to search locations and find the nearest physical M-Tag booths.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 043215.png" width="700">
</p>

### ℹ️ About Us, Contact Us, Complaints & Help
* Dedicated pages to learn about the system, get in touch, or report issues/complaints.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 043258.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 043328.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 043409.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 041522.png" width="700">
</p>
---

## 🛡️ Admin Features

### 📋 Admin Dashboard
* View all submitted M-Tag applications.
* Approve applications or reject them (requires adding a short note explaining the rejection reason).

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045502.png" width="700">
</p>
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045620.png" width="700">
</p>
### 💬 Complaints & Queries
* Admin can view all user-submitted complaints and mark them as "Resolved".
<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045537.png" width="700">
</p>

### 📰 Manage News
* Admin can upload new announcements or delete outdated news from the system.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045826.png" width="700">
</p>

### 👥 View Users
* View all registered users with the authority to delete accounts if necessary.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045747.png" width="700">
</p>

### 📈 Analytics
* Visual dashboard showing total system revenue and data on all registered vehicles.

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045850.png" width="700">
</p>

### 🛂 Toll Scanner (RFID Simulator)
* A mock interface where admins can manually enter a number plate to deduct toll tax.
* *Note: In a real-world scenario, this process is handled automatically via RFID cameras at the toll plaza.*

<p align="center">
  <img src="./screen shots mtag/Screenshot 2026-07-02 045934.png" width="700">
</p>
