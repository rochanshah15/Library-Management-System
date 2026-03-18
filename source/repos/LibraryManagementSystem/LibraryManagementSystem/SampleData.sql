-- =============================================
-- Sample Data for Library Management System
-- Run this script after creating the database
-- =============================================

-- Insert Sample Categories
INSERT INTO Categories (Name) VALUES
('Fiction'),
('Science'),
('History'),
('Technology'),
('Biography'),
('Mathematics'),
('Literature'),
('Philosophy');

-- Insert Sample Books
INSERT INTO Books (Title, Author, ISBN, Category, Quantity, AvailableCopies) VALUES
('The Great Gatsby', 'F. Scott Fitzgerald', '978-0743273565', 'Fiction', 5, 5),
('To Kill a Mockingbird', 'Harper Lee', '978-0061120084', 'Fiction', 4, 4),
('1984', 'George Orwell', '978-0451524935', 'Fiction', 6, 6),
('Pride and Prejudice', 'Jane Austen', '978-0141439518', 'Fiction', 3, 3),
('The Catcher in the Rye', 'J.D. Salinger', '978-0316769174', 'Fiction', 4, 4),

('A Brief History of Time', 'Stephen Hawking', '978-0553380163', 'Science', 5, 5),
('The Origin of Species', 'Charles Darwin', '978-0451529060', 'Science', 3, 3),
('Cosmos', 'Carl Sagan', '978-0345539434', 'Science', 4, 4),

('Sapiens', 'Yuval Noah Harari', '978-0062316097', 'History', 6, 6),
('Guns, Germs, and Steel', 'Jared Diamond', '978-0393317558', 'History', 3, 3),

('Clean Code', 'Robert C. Martin', '978-0132350884', 'Technology', 5, 5),
('The Pragmatic Programmer', 'Andrew Hunt', '978-0135957059', 'Technology', 4, 4),
('Design Patterns', 'Gang of Four', '978-0201633610', 'Technology', 3, 3),

('Steve Jobs', 'Walter Isaacson', '978-1451648539', 'Biography', 4, 4),
('The Diary of a Young Girl', 'Anne Frank', '978-0553296983', 'Biography', 5, 5),

('Introduction to Algorithms', 'Thomas H. Cormen', '978-0262033848', 'Mathematics', 3, 3),
('Calculus', 'James Stewart', '978-1285740621', 'Mathematics', 4, 4),

('The Complete Works of Shakespeare', 'William Shakespeare', '978-0517053614', 'Literature', 6, 6),
('The Odyssey', 'Homer', '978-0140268867', 'Literature', 3, 3),

('Meditations', 'Marcus Aurelius', '978-0812968255', 'Philosophy', 4, 4),
('The Republic', 'Plato', '978-0140449140', 'Philosophy', 3, 3);

-- Sample Issued Books (for demonstration)
-- Note: You'll need to replace @StudentUserId with actual User IDs from AspNetUsers table

-- To get User IDs, run this query first:
-- SELECT Id, Email FROM AspNetUsers WHERE Email = 'student@library.com'

-- Example (replace 'USER_ID_HERE' with actual ID):
-- INSERT INTO IssuedBooks (BookId, UserId, UserName, IssueDate, DueDate, ReturnDate, Fine, Status)
-- VALUES 
-- (1, 'USER_ID_HERE', 'John Doe', '2026-02-15', '2026-03-01', NULL, 0, 'Issued'),
-- (2, 'USER_ID_HERE', 'Jane Smith', '2026-02-10', '2026-02-24', '2026-02-23', 0, 'Returned'),
-- (3, 'USER_ID_HERE', 'Bob Wilson', '2026-01-20', '2026-02-03', '2026-02-10', 70, 'Returned');

-- =============================================
-- Useful Queries for Testing
-- =============================================

-- 1. View all books with availability
SELECT BookId, Title, Author, Category, Quantity, AvailableCopies 
FROM Books
ORDER BY Category, Title;

-- 2. View all categories
SELECT CategoryId, Name 
FROM Categories
ORDER BY Name;

-- 3. View all users with their roles
SELECT u.Email, r.Name as Role
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id
ORDER BY r.Name, u.Email;

-- 4. View all issued books
SELECT 
    ib.IssueId,
    b.Title as BookTitle,
    ib.UserName,
    ib.IssueDate,
    ib.DueDate,
    ib.ReturnDate,
    ib.Fine,
    ib.Status
FROM IssuedBooks ib
JOIN Books b ON ib.BookId = b.BookId
ORDER BY ib.IssueDate DESC;

-- 5. View currently issued books (not returned)
SELECT 
    b.Title,
    ib.UserName,
    ib.IssueDate,
    ib.DueDate,
    DATEDIFF(day, GETDATE(), ib.DueDate) as DaysRemaining
FROM IssuedBooks ib
JOIN Books b ON ib.BookId = b.BookId
WHERE ib.Status = 'Issued'
ORDER BY ib.DueDate;

-- 6. View overdue books
SELECT 
    b.Title,
    ib.UserName,
    ib.IssueDate,
    ib.DueDate,
    DATEDIFF(day, ib.DueDate, GETDATE()) as DaysOverdue,
    DATEDIFF(day, ib.DueDate, GETDATE()) * 10 as EstimatedFine
FROM IssuedBooks ib
JOIN Books b ON ib.BookId = b.BookId
WHERE ib.Status = 'Issued' AND ib.DueDate < GETDATE()
ORDER BY DaysOverdue DESC;

-- 7. Books with low availability
SELECT Title, Author, Category, Quantity, AvailableCopies
FROM Books
WHERE AvailableCopies < 2
ORDER BY AvailableCopies;

-- 8. Most issued books
SELECT 
    b.Title,
    b.Author,
    COUNT(ib.IssueId) as TimesIssued
FROM Books b
LEFT JOIN IssuedBooks ib ON b.BookId = ib.BookId
GROUP BY b.Title, b.Author
ORDER BY TimesIssued DESC;

-- 9. Total fines collected
SELECT 
    SUM(Fine) as TotalFines,
    COUNT(*) as TotalReturnsWithFine,
    AVG(Fine) as AverageFine
FROM IssuedBooks
WHERE Fine > 0;

-- 10. User borrowing history
-- SELECT 
--     u.Email,
--     COUNT(ib.IssueId) as TotalBooksIssued,
--     SUM(CASE WHEN ib.Status = 'Issued' THEN 1 ELSE 0 END) as CurrentlyIssued,
--     SUM(ib.Fine) as TotalFines
-- FROM AspNetUsers u
-- LEFT JOIN IssuedBooks ib ON u.Id = ib.UserId
-- GROUP BY u.Email
-- ORDER BY TotalBooksIssued DESC;

-- =============================================
-- Cleanup Queries (Use with caution!)
-- =============================================

-- Delete all issued books
-- DELETE FROM IssuedBooks;

-- Delete all books
-- DELETE FROM Books;

-- Delete all categories
-- DELETE FROM Categories;

-- Reset identity seeds (after deleting data)
-- DBCC CHECKIDENT ('Books', RESEED, 0);
-- DBCC CHECKIDENT ('Categories', RESEED, 0);
-- DBCC CHECKIDENT ('IssuedBooks', RESEED, 0);
