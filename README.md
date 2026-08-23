# Skills International - Student Enrollment System

## What's included

| Form | Purpose |
|---|---|
| `Form1` (LogIn) | Username/Password login, links to Sign Up, Exit |
| `SignUp` | Create a new account (Username, Password, First/Last Name, Email, Mobile, DOB) |
| `Student_Registration` | Reg No selector + Register / Update / Clear / Delete for student records |

Two tables, 
- **Users** — Username, Password, FirstName, LastName, MobileNumber, Email, DOB (Login + Sign Up)
- **Student** — regNo, firstname, lastname, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentname, nic, contactnumber

## One-time setup in Visual Studio

1. Open `StudentEnrollmentSystem.sln` in Visual Studio (2019 or 2022).
2. Right-click the project → **Add → New Item → Service-based Database** → name it `Database1.mdf`. This creates the local database file.
3. Double-click `Database1.mdf` in Solution Explorer to open **SQL Server Object Explorer**, right-click the database → **New Query**.
4. Paste in the contents of `Database_Setup.sql` (in the solution folder) and run it. This creates the `Student` and `Users` tables and seeds two logins:
   - `Admin` / `Skills@123`
   - `Rishon` / `Abcd123!`
5. Press **F5** to run. You should land on the Login screen.

That's it — no hard-coded drive letters. The connection string in `App.config` uses `|DataDirectory|`, so it works on any PC without editing paths.

## Possible follow-ups (per your "Future Improvements")

The Courses/Enrollment and Payment Gateway forms from your slides were shown as
mockups only — no working code for them was in the deck, so they weren't
included here. Say the word if you want a working version of those added too.
