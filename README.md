# User Registration & Validation System

A clean and responsive web application built with ASP.NET Core Razor Pages. This project demonstrates how to implement robust user input validation using Data Annotations, ensuring data integrity through both client-side and server-side checks.

## 🚀 Features

* **User Registration Form:** A streamlined interface collecting Username, Email, Password, and Password Confirmation.
* **Server-Side Validation:** Utilizes built-in C# Data Annotations (`[Required]`, `[EmailAddress]`, `[StringLength]`) to securely validate data on the backend.
* **Custom Validation Logic:** Implements a custom `[MatchPassword]` attribute to verify that the password and confirmation fields match exactly.
* **Client-Side Validation:** Provides real-time, instant feedback in the browser before the form is even submitted, using unobtrusive JavaScript.
* **Comprehensive Error Reporting:** Displays clear validation summaries and individual field-level error messages to guide the user.

## 🛠️ Technologies Used

* **Framework:** ASP.NET Core (Razor Pages)
* **Language:** C#
* **Frontend:** HTML5, CSS
* **Validation:** Data Annotations, jQuery Validation

## 📂 Project Structure

* `Models/UserRegistration.cs`: The data model containing built-in validation rules.
* `Models/MatchPasswordAttribute.cs`: The custom validation logic for password matching.
* `Pages/Register.cshtml`: The UI (Front-End) containing the form and validation message displays.
* `Pages/Register.cshtml.cs`: The PageModel (Back-End) handling form submissions and server-side validation checks.

## 💻 Getting Started

To run this project locally:

1. Clone this repository to your local machine.
2. Open the solution file (`.sln`) in **Visual Studio**.
3. Press `F5` or click the green **Run** button at the top of Visual Studio.
4. Navigate to `/Register` in your web browser to view the form.
