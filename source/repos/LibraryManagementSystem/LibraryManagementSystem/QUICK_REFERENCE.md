# ?? Library Management System - Quick Reference Guide

## ?? Default Login Credentials

| Role | Email | Password |
|------|-------|----------|
| **Admin** | admin@library.com | Admin@123 |
| **Librarian** | librarian@library.com | Librarian@123 |
| **Student** | student@library.com | Student@123 |

---

## ?? Features by Role

### ?? Admin Features
- ? Full access to all modules
- ? Create, Edit, Delete Books
- ? Manage Categories
- ? View all Issued Books
- ? Delete Issued Book records

### ?? Librarian Features
- ? Issue Books to Students
- ? Return Books
- ? Calculate Fines
- ? View all Issued Books
- ? Cannot manage Books or Categories

### ?? Student Features
- ? View all Books
- ? View own Issued Books
- ? Check Due Dates
- ? Check Fines
- ? Cannot issue or return books

---

## ?? Entity Relationships

```
Book (1) ?? (Many) IssuedBook
```

---

## ?? Fine Calculation Rules

- **Default Issue Period:** 14 days
- **Fine Rate:** ?10 per day
- **Formula:** `Fine = (Days Late) × 10`
- **Condition:** Fine applies only if `ReturnDate > DueDate`

**Examples:**
- Book due: Jan 1, Returned: Jan 1 ? Fine = ?0
- Book due: Jan 1, Returned: Jan 5 ? Fine = ?40 (4 days late)
- Book due: Jan 1, Returned: Dec 28 ? Fine = ?0 (returned early)

---

## ?? Book Availability Logic

### When Book is Issued:
```
AvailableCopies = AvailableCopies - 1
Status = "Issued"
```

### When Book is Returned:
```
AvailableCopies = AvailableCopies + 1
Status = "Returned"
Fine = Calculate based on return date
```

---

## ?? File Organization

### Controllers
- `BooksController.cs` - CRUD operations for books
- `CategoriesController.cs` - CRUD operations for categories
- `IssuedBooksController.cs` - Issue and Return logic
- `HomeController.cs` - Home page

### Models
- `Book.cs` - Book entity with validation
- `Category.cs` - Category entity
- `IssuedBook.cs` - Issued book entity with fine calculation

### Views
- `Books/` - All book-related views
- `Categories/` - All category-related views
- `IssuedBooks/` - All issued book views
- `Shared/` - Shared layout and partials

### Data
- `ApplicationDbContext.cs` - EF Core DbContext
- `DbInitializer.cs` - Seeds roles and default users

---

## ?? Navigation Structure

```
Home
??? Books (All users can view)
?   ??? Index (List all books)
?   ??? Create (Admin only)
?   ??? Edit (Admin only)
?   ??? Details (All users)
?   ??? Delete (Admin only)
?
??? Categories (Admin only)
?   ??? Index
?   ??? Create
?   ??? Edit
?   ??? Details
?   ??? Delete
?
??? Issued Books (Authenticated users)
    ??? Index (All issued books)
    ??? Create/Issue (Admin, Librarian)
    ??? Return (Admin, Librarian)
    ??? Details (All users)
    ??? Delete (Admin only)
```

---

## ?? Quick Setup Commands

```bash
# Navigate to project folder
cd LibraryManagementSystem

# Restore packages
dotnet restore

# Apply migrations
dotnet ef database update

# Run application
dotnet run
```

---

## ?? Validation Rules

### Book Model
- ? Title: Required, Max 200 characters
- ? Author: Required, Max 100 characters
- ? ISBN: Optional, Max 20 characters
- ? Category: Optional, Max 50 characters
- ? Quantity: Required, 0-1000
- ? AvailableCopies: Required, 0-1000

### Category Model
- ? Name: Required, Max 100 characters

### IssuedBook Model
- ? BookId: Required
- ? UserId: Required
- ? UserName: Required, Max 100 characters
- ? IssueDate: Required
- ? DueDate: Required
- ? ReturnDate: Optional
- ? Status: Required, Max 20 characters

---

## ?? UI Components

### Bootstrap Classes Used
- `btn btn-primary` - Primary action buttons
- `btn btn-success` - Success/Return buttons
- `btn btn-warning` - Edit buttons
- `btn btn-danger` - Delete buttons
- `btn btn-info` - Info/Details buttons
- `card shadow` - Card components
- `table table-hover` - Data tables
- `badge bg-success/warning/danger` - Status badges
- `alert alert-*` - Notification messages

### Bootstrap Icons Used
- `bi-book` - Library icon
- `bi-book-half` - Books icon
- `bi-bookmark` - Categories icon
- `bi-card-checklist` - Issued books icon
- `bi-plus-circle` - Add/Create icon
- `bi-pencil` - Edit icon
- `bi-trash` - Delete icon
- `bi-eye` - View/Details icon
- `bi-arrow-return-left` - Return icon
- `bi-person-circle` - User profile icon

---

## ?? Important Dates for Demo

### Sample Data to Add:

**Books:**
1. "The Great Gatsby" by F. Scott Fitzgerald
2. "To Kill a Mockingbird" by Harper Lee
3. "1984" by George Orwell
4. "Pride and Prejudice" by Jane Austen
5. "The Catcher in the Rye" by J.D. Salinger

**Categories:**
1. Fiction
2. Science
3. History
4. Technology
5. Biography

**Sample Issue Scenarios:**
1. On-time return (no fine)
2. Late return (with fine)
3. Currently issued (not returned yet)

---

## ?? Viva Questions & Answers

### Q1: Why did you use MVC pattern?
**A:** MVC provides separation of concerns, making code easier to maintain and test. Model handles data, View handles UI, Controller handles logic.

### Q2: What is Entity Framework Core?
**A:** ORM (Object-Relational Mapper) that allows us to work with databases using C# objects instead of SQL queries.

### Q3: What is Code First approach?
**A:** We define classes first, and EF Core creates database tables from those classes using migrations.

### Q4: How does authentication work?
**A:** Using ASP.NET Core Identity with cookie-based authentication. Passwords are hashed and stored securely.

### Q5: How is fine calculated?
**A:** Fine = (Return Date - Due Date) × ?10 per day. Only if book is returned late.

### Q6: What are migrations?
**A:** Version control for database schema. Each migration tracks database changes.

### Q7: What is Identity?
**A:** Built-in authentication and authorization system for ASP.NET Core.

### Q8: What are Razor Views?
**A:** HTML templates with C# code using @ syntax. Compiled into classes at runtime.

### Q9: What is Dependency Injection?
**A:** Design pattern where dependencies are provided by framework. Used for DbContext, UserManager, etc.

### Q10: What is authorization?
**A:** Using `[Authorize(Roles = "...")]` attribute to restrict access based on user roles.

---

## ?? Common Issues Quick Fix

| Issue | Solution |
|-------|----------|
| Build fails | `dotnet clean` then `dotnet build` |
| Database error | `dotnet ef database drop` then `dotnet ef database update` |
| Login fails | Check default credentials above |
| Views not found | Check folder names: Books, Categories, IssuedBooks |
| Icons not showing | Check internet connection (CDN) |
| Roles not working | Ensure user is assigned correct role |

---

## ?? Project Statistics

- **Total Controllers:** 4 (Home, Books, Categories, IssuedBooks)
- **Total Models:** 3 (Book, Category, IssuedBook)
- **Total Views:** ~20 (Index, Create, Edit, Delete, Details for each)
- **Total Roles:** 3 (Admin, Librarian, Student)
- **Lines of Code:** ~2000+
- **Database Tables:** 6 (Books, Categories, IssuedBooks + Identity tables)

---

## ? Pre-Presentation Checklist

- [ ] Database is created and seeded
- [ ] All default users can login
- [ ] Sample books are added
- [ ] Sample categories are created
- [ ] At least one book is issued
- [ ] At least one book is returned (with/without fine)
- [ ] All roles tested
- [ ] Code is clean and commented
- [ ] README is updated with your details
- [ ] Screenshots are ready (optional)

---

## ?? Screenshots to Prepare

1. Home Page
2. Books List
3. Add Book Form
4. Categories List
5. Issue Book Form
6. Issued Books List
7. Return Book Page (showing fine calculation)
8. Login Page
9. User Profile Page
10. Database Diagram

---

**Remember:** 
- Speak confidently about your code
- Explain business logic clearly
- Demonstrate all features
- Be ready for "What if" questions
- Know the technologies used

**All the Best! ???**
