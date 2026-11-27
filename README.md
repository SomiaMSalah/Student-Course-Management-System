# 🎓 Student Course Management System

<p align="left">
  <img src="https://shields.io" alt="C#" />
  <img src="https://shields.io" alt=".NET" />
  <img src="https://shields.io" alt="Visual Studio" />
  <img src="https://shields.io" alt="Status" />
</p>
A console-based Student Course Management System built with C# and .NET. This application streamlines student registration, course enrollment, and academic performance tracking with built-in access control and defensive input handling.

---

## ✨ Features

* Student Registration & Directory: Register new students by ID or list all currently registered students (-1 shortcut).
* Course Enrollment & Validation: Enroll students in available courses (Math, Physics, Programming) with case-insensitive checks to prevent duplicate or invalid entries.
* Grade Management: Set, update, and view student grades with automated performance feedback.
* GPA / Average Calculation: Dynamically calculate the average degree for each student based on recorded grades.
* Role-Based Access Control: Password-protected administrative and instructor layers inside custom indexers to safeguard grade entries and course modifications.

---

## 🛠️ Technical Highlights

* Overloaded Custom Indexers: Implemented both int-based (course code renaming) and string-based (grade assignment/retrieval) indexers inside the Course struct.
* Defensive Programming: Utilized int.TryParse with out parameters, .Trim(), and StringComparer.OrdinalIgnoreCase to prevent runtime crashes and ensure clean data lookups.
* Exception Handling: Structured try-catch blocks handling KeyNotFoundException for ungraded courses.

---

## 🔐 Default Credentials (For Testing)

To access restricted administrative actions, use the following default passwords:

| Operation Type | Variable | Default Password |
| :--- | :--- | :---: |
| Grade Modifications (Instructor) | d_pass | 3536 |
| Course Renaming (Admin) | cn_pass | 2484 |

---

## 📸 Demo / Preview
<img width="759" height="955" alt="Screenshot 2026-11-27 081509" src="https://github.com/user-attachments/assets/ee16f3ca-addb-420a-8a45-a490a05d8162" />


---

## 🧪 Test Cases & Quality Assurance

The system has been verified against 6 core functional and edge-case scenarios:

| Test ID | Test Scenario | Status |
| :--- | :--- | :---: |
| Test 1 | Register Student | ✅ Passed |
| Test 2 | Invalid Course Handling | ✅ Passed |
| Test 3 | Duplicate Course Prevention | ✅ Passed |
| Test 4 | List All Registered Students | ✅ Passed |
| Test 5 | Average Degree Calculation | ✅ Passed |
| Test 6 | Enrollment Validation | ✅ Passed |

---

## 🚀 Getting Started

### Prerequisites
* [.NET SDK](https://microsoft.com) installed on your machine.
* Visual Studio or VS Code.

### Installation & Running
1. Clone the repository:
  
   git clone https://github.com/SomiaMSalah/Student-Course-Management-System.git
   
2. Navigate to the project directory:
  
   cd Student-Course-Management-System
   
3. Run the application:
  
   dotnet run
   
---

## 📂 Project Structure

Student-Course-Management-System/
├── Program.cs        # Main entry point and student lookup loop
├── STUDENTS.cs       # Student entity properties and interactive student menu
├── COURSES.cs        # Course struct, overloaded indexers, and grade calculations
└── .gitignore        # Specifies intentionally untracked files to ignore
---

## 🤝 Contributing

Contributions, issues, and feature requests are welcome! Feel free to check the issues page if you want to contribute.

---

## 📝 License

This project is open-source and available under the [MIT License](LICENSE).
