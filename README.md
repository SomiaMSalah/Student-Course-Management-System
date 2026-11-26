# 🎓 Student Course Management System

![C#](https://shields.io)
![.NET](https://shields.io)
![Visual Studio](https://shields.io)
![Status](https://shields.io)

A console-based Student Course Management System built with C# and .NET. This application streamlines student registration, course enrollment, and academic performance tracking with built-in security for sensitive operations.

---

## ✨ Features

* Student Registration: Easily register new students into the system.
* Course Enrollment: Enroll students in available courses with validation checks to prevent duplicates or invalid entries.
* Grade Management: Set, update, and view student grades for each enrolled course.
* GPA / Average Calculation: Automatically calculate the average degree for students based on their course grades.
* Security & Access Control: Password-protected operations for modifying grades and courses to ensure data integrity.
* Student Directory: Display a comprehensive list of all registered students and their details.

---

## 🔐 Default Credentials (For Testing)

To access restricted administrative actions, use the following default passwords:

| Operation Type | Variable | Default Password |
| :--- | :--- | :---: |
| Grade Modifications | d_pass | 3536 |
| Course Modifications | cn_pass | 2484 |

---

## 📸 Demo / Preview

<img width="1920" height="1020" alt="Screenshot 2026-11-26 210903" src="https://github.com/user-attachments/assets/2e1799cb-eb82-4b16-a2ea-547d0e6dfbd9" />


---

## 🧪 Test Cases & Quality Assurance

The system has been thoroughly tested against core functional and edge-case scenarios:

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
* Visual Studio (or any C# compatible IDE).

### Installation & Running
1. Clone the repository:
  
   git clone https://github.com
   
2. Navigate to the project directory:
  
   cd Student-Course-Management-System
   
3. Run the application:
  
   dotnet run
   
---

## 📂 Project Structure

Student-Course-Management-System/
├── Program.cs        # Main entry point and user interface menu
├── STUDENTS.cs       # Student entity properties and management logic
├── COURSES.cs        # Course entity properties and enrollment logic
└── .gitignore        # Specifies intentionally untracked files to ignore
---

## 🤝 Contributing

Contributions, issues, and feature requests are welcome! Feel free to check the issues page if you want to contribute.

---

## 📝 License

This project is open-source and available under the [MIT License](LICENSE).
