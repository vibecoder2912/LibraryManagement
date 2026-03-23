-- LibraryMngt Database Creation Script
-- This script creates the complete database schema for the Library Management System

-- Drop database if exists (for rebuild)
IF EXISTS (SELECT * FROM sys.databases WHERE name = N'LibraryMngt')
BEGIN
    ALTER DATABASE [LibraryMngt] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [LibraryMngt];
END
GO

-- Create database
CREATE DATABASE [LibraryMngt]
GO

USE [LibraryMngt]
GO

-- ===================================
-- Create Tables
-- ===================================

-- 1. Roles Table
CREATE TABLE [Roles] (
    [RoleID] INT PRIMARY KEY IDENTITY(1,1),
    [RoleName] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(500) NULL
)
GO

-- 2. Accounts Table (Login credentials)
CREATE TABLE [Accounts] (
    [AccountID] INT PRIMARY KEY IDENTITY(1,1),
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [RoleID] INT NOT NULL,
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Active',
    [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([RoleID]) REFERENCES [Roles]([RoleID])
)
GO

-- 3. Users Table (User profile information)
CREATE TABLE [Users] (
    [UserID] INT PRIMARY KEY IDENTITY(1,1),
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [FullName] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(100) NULL,
    [Phone] NVARCHAR(20) NULL,
    [UserType] NVARCHAR(20) NULL,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE()
)
GO

-- Add foreign key from Users.Username to Accounts.Username to match EF Core one-to-one mapping
ALTER TABLE [Users]
    ADD CONSTRAINT FK_Users_Accounts_Username FOREIGN KEY ([Username]) REFERENCES [Accounts]([Username]);
GO

-- 4. Books Table
CREATE TABLE [Books] (
    [BookID] INT PRIMARY KEY IDENTITY(1,1),
    [Title] NVARCHAR(300) NOT NULL,
    [Author] NVARCHAR(200) NOT NULL,
    [Category] NVARCHAR(100) NULL,
    [TotalQuantity] INT NOT NULL DEFAULT 0,
    [AvailableQuantity] INT NOT NULL DEFAULT 0,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE()
)
GO

-- 5. Requests Table
CREATE TABLE [Requests] (
    [RequestID] INT PRIMARY KEY IDENTITY(1,1),
    [SenderID] INT NOT NULL,
    [BookID] INT NULL,
    [RequestType] NVARCHAR(50) NOT NULL, -- 'Muon'(Borrow), 'Sach moi'(New Book), 'Renewal'
    [Description] NVARCHAR(MAX) NULL,
    [RequestedTitle] NVARCHAR(300) NULL,
    [RequestedAuthor] NVARCHAR(200) NULL,
    [RequestedCategory] NVARCHAR(100) NULL,
    [RequestedQuantity] INT NULL,
    [RequestDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
    [Status] INT NOT NULL DEFAULT 0, -- 0=Pending, 1=Approved, 2=Rejected, 3=Completed
    [ApproverID] INT NULL,
    [ApprovalDate] DATETIME NULL,
    [DueDate] DATETIME NULL,
    [ReturnDate] DATETIME NULL,
    FOREIGN KEY ([SenderID]) REFERENCES [Users]([UserID]),
    FOREIGN KEY ([BookID]) REFERENCES [Books]([BookID]),
    FOREIGN KEY ([ApproverID]) REFERENCES [Users]([UserID])
)
GO

-- ===================================
-- Create Indexes for Performance
-- ===================================

CREATE INDEX [IX_Accounts_RoleID] ON [Accounts]([RoleID])
GO

CREATE INDEX [IX_Requests_SenderID] ON [Requests]([SenderID])
GO

CREATE INDEX [IX_Requests_BookID] ON [Requests]([BookID])
GO

CREATE INDEX [IX_Requests_ApproverID] ON [Requests]([ApproverID])
GO

CREATE INDEX [IX_Requests_Status] ON [Requests]([Status])
GO

CREATE INDEX [IX_Requests_RequestDate] ON [Requests]([RequestDate])
GO

-- ===================================
-- Insert Default Roles
-- ===================================

INSERT INTO [Roles] ([RoleName], [Description]) VALUES
('Student', 'Student role - can borrow books and request new books'),
('Lecturer', 'Lecturer role - can borrow books with extended due dates'),
('Librarian', 'Librarian role - can manage books and approve/reject requests'),
('Admin', 'Administrator role - full system access')
GO

-- ===================================
-- Insert Sample Books
-- ===================================

INSERT INTO [Books] ([Title], [Author], [Category], [TotalQuantity], [AvailableQuantity]) VALUES
('Introduction to Algorithms', 'Thomas H. Cormen', 'Computer Science', 5, 3),
('Clean Code', 'Robert C. Martin', 'Programming', 4, 2),
('The Pragmatic Programmer', 'Andrew Hunt', 'Programming', 3, 3),
('Database Design Manual', 'Claudia Imhoff', 'Database', 2, 1),
('Web Development Best Practices', 'Steve Krug', 'Web Development', 6, 4),
('Data Science Handbook', 'Jake VanderPlas', 'Data Science', 3, 2),
('Microservices Patterns', 'Chris Richardson', 'Architecture', 2, 2),
('Kubernetes in Action', 'Marko Luksa', 'DevOps', 4, 3),
('JavaScript: The Good Parts', 'Douglas Crockford', 'JavaScript', 5, 1),
('Python Crash Course', 'Eric Matthes', 'Python', 4, 2)
GO

-- ===================================
-- Create Stored Procedures
-- ===================================

-- 1. Authentication - Get account (returns password hash for app-side verification)
CREATE PROCEDURE sp_LoginUser
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Return account information including stored PasswordHash. The application
    -- is responsible for verifying the incoming password using BCrypt.
    SELECT 
        a.AccountID,
        a.Username,
        a.PasswordHash,
        a.RoleID,
        r.RoleName,
        u.UserID,
        u.FullName,
        u.Email,
        u.Phone,
        u.UserType
    FROM dbo.Accounts a
    INNER JOIN dbo.Roles r ON a.RoleID = r.RoleID
    LEFT JOIN dbo.Users u ON a.Username = u.Username
    WHERE a.Username = @Username;
END
GO

-- 2. Authentication - Register User
CREATE PROCEDURE sp_RegisterUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(MAX),
    @FullName NVARCHAR(200),
    @Email NVARCHAR(100) = NULL,
    @Phone NVARCHAR(20) = NULL,
    @UserType NVARCHAR(20) = NULL,
    @RoleName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Validate inputs
        IF @Username IS NULL OR LTRIM(RTRIM(@Username)) = ''
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('Username is required', 16, 1);
            RETURN;
        END

        IF @PasswordHash IS NULL OR LTRIM(RTRIM(@PasswordHash)) = ''
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('PasswordHash is required', 16, 1);
            RETURN;
        END

        IF @FullName IS NULL OR LTRIM(RTRIM(@FullName)) = ''
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('FullName is required', 16, 1);
            RETURN;
        END

        -- Check if username exists
        IF EXISTS (SELECT 1 FROM [Accounts] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('Username already exists', 16, 1);
            RETURN;
        END

        -- Get RoleID
        DECLARE @RoleID INT;
        SELECT @RoleID = RoleID FROM [Roles] WHERE RoleName = @RoleName;

        IF @RoleID IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('Role does not exist', 16, 1);
            RETURN;
        END

        -- Insert into Accounts first to satisfy FK if present
        INSERT INTO [Accounts] (Username, PasswordHash, RoleID, Status)
        VALUES (@Username, @PasswordHash, @RoleID, 'Active');

        -- Insert into Users (Email/Phone/UserType may be NULL)
        INSERT INTO [Users] (Username, FullName, Email, Phone, UserType)
        VALUES (@Username, @FullName, @Email, @Phone, @UserType);

        COMMIT TRANSACTION;

        SELECT 'Registration successful' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- 3. Books - Get All Books
CREATE PROCEDURE sp_GetAllBooks
    @OnlyAvailable BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        BookID,
        Title,
        Author,
        Category,
        TotalQuantity,
        AvailableQuantity,
        CreatedDate
    FROM [Books]
    WHERE (@OnlyAvailable = 0) OR (AvailableQuantity > 0)
    ORDER BY Title ASC
END
GO

-- 4. Books - Get Book by ID
CREATE PROCEDURE sp_GetBookById
    @BookID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        BookID,
        Title,
        Author,
        Category,
        TotalQuantity,
        AvailableQuantity,
        CreatedDate
    FROM [Books]
    WHERE BookID = @BookID
END
GO

-- 5. Books - Add New Book
CREATE PROCEDURE sp_AddBook
    @Title NVARCHAR(300),
    @Author NVARCHAR(200),
    @Category NVARCHAR(100),
    @TotalQuantity INT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [Books] (Title, Author, Category, TotalQuantity, AvailableQuantity)
    VALUES (@Title, @Author, @Category, @TotalQuantity, @TotalQuantity)
    
    SELECT SCOPE_IDENTITY() AS BookID
END
GO

-- 6. Books - Update Stock
CREATE PROCEDURE sp_UpdateBookStock
    @BookID INT,
    @QuantityChange INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [Books]
    SET AvailableQuantity = AvailableQuantity + @QuantityChange,
        TotalQuantity = TotalQuantity + @QuantityChange
    WHERE BookID = @BookID
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Book not found', 16, 1)
    END
END
GO

-- 6a. Books - Update Book Details
CREATE PROCEDURE sp_UpdateBook
    @BookID INT,
    @Title NVARCHAR(300) = NULL,
    @Author NVARCHAR(200) = NULL,
    @Category NVARCHAR(100) = NULL,
    @TotalQuantity INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Check if book exists
        IF NOT EXISTS (SELECT 1 FROM [Books] WHERE BookID = @BookID)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Book not found', 16, 1)
            RETURN
        END

        -- If updating total quantity, validate against borrowed items
        IF @TotalQuantity IS NOT NULL
        BEGIN
            DECLARE @CurrentTotal INT, @AvailableQty INT, @BorrowedQty INT
            SELECT @CurrentTotal = TotalQuantity, @AvailableQty = AvailableQuantity FROM [Books] WHERE BookID = @BookID
            SET @BorrowedQty = @CurrentTotal - @AvailableQty
            
            IF @TotalQuantity < @BorrowedQty
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Cannot set total quantity lower than borrowed items', 16, 1)
                RETURN
            END
            
            -- Update available quantity accordingly
            UPDATE [Books]
            SET 
                Title = COALESCE(@Title, Title),
                Author = COALESCE(@Author, Author),
                Category = COALESCE(@Category, Category),
                TotalQuantity = @TotalQuantity,
                AvailableQuantity = @TotalQuantity - @BorrowedQty
            WHERE BookID = @BookID
        END
        ELSE
        BEGIN
            -- Update without changing quantities
            UPDATE [Books]
            SET 
                Title = COALESCE(@Title, Title),
                Author = COALESCE(@Author, Author),
                Category = COALESCE(@Category, Category)
            WHERE BookID = @BookID
        END

        COMMIT TRANSACTION
        SELECT 'Book updated successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 7. Requests - Submit Borrow/Request
CREATE PROCEDURE sp_SubmitRequest
    @SenderID INT,
    @BookID INT NULL,
    @RequestType NVARCHAR(50),
    @Description NVARCHAR(MAX) NULL,
    @RequestedTitle NVARCHAR(300) NULL,
    @RequestedAuthor NVARCHAR(200) NULL,
    @RequestedCategory NVARCHAR(100) NULL,
    @RequestedQuantity INT NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Check if user exists
        IF NOT EXISTS (SELECT 1 FROM [Users] WHERE UserID = @SenderID)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END
        
        -- Check if book exists (if BookID provided)
        IF @BookID IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [Books] WHERE BookID = @BookID)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not found', 16, 1)
                RETURN
            END
            
            -- Check if user already has active borrow for this book
            IF EXISTS (SELECT 1 FROM [Requests] 
                       WHERE SenderID = @SenderID 
                       AND BookID = @BookID 
                       AND [Status] IN (0, 1)
                       AND ReturnDate IS NULL)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('User already has an active borrow for this book', 16, 1)
                RETURN
            END
        END
        
        -- Insert request
        INSERT INTO [Requests] (
            SenderID, BookID, RequestType, Description,
            RequestedTitle, RequestedAuthor, RequestedCategory, RequestedQuantity,
            [Status]
        ) VALUES (
            @SenderID, @BookID, @RequestType, @Description,
            @RequestedTitle, @RequestedAuthor, @RequestedCategory, @RequestedQuantity,
            0 -- Pending status
        )
        
        COMMIT TRANSACTION
        SELECT SCOPE_IDENTITY() AS RequestID
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 8. Requests - Get User Requests
CREATE PROCEDURE sp_GetUserRequests
    @UserID INT,
    @StatusFilter INT NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        r.SenderID,
        r.BookID,
        r.RequestType,
        r.Description,
        r.[Status],
        r.RequestDate,
        r.ApprovalDate,
        r.DueDate,
        r.ReturnDate,
        b.Title AS BookTitle,
        b.Author AS BookAuthor
    FROM [Requests] r
    LEFT JOIN [Books] b ON r.BookID = b.BookID
    WHERE r.SenderID = @UserID
    AND (@StatusFilter IS NULL OR r.[Status] = @StatusFilter)
    ORDER BY r.RequestDate DESC
END
GO

-- 9. Requests - Get Pending Requests (for Librarians/Admins)
CREATE PROCEDURE sp_GetPendingRequests
    @RequestTypeFilter NVARCHAR(50) NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        r.SenderID,
        r.BookID,
        r.RequestType,
        r.Description,
        r.[Status],
        r.RequestDate,
        r.DueDate,
        u.FullName AS SenderName,
        u.UserType,
        b.Title AS BookTitle,
        b.Author AS BookAuthor,
        b.AvailableQuantity
    FROM [Requests] r
    INNER JOIN [Users] u ON r.SenderID = u.UserID
    LEFT JOIN [Books] b ON r.BookID = b.BookID
    WHERE r.[Status] = 0 -- Pending only
    AND (@RequestTypeFilter IS NULL OR r.RequestType = @RequestTypeFilter)
    ORDER BY r.RequestDate ASC
END
GO

-- 10. Requests - Approve Request
CREATE PROCEDURE sp_ApproveRequest
    @RequestID INT,
    @ApproverID INT,
    @DueDate DATETIME NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Get request details
        DECLARE @BookID INT, @RequestType NVARCHAR(50)
        SELECT @BookID = BookID, @RequestType = RequestType FROM [Requests]
        WHERE RequestID = @RequestID
        
        IF @BookID IS NOT NULL AND @RequestType = 'Muon'
        BEGIN
            -- Check if book is available
            IF NOT EXISTS (SELECT 1 FROM [Books] WHERE BookID = @BookID AND AvailableQuantity > 0)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not available', 16, 1)
                RETURN
            END
            
            -- Update book stock
            UPDATE [Books]
            SET AvailableQuantity = AvailableQuantity - 1
            WHERE BookID = @BookID
        END
        
        -- Update request status
        UPDATE [Requests]
        SET [Status] = 1, -- Approved
            ApproverID = @ApproverID,
            ApprovalDate = GETUTCDATE(),
            DueDate = @DueDate
        WHERE RequestID = @RequestID
        
        COMMIT TRANSACTION
        SELECT 'Request approved successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 11. Requests - Reject Request
CREATE PROCEDURE sp_RejectRequest
    @RequestID INT,
    @ApproverID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [Requests]
    SET [Status] = 2, -- Rejected
        ApproverID = @ApproverID,
        ApprovalDate = GETUTCDATE()
    WHERE RequestID = @RequestID
    
    SELECT 'Request rejected' AS Message
END
GO

-- 12. Requests - Return Book
CREATE PROCEDURE sp_ReturnBook
    @RequestID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Get book ID
        DECLARE @BookID INT
        SELECT @BookID = BookID FROM [Requests]
        WHERE RequestID = @RequestID
        
        -- Update book stock
        IF @BookID IS NOT NULL
        BEGIN
            UPDATE [Books]
            SET AvailableQuantity = AvailableQuantity + 1
            WHERE BookID = @BookID
        END
        
        -- Update request
        UPDATE [Requests]
        SET [Status] = 3, -- Completed
            ReturnDate = GETUTCDATE()
        WHERE RequestID = @RequestID
        
        COMMIT TRANSACTION
        SELECT 'Book returned successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 13. Users - Get User ID by Username
CREATE PROCEDURE sp_GetUserIdByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT UserID
    FROM [Users]
    WHERE Username = @Username
END
GO

-- 14. Account Management - Change Password
CREATE PROCEDURE sp_ChangePassword
    @Username NVARCHAR(100),
    @NewPassword NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Validate inputs
        IF @Username IS NULL OR LTRIM(RTRIM(@Username)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Username is required', 16, 1)
            RETURN
        END

        IF @NewPassword IS NULL OR LTRIM(RTRIM(@NewPassword)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('New password is required', 16, 1)
            RETURN
        END

        -- Check if user exists
        IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Update password
        UPDATE [Accounts]
        SET PasswordHash = @NewPassword
        WHERE Username = @Username

        COMMIT TRANSACTION
        SELECT @@ROWCOUNT AS RowsAffected
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 15. Admin - List All Users
CREATE PROCEDURE sp_ListAllUsers
    @RoleFilter NVARCHAR(50) = NULL,
    @StatusFilter NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        u.UserID,
        a.AccountID,
        u.Username,
        u.FullName,
        u.Email,
        u.Phone,
        u.UserType,
        r.RoleName,
        a.[Status],
        u.CreatedDate
    FROM [Users] u
    INNER JOIN [Accounts] a ON u.Username = a.Username
    INNER JOIN [Roles] r ON a.RoleID = r.RoleID
    WHERE (@RoleFilter IS NULL OR r.RoleName = @RoleFilter)
    AND (@StatusFilter IS NULL OR a.[Status] = @StatusFilter)
    ORDER BY u.FullName ASC
END
GO

-- 16. Admin - Add New User Account
CREATE PROCEDURE sp_AddUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(MAX),
    @FullName NVARCHAR(200),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(20) = NULL,
    @UserType NVARCHAR(20) = NULL,
    @RoleName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Validate inputs
        IF @Username IS NULL OR LTRIM(RTRIM(@Username)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Username is required', 16, 1)
            RETURN
        END

        IF @FullName IS NULL OR LTRIM(RTRIM(@FullName)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Full name is required', 16, 1)
            RETURN
        END

        -- Check if username already exists
        IF EXISTS (SELECT 1 FROM [Accounts] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Username already exists', 16, 1)
            RETURN
        END

        -- Get RoleID
        DECLARE @RoleID INT
        SELECT @RoleID = RoleID FROM [Roles] WHERE RoleName = @RoleName

        IF @RoleID IS NULL
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Role does not exist', 16, 1)
            RETURN
        END

        -- Insert into Accounts
        INSERT INTO [Accounts] (Username, PasswordHash, RoleID, Status)
        VALUES (@Username, @PasswordHash, @RoleID, 'Active')

        -- Insert into Users
        INSERT INTO [Users] (Username, FullName, Email, Phone, UserType)
        VALUES (@Username, @FullName, @Email, @Phone, @UserType)

        COMMIT TRANSACTION
        SELECT 'User created successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 17. Admin - Update User Details
CREATE PROCEDURE sp_UpdateUser
    @Username NVARCHAR(100),
    @FullName NVARCHAR(200) = NULL,
    @Email NVARCHAR(100) = NULL,
    @Phone NVARCHAR(20) = NULL,
    @UserType NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Check if user exists
        IF NOT EXISTS (SELECT 1 FROM [Users] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Update user details (only provided parameters)
        UPDATE [Users]
        SET 
            FullName = COALESCE(@FullName, FullName),
            Email = COALESCE(@Email, Email),
            Phone = COALESCE(@Phone, Phone),
            UserType = COALESCE(@UserType, UserType)
        WHERE Username = @Username

        COMMIT TRANSACTION
        SELECT @@ROWCOUNT AS RowsAffected
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 18. Admin - Delete User (Soft Delete - Deactivate)
CREATE PROCEDURE sp_DeleteUser
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Check if user exists
        IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Soft delete - deactivate account
        UPDATE [Accounts]
        SET [Status] = 'Inactive'
        WHERE Username = @Username

        COMMIT TRANSACTION
        SELECT 'User deactivated successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 19. Admin - Reset User Password
CREATE PROCEDURE sp_ResetPassword
    @Username NVARCHAR(100),
    @NewPasswordHash NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Validate inputs
        IF @Username IS NULL OR LTRIM(RTRIM(@Username)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Username is required', 16, 1)
            RETURN
        END

        IF @NewPasswordHash IS NULL OR LTRIM(RTRIM(@NewPasswordHash)) = ''
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('New password hash is required', 16, 1)
            RETURN
        END

        -- Check if user exists
        IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE Username = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Reset password
        UPDATE [Accounts]
        SET PasswordHash = @NewPasswordHash
        WHERE Username = @Username

        COMMIT TRANSACTION
        SELECT 'Password reset successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 20. Dashboard - Get Dashboard Metrics
CREATE PROCEDURE sp_GetDashboardMetrics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        (SELECT COUNT(*) FROM [Books]) AS TotalBooks,
        (SELECT COUNT(*) FROM [Users]) AS TotalUsers,
        (SELECT COUNT(*) FROM [Requests] WHERE [Status] IN (0, 1) AND ReturnDate IS NULL) AS BorrowedBooks,
        (SELECT COUNT(*) FROM [Requests] WHERE [Status] = 0) AS PendingRequests
END
GO

-- 21. Librarian - View All Requests (filtered by type)
CREATE PROCEDURE sp_ViewAllRequests
    @RequestTypeFilter NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        r.SenderID,
        r.BookID,
        r.RequestType,
        r.Description,
        r.[Status],
        r.RequestDate,
        r.DueDate,
        r.ReturnDate,
        u.FullName AS SenderName,
        u.UserType,
        b.Title AS BookTitle,
        b.Author AS BookAuthor
    FROM [Requests] r
    INNER JOIN [Users] u ON r.SenderID = u.UserID
    LEFT JOIN [Books] b ON r.BookID = b.BookID
    WHERE (@RequestTypeFilter IS NULL OR r.RequestType = @RequestTypeFilter)
    ORDER BY r.RequestDate DESC
END
GO

-- 22. Librarian - Get All Books (with available quantity filter)
CREATE PROCEDURE sp_GetBooks
    @OnlyAvailable BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        BookID,
        Title,
        Author,
        Category,
        TotalQuantity,
        AvailableQuantity,
        CreatedDate
    FROM [Books]
    WHERE (@OnlyAvailable = 0) OR (AvailableQuantity > 0)
    ORDER BY Title ASC
END
GO

-- 23. Librarian - Approve Generic Request (covers all request types)
CREATE PROCEDURE sp_ApproveGenericRequest
    @RequestID INT,
    @ApproverID INT,
    @DueDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Get request details
        DECLARE @BookID INT, @RequestType NVARCHAR(50)
        SELECT @BookID = BookID, @RequestType = RequestType FROM [Requests]
        WHERE RequestID = @RequestID
        
        -- If borrow request, decrement book stock
        IF @BookID IS NOT NULL AND @RequestType = 'Muon'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [Books] WHERE BookID = @BookID AND AvailableQuantity > 0)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not available', 16, 1)
                RETURN
            END
            
            UPDATE [Books]
            SET AvailableQuantity = AvailableQuantity - 1
            WHERE BookID = @BookID
        END
        
        -- Update request status to Approved
        UPDATE [Requests]
        SET [Status] = 1, -- 1 = Approved
            ApproverID = @ApproverID,
            ApprovalDate = GETUTCDATE(),
            DueDate = @DueDate
        WHERE RequestID = @RequestID
        
        COMMIT TRANSACTION
        SELECT 'Request approved successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 24. Authentication - Get Accounts by Email (for password recovery)
CREATE PROCEDURE sp_GetAccountsByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.AccountID,
        a.Username,
        u.FullName,
        u.Email,
        r.RoleName,
        u.UserType
    FROM [Accounts] a
    INNER JOIN [Users] u ON a.Username = u.Username
    INNER JOIN [Roles] r ON a.RoleID = r.RoleID
    WHERE u.Email = @Email
    ORDER BY u.FullName ASC
END
GO

-- ===================================
-- Grant Permissions (Optional)
-- ===================================

-- For application account (if needed)
-- CREATE USER [Library_App_Users] FOR LOGIN [Library_App_Users]
-- GRANT SELECT, INSERT, UPDATE, DELETE ON Accounts TO [Library_App_Users]
-- GRANT SELECT, INSERT, UPDATE, DELETE ON Users TO [Library_App_Users]
-- GRANT SELECT, INSERT, UPDATE, DELETE ON Books TO [Library_App_Users]
-- GRANT SELECT, INSERT, UPDATE, DELETE ON Requests TO [Library_App_Users]
-- GRANT EXECUTE TO [Library_App_Users]

PRINT 'Database creation and setup completed successfully!'
