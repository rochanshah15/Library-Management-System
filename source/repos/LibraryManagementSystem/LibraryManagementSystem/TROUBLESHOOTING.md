# ??? Troubleshooting Guide

## Common Issues and Solutions

### 1. Database Connection Issues

**Problem:** Cannot connect to database

**Solution:**
```bash
# Check if LocalDB is installed
sqllocaldb info

# If not installed, install SQL Server Express
# Or update connection string in appsettings.json to use your SQL Server instance
```

---

### 2. Migration Issues

**Problem:** Migration already exists or failed

**Solution:**
```bash
# Remove last migration
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

---

### 3. Build Errors

**Problem:** Missing packages or references

**Solution:**
```bash
# Restore packages
dotnet restore

# Clean and rebuild
dotnet clean
dotnet build
```

---

### 4. Login Issues

**Problem:** Cannot login with default credentials

**Solution:**
1. Check if roles are seeded properly
2. Delete the database and recreate:
```bash
dotnet ef database drop
dotnet ef database update
```
3. Run the application - roles will be seeded automatically

---

### 5. Authorization Issues

**Problem:** Access denied errors

**Solution:**
- Ensure you're logged in with the correct role
- Admin: Full access
- Librarian: Issue/Return books
- Student: View only

---

### 6. Fine Not Calculating

**Problem:** Fine shows ?0 even when overdue

**Solution:**
- Check that the return date is after the due date
- The `CalculateFine()` method is called in the Return action
- Fine formula: `(ReturnDate - DueDate).Days × 10`

---

### 7. Book Availability Not Updating

**Problem:** Available copies not changing

**Solution:**
- Check the Issue and Return controllers
- Ensure `AvailableCopies` is updated in both actions
- Issue: `book.AvailableCopies--`
- Return: `book.AvailableCopies++`

---

### 8. Views Not Loading

**Problem:** 404 or view not found errors

**Solution:**
1. Ensure views are in correct folders:
   - `Views/Books/Index.cshtml`
   - `Views/Categories/Index.cshtml`
   - `Views/IssuedBooks/Index.cshtml`
2. Check controller action names match view names
3. Rebuild the solution

---

### 9. Bootstrap Icons Not Showing

**Problem:** Icons appear as squares or not showing

**Solution:**
- Check internet connection (CDN required)
- Or download Bootstrap Icons and add to wwwroot
- Verify this line in _Layout.cshtml:
```html
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css">
```

---

### 10. Role Seeding Issues

**Problem:** Default users not created

**Solution:**
1. Check `DbInitializer.cs` for errors
2. Ensure `SeedRoles()` is called in `Program.cs`
3. Check logs for errors
4. Manually create roles and users if needed

---

## Testing Checklist

### Admin Testing
- ? Login as admin
- ? Create a book
- ? Edit a book
- ? Delete a book
- ? Create a category
- ? View all issued books

### Librarian Testing
- ? Login as librarian
- ? Issue a book to a student
- ? Return a book (on time)
- ? Return a book (late - check fine calculation)
- ? Cannot access admin features

### Student Testing
- ? Login as student
- ? View available books
- ? View own issued books
- ? Cannot issue books
- ? Cannot access admin/librarian features

---

## Database Management

### View Tables in SQL Server
1. Open **SQL Server Object Explorer** in Visual Studio
2. Expand **(localdb)\mssqllocaldb**
3. Expand **Databases** ? **LibraryManagementDB**
4. Expand **Tables**

### Useful Queries

**View all books:**
```sql
SELECT * FROM Books
```

**View all issued books:**
```sql
SELECT * FROM IssuedBooks
```

**View all users:**
```sql
SELECT * FROM AspNetUsers
```

**View user roles:**
```sql
SELECT u.Email, r.Name as Role
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id
```

**Reset database:**
```sql
DROP DATABASE LibraryManagementDB
```
Then run: `dotnet ef database update`

---

## Performance Tips

1. **Add Indexes** (for large datasets):
```csharp
modelBuilder.Entity<Book>()
    .HasIndex(b => b.Title);
```

2. **Lazy Loading** (already configured):
   - Navigation properties load on demand
   - Better performance

3. **Validation**:
   - Client-side validation using jQuery
   - Server-side validation using DataAnnotations

---

## Deployment Checklist

### Before Deployment:
- [ ] Update connection string for production database
- [ ] Change default passwords
- [ ] Enable HTTPS
- [ ] Add error logging
- [ ] Test all features
- [ ] Backup database
- [ ] Remove development tools

### Production Connection String Example:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=LibraryManagementDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=true"
  }
}
```

---

## Useful Commands

### Entity Framework
```bash
# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove

# Drop database
dotnet ef database drop

# Generate SQL script
dotnet ef migrations script
```

### .NET CLI
```bash
# Build project
dotnet build

# Run project
dotnet run

# Clean project
dotnet clean

# Restore packages
dotnet restore

# Add package
dotnet add package PackageName
```

---

## Contact for Help

If you face any issues:
1. Check this troubleshooting guide
2. Check error logs in Output window
3. Search the error message online
4. Contact your project guide
5. Check ASP.NET Core documentation

---

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.0/)
- [Identity Documentation](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)

---

**Good Luck with Your Project! ??**
