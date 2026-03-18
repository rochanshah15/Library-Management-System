# Library Management System - College Project

A complete **Library Management System** built using **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core Identity**.

---

## ?? Project Overview

This is a simple, clean, and beginner-friendly Library Management System designed as a college project. It follows the classic MVC pattern without over-engineering.

---

## ??? Tech Stack

- **ASP.NET Core MVC (.NET 8)**
- **C#**
- **Entity Framework Core (Code First)**
- **SQL Server (LocalDB)**
- **ASP.NET Core Identity (Individual Accounts)**
- **Razor Views**
- **Bootstrap 5**
- **Bootstrap Icons**
- **Visual Studio 2022**

---

## ?? User Roles

1. **Admin**
   - Manage Books (Add, Edit, Delete)
   - Manage Categories
   - View all issued books
   - Full system control

2. **Librarian**
   - Issue books to students
   - Process book returns
   - Calculate fines
   - Track book availability

3. **Student**
   - View available books
   - Check own issued books
   - View due dates
   - Check fine status

---

## ?? Features

### Book Management
- Add, Edit, Delete, and View Books
- Track available copies
- ISBN and Category support

### Category Management
- Create and manage book categories
- Admin-only access

### Book Issue & Return
- Issue books to students
- Track issue date and due date
- Process book returns
- Real-time availability updates

### Fine Calculation
- Automatic fine calculation
- ?10 per day after due date
- Fine displayed on return

### Role-Based Authorization
- Secure access control
- Different permissions for each role

---

## ?? Database Entities

### 1. Book
- BookId (Primary Key)
- Title
- Author
- ISBN
- Category
- Quantity
- AvailableCopies

### 2. Category
- CategoryId (Primary Key)
- Name

### 3. IssuedBook
- IssueId (Primary Key)
- BookId (Foreign Key)
- UserId
- UserName
- IssueDate
- DueDate
- ReturnDate (Nullable)
- Fine
- Status (Issued/Returned)

---

## ?? Installation & Setup

### Prerequisites
- Visual Studio 2022
- .NET 8 SDK
- SQL Server (LocalDB comes with Visual Studio)

### Steps to Run

1. **Clone/Download the Project**
   ```bash
   git clone <your-repo-url>
   cd LibraryManagementSystem
   ```

2. **Open in Visual Studio 2022**
   - Open `LibraryManagementSystem.sln`

3. **Update Connection String (if needed)**
   - Open `appsettings.json`
   - Connection string is already configured for LocalDB:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
   ```

4. **Apply Migrations (if not already done)**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   - Press `F5` or click "Run" in Visual Studio
   - The application will open in your browser

6. **Default Login Credentials**

   **Admin:**
   - Email: `admin@library.com`
   - Password: `Admin@123`

   **Librarian:**
   - Email: `librarian@library.com`
   - Password: `Librarian@123`

   **Student:**
   - Email: `student@library.com`
   - Password: `Student@123`

---

## ?? Project Structure

```
LibraryManagementSystem/
?
??? Areas/
?   ??? Identity/
?       ??? Pages/
?           ??? Account/
?               ??? Login.cshtml
?               ??? Register.cshtml
?               ??? Logout.cshtml
?               ??? Manage/
?
??? Controllers/
?   ??? BooksController.cs
?   ??? CategoriesController.cs
?   ??? IssuedBooksController.cs
?   ??? HomeController.cs
?
??? Data/
?   ??? ApplicationDbContext.cs
?   ??? DbInitializer.cs
?
??? Models/
?   ??? Book.cs
?   ??? Category.cs
?   ??? IssuedBook.cs
?   ??? ErrorViewModel.cs
?
??? Views/
?   ??? Books/
?   ?   ??? Index.cshtml
?   ?   ??? Create.cshtml
?   ?   ??? Edit.cshtml
?   ?   ??? Details.cshtml
?   ?   ??? Delete.cshtml
?   ?
?   ??? Categories/
?   ?   ??? Index.cshtml
?   ?   ??? Create.cshtml
?   ?   ??? Edit.cshtml
?   ?   ??? Details.cshtml
?   ?   ??? Delete.cshtml
?   ?
?   ??? IssuedBooks/
?   ?   ??? Index.cshtml
?   ?   ??? Create.cshtml
?   ?   ??? Return.cshtml
?   ?   ??? Details.cshtml
?   ?   ??? Delete.cshtml
?   ?
?   ??? Home/
?   ?   ??? Index.cshtml
?   ?
?   ??? Shared/
?       ??? _Layout.cshtml
?       ??? _LoginPartial.cshtml
?       ??? Error.cshtml
?
??? appsettings.json
??? Program.cs
```

---

## ?? How to Use

### As Admin
1. Login with admin credentials
2. Navigate to "Books" to manage books
3. Navigate to "Categories" to manage categories
4. View all issued books

### As Librarian
1. Login with librarian credentials
2. Navigate to "Issued Books"
3. Click "Issue New Book" to issue a book
4. Click "Return" to process book returns
5. Fine is automatically calculated if overdue

### As Student
1. Login with student credentials
2. View available books
3. Check your issued books
4. View due dates and fines

---

## ?? Business Logic

### Book Issue
- When a book is issued:
  - `AvailableCopies` decreases by 1
  - Issue date and due date are recorded
  - Status set to "Issued"

### Book Return
- When a book is returned:
  - `AvailableCopies` increases by 1
  - Return date is recorded
  - Fine is calculated if overdue
  - Status set to "Returned"

### Fine Calculation
- Formula: `Fine = (Days Late) × ?10`
- Fine only applies if `ReturnDate > DueDate`
- Default issue period: 14 days

---

## ?? Security Features

- ASP.NET Core Identity for authentication
- Role-based authorization using `[Authorize(Roles = "...")]`
- Password requirements enforced
- Secure cookie-based authentication

---

## ?? Notes for Viva/Presentation

1. **Why MVC?**
   - Separation of concerns
   - Easy to maintain and test
   - Industry standard for web applications

2. **Why Entity Framework Core?**
   - Code First approach
   - Easy database migrations
   - LINQ support for queries
   - Automatic relationship management

3. **Why Identity?**
   - Built-in authentication and authorization
   - Secure password hashing
   - Role management out of the box

4. **Key Features to Highlight:**
   - Role-based access control
   - Automatic fine calculation
   - Real-time book availability
   - Clean and responsive UI
   - Input validation

---

## ?? Future Enhancements (if asked)

- Email notifications for due dates
- Book reservation system
- Barcode scanning for books
- Reports and analytics
- Export to PDF/Excel
- Student profile with photo
- Book search and filters
- Reading history

---

## ?? Support

For any issues or questions, please contact your project supervisor or instructor.

---

## ?? License

This is a college project for educational purposes.

---

## ????? Author

**[Your Name]**  
**[Your College Name]**  
**[Your Department]**  
**[Year]**

---

**Happy Learning! ???**
