using Microsoft.AspNetCore.Identity;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Roles
            await SeedRoles(roleManager);

            // Seed Users
            await SeedUsers(userManager);

            // Seed Categories
            await SeedCategories(context);

            // Seed Books
            await SeedBooks(context);

            // Seed Issued Books (with realistic data)
            await SeedIssuedBooks(context, userManager);
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "Librarian", "Student" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static async Task SeedUsers(UserManager<IdentityUser> userManager)
        {
            // Create Admin User
            await CreateUserIfNotExists(userManager, "admin@library.com", "Admin@123", "Admin");

            // Create Librarian User
            await CreateUserIfNotExists(userManager, "librarian@library.com", "Librarian@123", "Librarian");

            // Create Student Users
            await CreateUserIfNotExists(userManager, "student@library.com", "Student@123", "Student");
            await CreateUserIfNotExists(userManager, "john.doe@student.com", "Student@123", "Student");
            await CreateUserIfNotExists(userManager, "jane.smith@student.com", "Student@123", "Student");
            await CreateUserIfNotExists(userManager, "bob.wilson@student.com", "Student@123", "Student");
            await CreateUserIfNotExists(userManager, "alice.brown@student.com", "Student@123", "Student");
        }

        private static async Task CreateUserIfNotExists(UserManager<IdentityUser> userManager, string email, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                var newUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createUser = await userManager.CreateAsync(newUser, password);
                if (createUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(newUser, role);
                }
            }
        }

        private static async Task SeedCategories(ApplicationDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return; // Categories already exist

            var categories = new List<Category>
            {
                new Category { Name = "Fiction" },
                new Category { Name = "Science" },
                new Category { Name = "History" },
                new Category { Name = "Technology" },
                new Category { Name = "Biography" },
                new Category { Name = "Mathematics" },
                new Category { Name = "Literature" },
                new Category { Name = "Philosophy" },
                new Category { Name = "Programming" },
                new Category { Name = "Self-Help" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        private static async Task SeedBooks(ApplicationDbContext context)
        {
            if (await context.Books.AnyAsync())
                return; // Books already exist

            var books = new List<Book>
            {
                // Fiction
                new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", Category = "Fiction", Quantity = 5, AvailableCopies = 3 },
                new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "978-0061120084", Category = "Fiction", Quantity = 4, AvailableCopies = 2 },
                new Book { Title = "1984", Author = "George Orwell", ISBN = "978-0451524935", Category = "Fiction", Quantity = 6, AvailableCopies = 4 },
                new Book { Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "978-0141439518", Category = "Fiction", Quantity = 3, AvailableCopies = 3 },
                new Book { Title = "The Catcher in the Rye", Author = "J.D. Salinger", ISBN = "978-0316769174", Category = "Fiction", Quantity = 4, AvailableCopies = 1 },
                new Book { Title = "Animal Farm", Author = "George Orwell", ISBN = "978-0451526342", Category = "Fiction", Quantity = 5, AvailableCopies = 5 },
                new Book { Title = "Brave New World", Author = "Aldous Huxley", ISBN = "978-0060850524", Category = "Fiction", Quantity = 3, AvailableCopies = 2 },

                // Science
                new Book { Title = "A Brief History of Time", Author = "Stephen Hawking", ISBN = "978-0553380163", Category = "Science", Quantity = 5, AvailableCopies = 4 },
                new Book { Title = "The Origin of Species", Author = "Charles Darwin", ISBN = "978-0451529060", Category = "Science", Quantity = 3, AvailableCopies = 2 },
                new Book { Title = "Cosmos", Author = "Carl Sagan", ISBN = "978-0345539434", Category = "Science", Quantity = 4, AvailableCopies = 4 },
                new Book { Title = "The Selfish Gene", Author = "Richard Dawkins", ISBN = "978-0198788607", Category = "Science", Quantity = 3, AvailableCopies = 1 },

                // History
                new Book { Title = "Sapiens", Author = "Yuval Noah Harari", ISBN = "978-0062316097", Category = "History", Quantity = 6, AvailableCopies = 3 },
                new Book { Title = "Guns, Germs, and Steel", Author = "Jared Diamond", ISBN = "978-0393317558", Category = "History", Quantity = 3, AvailableCopies = 3 },
                new Book { Title = "The Silk Roads", Author = "Peter Frankopan", ISBN = "978-1101912379", Category = "History", Quantity = 4, AvailableCopies = 2 },

                // Technology & Programming
                new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "978-0132350884", Category = "Technology", Quantity = 5, AvailableCopies = 2 },
                new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "978-0135957059", Category = "Technology", Quantity = 4, AvailableCopies = 3 },
                new Book { Title = "Design Patterns", Author = "Gang of Four", ISBN = "978-0201633610", Category = "Technology", Quantity = 3, AvailableCopies = 1 },
                new Book { Title = "You Don't Know JS", Author = "Kyle Simpson", ISBN = "978-1491904244", Category = "Programming", Quantity = 5, AvailableCopies = 5 },
                new Book { Title = "Python Crash Course", Author = "Eric Matthes", ISBN = "978-1593279288", Category = "Programming", Quantity = 6, AvailableCopies = 4 },

                // Biography
                new Book { Title = "Steve Jobs", Author = "Walter Isaacson", ISBN = "978-1451648539", Category = "Biography", Quantity = 4, AvailableCopies = 2 },
                new Book { Title = "The Diary of a Young Girl", Author = "Anne Frank", ISBN = "978-0553296983", Category = "Biography", Quantity = 5, AvailableCopies = 5 },
                new Book { Title = "Long Walk to Freedom", Author = "Nelson Mandela", ISBN = "978-0316548182", Category = "Biography", Quantity = 3, AvailableCopies = 3 },

                // Mathematics
                new Book { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", ISBN = "978-0262033848", Category = "Mathematics", Quantity = 3, AvailableCopies = 1 },
                new Book { Title = "Calculus", Author = "James Stewart", ISBN = "978-1285740621", Category = "Mathematics", Quantity = 4, AvailableCopies = 4 },

                // Literature
                new Book { Title = "The Complete Works of Shakespeare", Author = "William Shakespeare", ISBN = "978-0517053614", Category = "Literature", Quantity = 6, AvailableCopies = 4 },
                new Book { Title = "The Odyssey", Author = "Homer", ISBN = "978-0140268867", Category = "Literature", Quantity = 3, AvailableCopies = 2 },
                new Book { Title = "Divine Comedy", Author = "Dante Alighieri", ISBN = "978-0142437223", Category = "Literature", Quantity = 2, AvailableCopies = 2 },

                // Philosophy
                new Book { Title = "Meditations", Author = "Marcus Aurelius", ISBN = "978-0812968255", Category = "Philosophy", Quantity = 4, AvailableCopies = 3 },
                new Book { Title = "The Republic", Author = "Plato", ISBN = "978-0140449140", Category = "Philosophy", Quantity = 3, AvailableCopies = 3 },
                new Book { Title = "Beyond Good and Evil", Author = "Friedrich Nietzsche", ISBN = "978-0679724650", Category = "Philosophy", Quantity = 2, AvailableCopies = 2 },

                // Self-Help
                new Book { Title = "Atomic Habits", Author = "James Clear", ISBN = "978-0735211292", Category = "Self-Help", Quantity = 7, AvailableCopies = 5 },
                new Book { Title = "The 7 Habits of Highly Effective People", Author = "Stephen Covey", ISBN = "978-1982137274", Category = "Self-Help", Quantity = 5, AvailableCopies = 4 }
            };

            await context.Books.AddRangeAsync(books);
            await context.SaveChangesAsync();
        }

        private static async Task SeedIssuedBooks(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            if (await context.IssuedBooks.AnyAsync())
                return; // Issued books already exist

            var studentUser = await userManager.FindByEmailAsync("student@library.com");
            var johnDoe = await userManager.FindByEmailAsync("john.doe@student.com");
            var janeSmith = await userManager.FindByEmailAsync("jane.smith@student.com");
            var bobWilson = await userManager.FindByEmailAsync("bob.wilson@student.com");

            if (studentUser == null || johnDoe == null || janeSmith == null || bobWilson == null)
                return; // Users don't exist

            var books = await context.Books.ToListAsync();
            if (!books.Any())
                return; // No books to issue

            var issuedBooks = new List<IssuedBook>
            {
                // Currently Issued (not returned)
                new IssuedBook
                {
                    BookId = books[0].BookId, // The Great Gatsby
                    UserId = johnDoe.Id,
                    UserName = "John Doe",
                    IssueDate = DateTime.Now.AddDays(-10),
                    DueDate = DateTime.Now.AddDays(4), // Due in 4 days
                    ReturnDate = null,
                    Fine = 0,
                    Status = "Issued"
                },
                new IssuedBook
                {
                    BookId = books[1].BookId, // To Kill a Mockingbird
                    UserId = janeSmith.Id,
                    UserName = "Jane Smith",
                    IssueDate = DateTime.Now.AddDays(-5),
                    DueDate = DateTime.Now.AddDays(9), // Due in 9 days
                    ReturnDate = null,
                    Fine = 0,
                    Status = "Issued"
                },
                new IssuedBook
                {
                    BookId = books[4].BookId, // The Catcher in the Rye
                    UserId = bobWilson.Id,
                    UserName = "Bob Wilson",
                    IssueDate = DateTime.Now.AddDays(-20),
                    DueDate = DateTime.Now.AddDays(-6), // Overdue by 6 days
                    ReturnDate = null,
                    Fine = 0, // Will be calculated on return
                    Status = "Issued"
                },

                // Returned on time (no fine)
                new IssuedBook
                {
                    BookId = books[2].BookId, // 1984
                    UserId = studentUser.Id,
                    UserName = "Student User",
                    IssueDate = DateTime.Now.AddDays(-25),
                    DueDate = DateTime.Now.AddDays(-11),
                    ReturnDate = DateTime.Now.AddDays(-12), // Returned 1 day early
                    Fine = 0,
                    Status = "Returned"
                },

                // Returned late (with fine)
                new IssuedBook
                {
                    BookId = books[6].BookId, // Brave New World
                    UserId = janeSmith.Id,
                    UserName = "Jane Smith",
                    IssueDate = DateTime.Now.AddDays(-30),
                    DueDate = DateTime.Now.AddDays(-16),
                    ReturnDate = DateTime.Now.AddDays(-11), // 5 days late
                    Fine = 50, // 5 days × ?10
                    Status = "Returned"
                },
                new IssuedBook
                {
                    BookId = books[10].BookId, // The Selfish Gene
                    UserId = johnDoe.Id,
                    UserName = "John Doe",
                    IssueDate = DateTime.Now.AddDays(-40),
                    DueDate = DateTime.Now.AddDays(-26),
                    ReturnDate = DateTime.Now.AddDays(-23), // 3 days late
                    Fine = 30, // 3 days × ?10
                    Status = "Returned"
                },

                // More returned books
                new IssuedBook
                {
                    BookId = books[14].BookId, // Clean Code
                    UserId = bobWilson.Id,
                    UserName = "Bob Wilson",
                    IssueDate = DateTime.Now.AddDays(-35),
                    DueDate = DateTime.Now.AddDays(-21),
                    ReturnDate = DateTime.Now.AddDays(-22), // Returned 1 day early
                    Fine = 0,
                    Status = "Returned"
                },
                new IssuedBook
                {
                    BookId = books[18].BookId, // Steve Jobs
                    UserId = studentUser.Id,
                    UserName = "Student User",
                    IssueDate = DateTime.Now.AddDays(-50),
                    DueDate = DateTime.Now.AddDays(-36),
                    ReturnDate = DateTime.Now.AddDays(-30), // 6 days late
                    Fine = 60, // 6 days × ?10
                    Status = "Returned"
                },

                // More currently issued books
                new IssuedBook
                {
                    BookId = books[11].BookId, // Sapiens
                    UserId = studentUser.Id,
                    UserName = "Student User",
                    IssueDate = DateTime.Now.AddDays(-7),
                    DueDate = DateTime.Now.AddDays(7), // Due in 7 days
                    ReturnDate = null,
                    Fine = 0,
                    Status = "Issued"
                },
                new IssuedBook
                {
                    BookId = books[21].BookId, // Introduction to Algorithms
                    UserId = janeSmith.Id,
                    UserName = "Jane Smith",
                    IssueDate = DateTime.Now.AddDays(-12),
                    DueDate = DateTime.Now.AddDays(2), // Due in 2 days
                    ReturnDate = null,
                    Fine = 0,
                    Status = "Issued"
                }
            };

            await context.IssuedBooks.AddRangeAsync(issuedBooks);
            await context.SaveChangesAsync();
        }

        // Keep the old method for backward compatibility
        public static async Task SeedRoles(IServiceProvider serviceProvider)
        {
            await SeedData(serviceProvider);
        }
    }
}
