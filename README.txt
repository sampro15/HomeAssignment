README:

Forms & Users System: A Quick Summary
This is a complete web application built with a modern tech stack to handle user accounts and manage submitted data.

What It Does?
This system has two main user types:

Standard Users:
1.They can Log In and Register using email and a password.
2.They access a Form Submission Screen where they fill out fields (some are required, some are optional).
3.The system confirms all data is valid before saving it.

Admins (Management):
1.They are automatically designated with an "Admin" role after logging in.
2.They get a secure Admin Dashboard where they can see every single form submission in a table.
3.They can click to see full details for any specific entry.
4.They can delete any specific entry.
5.They can download all the data instantly as an Excel file for reporting.

--------------------------------------------------------------------------------------------------------

# Backend
- .NET Core 8.0
- Entity Framework Core (SQLite)
- JWT Authentication
- EPPlus (Excel export)
- BCrypt (Password hashing)

# Frontend
- React 18
- TypeScript
- Material-UI (MUI)
- Redux Toolkit
- React Router
- Axios
- Vite

# Prerequisites
- .NET 8.0 SDK
- Node.js 20+ (tested with v20.19.6, Vite 5.4.0)
- npm 


Getting Started:
1.Start the API: Run "dotnet run" in the FormsManagement.Api folder.
2.Start the UI: Run "npm install" then "npm run dev" in the FormsManagementUI folder.
3.Log In: Use the default admin account: Email: admin@example.com / Password: Admin123!

The frontend will be available at: http://localhost:5173(Vite default port)
The API will be available at: http://localhost:5244
Swagger UI will be available at: http://localhost:5244/swagger