-- LibraryMngt Database Creation Script
-- This script creates the complete database schema for the Library Management System


-- ===================================
-- Create Tables
-- ===================================

-- 1. Vai Trò Table
CREATE TABLE [Vai Trò] (
    [Vai Trò ID] INT PRIMARY KEY IDENTITY(1,1),
    [Tên vai trò] NVARCHAR(50) NOT NULL UNIQUE,
    [Mô tả] NVARCHAR(500) NULL
)
GO

-- 2. Tài khoản Table (Thông tin đăng nhập)
CREATE TABLE [Tài khoản] (
    [Tài khoản ID] INT PRIMARY KEY IDENTITY(1,1),
    [Tên đăng nhập] NVARCHAR(100) NOT NULL UNIQUE,
    [Mật khẩu băm] NVARCHAR(MAX) NOT NULL,
    [Vai trò ID] INT NOT NULL,
    [Trạng thái] NVARCHAR(20) NOT NULL DEFAULT N'Hoạt động',
    [Ngày tạo] DATETIME NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY ([Vai trò ID]) REFERENCES [Vai Trò]([Vai Trò ID])
)
GO

-- 3. Người dùng Table (Thông tin hồ sơ)
CREATE TABLE [Người dùng] (
    [Người dùng ID] INT PRIMARY KEY IDENTITY(1,1),
    [Tên đăng nhập] NVARCHAR(100) NOT NULL UNIQUE,
    [Họ tên] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(100) NULL,
    [SĐT] NVARCHAR(20) NULL,
    [Loại người dùng] NVARCHAR(20) NULL,
    [Ngày tạo] DATETIME NOT NULL DEFAULT GETUTCDATE()
)
GO

-- Thêm khóa ngoại từ Người dùng.Tên đăng nhập đến Tài khoản.Tên đăng nhập
ALTER TABLE [Người dùng]
    ADD CONSTRAINT FK_Người_dùng_Tài_khoản_Tên_đăng_nhập FOREIGN KEY ([Tên đăng nhập]) REFERENCES [Tài khoản]([Tên đăng nhập]);
GO

-- 4. Sách Table
CREATE TABLE [Sách] (
    [Sách ID] INT PRIMARY KEY IDENTITY(1,1),
    [Tiêu đề] NVARCHAR(300) NOT NULL,
    [Tác giả] NVARCHAR(200) NOT NULL,
    [Thể loại] NVARCHAR(100) NULL,
    [Số lượng tổng] INT NOT NULL DEFAULT 0,
    [Số lượng còn] INT NOT NULL DEFAULT 0,
    [Ngày tạo] DATETIME NOT NULL DEFAULT GETUTCDATE()
)
GO

-- 5. Yêu cầu Table
CREATE TABLE [Yêu cầu] (
    [Yêu cầu ID] INT PRIMARY KEY IDENTITY(1,1),
    [Người gửi ID] INT NOT NULL,
    [Sách ID] INT NULL,
    [Loại yêu cầu] NVARCHAR(50) NOT NULL, -- 'Mượn', 'Sách mới', 'Gia hạn'
    [Mô tả] NVARCHAR(MAX) NULL,
    [Tiêu đề yêu cầu] NVARCHAR(300) NULL,
    [Tác giả yêu cầu] NVARCHAR(200) NULL,
    [Thể loại yêu cầu] NVARCHAR(100) NULL,
    [Số lượng yêu cầu] INT NULL,
    [Ngày yêu cầu] DATETIME NOT NULL DEFAULT GETUTCDATE(),
    [Trạng thái] INT NOT NULL DEFAULT 0, -- 0=Chờ duyệt, 1=Đã duyệt, 2=Đã từ chối, 3=Hoàn thành
    [Người duyệt ID] INT NULL,
    [Ngày duyệt] DATETIME NULL,
    [Hạn trả] DATETIME NULL,
    [Ngày trả] DATETIME NULL,
    FOREIGN KEY ([Người gửi ID]) REFERENCES [Người dùng]([Người dùng ID]),
    FOREIGN KEY ([Sách ID]) REFERENCES [Sách]([Sách ID]),
    FOREIGN KEY ([Người duyệt ID]) REFERENCES [Người dùng]([Người dùng ID])
)
GO

-- ===================================
-- Create Indexes for Performance
-- ===================================

CREATE INDEX [IX_Tài_khoản_Vai_trò_ID] ON [Tài khoản]([Vai trò ID])
GO

CREATE INDEX [IX_Yêu_cầu_Người_gửi_ID] ON [Yêu cầu]([Người gửi ID])
GO

CREATE INDEX [IX_Yêu_cầu_Sách_ID] ON [Yêu cầu]([Sách ID])
GO

CREATE INDEX [IX_Yêu_cầu_Người_duyệt_ID] ON [Yêu cầu]([Người duyệt ID])
GO

CREATE INDEX [IX_Yêu_cầu_Trạng_thái] ON [Yêu cầu]([Trạng thái])
GO

CREATE INDEX [IX_Yêu_cầu_Ngày_yêu_cầu] ON [Yêu cầu]([Ngày yêu cầu])
GO

-- ===================================
-- Insert Default Roles
-- ===================================

INSERT INTO [Vai Trò] ([Tên vai trò], [Mô tả]) VALUES
('Student', 'Student role - can borrow books and request new books'),
('Lecturer', 'Lecturer role - can borrow books with extended due dates'),
('Librarian', 'Librarian role - can manage books and approve/reject requests'),
('Admin', 'Administrator role - full system access')
GO

-- ===================================
-- Insert Sample Books
-- ===================================

INSERT INTO [Sách] ([Tiêu đề], [Tác giả], [Thể loại], [Số lượng tổng], [Số lượng còn]) VALUES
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
        a.[Tài khoản ID],
        a.[Tên đăng nhập],
        a.[Mật khẩu băm],
        a.[Vai trò ID],
        r.[Tên vai trò],
        u.[Người dùng ID],
        u.[Họ tên],
        u.[Email],
        u.[SĐT],
        u.[Loại người dùng]
    FROM dbo.[Tài khoản] a
    INNER JOIN dbo.[Vai Trò] r ON a.[Vai trò ID] = r.[Vai Trò ID]
    LEFT JOIN dbo.[Người dùng] u ON a.[Tên đăng nhập] = u.[Tên đăng nhập]
    WHERE a.[Tên đăng nhập] = @Username;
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
        IF EXISTS (SELECT 1 FROM [Tài khoản] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('Username already exists', 16, 1);
            RETURN;
        END

        -- Get Vai trò ID
        DECLARE @RoleID INT;
        SELECT @RoleID = [Vai Trò ID] FROM [Vai Trò] WHERE [Tên vai trò] = @RoleName;

        IF @RoleID IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            RAISERROR('Role does not exist', 16, 1);
            RETURN;
        END

        -- Insert into Tài khoản first to satisfy FK if present
        INSERT INTO [Tài khoản] ([Tên đăng nhập], [Mật khẩu băm], [Vai trò ID], [Trạng thái])
        VALUES (@Username, @PasswordHash, @RoleID, N'Hoạt động');

        -- Insert into Người dùng (Email/Phone/UserType may be NULL)
        INSERT INTO [Người dùng] ([Tên đăng nhập], [Họ tên], [Email], [SĐT], [Loại người dùng])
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
        [Sách ID],
        [Tiêu đề],
        [Tác giả],
        [Thể loại],
        [Số lượng tổng],
        [Số lượng còn],
        [Ngày tạo]
    FROM [Sách]
    WHERE (@OnlyAvailable = 0) OR ([Số lượng còn] > 0)
    ORDER BY [Tiêu đề] ASC
END
GO

-- 4. Books - Get Book by ID
CREATE PROCEDURE sp_GetBookById
    @BookID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        [Sách ID],
        [Tiêu đề],
        [Tác giả],
        [Thể loại],
        [Số lượng tổng],
        [Số lượng còn],
        [Ngày tạo]
    FROM [Sách]
    WHERE [Sách ID] = @BookID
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
    
    INSERT INTO [Sách] ([Tiêu đề], [Tác giả], [Thể loại], [Số lượng tổng], [Số lượng còn])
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
    
    UPDATE [Sách]
    SET [Số lượng còn] = [Số lượng còn] + @QuantityChange,
        [Số lượng tổng] = [Số lượng tổng] + @QuantityChange
    WHERE [Sách ID] = @BookID
    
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
        IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Book not found', 16, 1)
            RETURN
        END

        -- If updating total quantity, validate against borrowed items
        IF @TotalQuantity IS NOT NULL
        BEGIN
            DECLARE @CurrentTotal INT, @AvailableQty INT, @BorrowedQty INT
            SELECT @CurrentTotal = [Số lượng tổng], @AvailableQty = [Số lượng còn] FROM [Sách] WHERE [Sách ID] = @BookID
            SET @BorrowedQty = @CurrentTotal - @AvailableQty
            
            IF @TotalQuantity < @BorrowedQty
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Cannot set total quantity lower than borrowed items', 16, 1)
                RETURN
            END
            
            -- Update available quantity accordingly
            UPDATE [Sách]
            SET 
                [Tiêu đề] = COALESCE(@Title, [Tiêu đề]),
                [Tác giả] = COALESCE(@Author, [Tác giả]),
                [Thể loại] = COALESCE(@Category, [Thể loại]),
                [Số lượng tổng] = @TotalQuantity,
                [Số lượng còn] = @TotalQuantity - @BorrowedQty
            WHERE [Sách ID] = @BookID
        END
        ELSE
        BEGIN
            -- Update without changing quantities
            UPDATE [Sách]
            SET 
                [Tiêu đề] = COALESCE(@Title, [Tiêu đề]),
                [Tác giả] = COALESCE(@Author, [Tác giả]),
                [Thể loại] = COALESCE(@Category, [Thể loại])
            WHERE [Sách ID] = @BookID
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
        IF NOT EXISTS (SELECT 1 FROM [Người dùng] WHERE [Người dùng ID] = @SenderID)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END
        
        -- Check if book exists (if BookID provided)
        IF @BookID IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not found', 16, 1)
                RETURN
            END
            
            -- Check if user already has active borrow for this book
            IF EXISTS (SELECT 1 FROM [Yêu cầu] 
                       WHERE [Người gửi ID] = @SenderID 
                       AND [Sách ID] = @BookID 
                       AND [Trạng thái] IN (0, 1)
                       AND [Ngày trả] IS NULL)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('User already has an active borrow for this book', 16, 1)
                RETURN
            END
        END
        
        -- Insert request
        INSERT INTO [Yêu cầu] (
            [Người gửi ID], [Sách ID], [Loại yêu cầu], [Mô tả],
            [Tiêu đề yêu cầu], [Tác giả yêu cầu], [Thể loại yêu cầu], [Số lượng yêu cầu],
            [Trạng thái]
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
        r.[Yêu cầu ID],
        r.[Người gửi ID],
        r.[Sách ID],
        r.[Loại yêu cầu],
        r.[Mô tả],
        r.[Trạng thái],
        r.[Ngày yêu cầu],
        r.[Ngày duyệt],
        r.[Hạn trả],
        r.[Ngày trả],
        b.[Tiêu đề] AS BookTitle,
        b.[Tác giả] AS BookAuthor
    FROM [Yêu cầu] r
    LEFT JOIN [Sách] b ON r.[Sách ID] = b.[Sách ID]
    WHERE r.[Người gửi ID] = @UserID
    AND (@StatusFilter IS NULL OR r.[Trạng thái] = @StatusFilter)
    ORDER BY r.[Ngày yêu cầu] DESC
END
GO

-- 9. Requests - Get Pending Requests (for Librarians/Admins)
CREATE PROCEDURE sp_GetPendingRequests
    @RequestTypeFilter NVARCHAR(50) NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.[Yêu cầu ID],
        r.[Người gửi ID],
        r.[Sách ID],
        r.[Loại yêu cầu],
        r.[Mô tả],
        r.[Trạng thái],
        r.[Ngày yêu cầu],
        r.[Hạn trả],
        u.[Họ tên] AS SenderName,
        u.[Loại người dùng],
        b.[Tiêu đề] AS BookTitle,
        b.[Tác giả] AS BookAuthor,
        b.[Số lượng còn]
    FROM [Yêu cầu] r
    INNER JOIN [Người dùng] u ON r.[Người gửi ID] = u.[Người dùng ID]
    LEFT JOIN [Sách] b ON r.[Sách ID] = b.[Sách ID]
    WHERE r.[Trạng thái] = 0 -- Pending only
    AND (@RequestTypeFilter IS NULL OR r.[Loại yêu cầu] = @RequestTypeFilter)
    ORDER BY r.[Ngày yêu cầu] ASC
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
        SELECT @BookID = [Sách ID], @RequestType = [Loại yêu cầu] FROM [Yêu cầu]
        WHERE [Yêu cầu ID] = @RequestID
        
        IF @BookID IS NOT NULL AND @RequestType = 'Mượn'
        BEGIN
            -- Check if book is available
            IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID AND [Số lượng còn] > 0)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not available', 16, 1)
                RETURN
            END
            
            -- Update book stock
            UPDATE [Sách]
            SET [Số lượng còn] = [Số lượng còn] - 1
            WHERE [Sách ID] = @BookID
        END
        
        -- Update request status
        UPDATE [Yêu cầu]
        SET [Trạng thái] = 1, -- Approved
            [Người duyệt ID] = @ApproverID,
            [Ngày duyệt] = GETUTCDATE(),
            [Hạn trả] = @DueDate
        WHERE [Yêu cầu ID] = @RequestID
        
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
    
    UPDATE [Yêu cầu]
    SET [Trạng thái] = 2, -- Rejected
        [Người duyệt ID] = @ApproverID,
        [Ngày duyệt] = GETUTCDATE()
    WHERE [Yêu cầu ID] = @RequestID
    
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
        SELECT @BookID = [Sách ID] FROM [Yêu cầu]
        WHERE [Yêu cầu ID] = @RequestID
        
        -- Update book stock
        IF @BookID IS NOT NULL
        BEGIN
            UPDATE [Sách]
            SET [Số lượng còn] = [Số lượng còn] + 1
            WHERE [Sách ID] = @BookID
        END
        
        -- Update request
        UPDATE [Yêu cầu]
        SET [Trạng thái] = 3, -- Completed
            [Ngày trả] = GETUTCDATE()
        WHERE [Yêu cầu ID] = @RequestID
        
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
    
    SELECT [Người dùng ID]
    FROM [Người dùng]
    WHERE [Tên đăng nhập] = @Username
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
        IF NOT EXISTS (SELECT 1 FROM [Tài khoản] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Update password
        UPDATE [Tài khoản]
        SET [Mật khẩu băm] = @NewPassword
        WHERE [Tên đăng nhập] = @Username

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
        u.[Người dùng ID],
        a.[Tài khoản ID],
        u.[Tên đăng nhập],
        u.[Họ tên],
        u.[Email],
        u.[SĐT],
        u.[Loại người dùng],
        r.[Tên vai trò],
        a.[Trạng thái],
        u.[Ngày tạo]
    FROM [Người dùng] u
    INNER JOIN [Tài khoản] a ON u.[Tên đăng nhập] = a.[Tên đăng nhập]
    INNER JOIN [Vai Trò] r ON a.[Vai trò ID] = r.[Vai Trò ID]
    WHERE (@RoleFilter IS NULL OR r.[Tên vai trò] = @RoleFilter)
    AND (@StatusFilter IS NULL OR a.[Trạng thái] = @StatusFilter)
    ORDER BY u.[Họ tên] ASC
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
        IF EXISTS (SELECT 1 FROM [Tài khoản] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Username already exists', 16, 1)
            RETURN
        END

        -- Get Vai trò ID
        DECLARE @RoleID INT
        SELECT @RoleID = [Vai Trò ID] FROM [Vai Trò] WHERE [Tên vai trò] = @RoleName

        IF @RoleID IS NULL
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Role does not exist', 16, 1)
            RETURN
        END

        -- Insert into Tài khoản
        INSERT INTO [Tài khoản] ([Tên đăng nhập], [Mật khẩu băm], [Vai trò ID], [Trạng thái])
        VALUES (@Username, @PasswordHash, @RoleID, N'Hoạt động')

        -- Insert into Người dùng
        INSERT INTO [Người dùng] ([Tên đăng nhập], [Họ tên], [Email], [SĐT], [Loại người dùng])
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
        IF NOT EXISTS (SELECT 1 FROM [Người dùng] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Update user details (only provided parameters)
        UPDATE [Người dùng]
        SET 
            [Họ tên] = COALESCE(@FullName, [Họ tên]),
            [Email] = COALESCE(@Email, [Email]),
            [SĐT] = COALESCE(@Phone, [SĐT]),
            [Loại người dùng] = COALESCE(@UserType, [Loại người dùng])
        WHERE [Tên đăng nhập] = @Username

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
        IF NOT EXISTS (SELECT 1 FROM [Tài khoản] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Soft delete - deactivate account
        UPDATE [Tài khoản]
        SET [Trạng thái] = N'Không hoạt động'
        WHERE [Tên đăng nhập] = @Username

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
        IF NOT EXISTS (SELECT 1 FROM [Tài khoản] WHERE [Tên đăng nhập] = @Username)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User not found', 16, 1)
            RETURN
        END

        -- Reset password
        UPDATE [Tài khoản]
        SET [Mật khẩu băm] = @NewPasswordHash
        WHERE [Tên đăng nhập] = @Username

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
        (SELECT COUNT(*) FROM [Sách]) AS TotalBooks,
        (SELECT COUNT(*) FROM [Người dùng]) AS TotalUsers,
        (SELECT COUNT(*) FROM [Yêu cầu] WHERE [Trạng thái] IN (0, 1) AND [Ngày trả] IS NULL) AS BorrowedBooks,
        (SELECT COUNT(*) FROM [Yêu cầu] WHERE [Trạng thái] = 0) AS PendingRequests
END
GO

-- 21. Librarian - View All Requests (filtered by type)
CREATE PROCEDURE sp_ViewAllRequests
    @RequestTypeFilter NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.[Yêu cầu ID],
        r.[Người gửi ID],
        r.[Sách ID],
        r.[Loại yêu cầu],
        r.[Mô tả],
        r.[Trạng thái],
        r.[Ngày yêu cầu],
        r.[Hạn trả],
        r.[Ngày trả],
        u.[Họ tên] AS SenderName,
        u.[Loại người dùng],
        b.[Tiêu đề] AS BookTitle,
        b.[Tác giả] AS BookAuthor
    FROM [Yêu cầu] r
    INNER JOIN [Người dùng] u ON r.[Người gửi ID] = u.[Người dùng ID]
    LEFT JOIN [Sách] b ON r.[Sách ID] = b.[Sách ID]
    WHERE (@RequestTypeFilter IS NULL OR r.[Loại yêu cầu] = @RequestTypeFilter)
    ORDER BY r.[Ngày yêu cầu] DESC
END
GO

-- 22. Librarian - Get All Books (with available quantity filter)
CREATE PROCEDURE sp_GetBooks
    @OnlyAvailable BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        [Sách ID],
        [Tiêu đề],
        [Tác giả],
        [Thể loại],
        [Số lượng tổng],
        [Số lượng còn],
        [Ngày tạo]
    FROM [Sách]
    WHERE (@OnlyAvailable = 0) OR ([Số lượng còn] > 0)
    ORDER BY [Tiêu đề] ASC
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
        SELECT @BookID = [Sách ID], @RequestType = [Loại yêu cầu] FROM [Yêu cầu]
        WHERE [Yêu cầu ID] = @RequestID
        
        -- If borrow request, decrement book stock
        IF @BookID IS NOT NULL AND @RequestType = 'Mượn'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID AND [Số lượng còn] > 0)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not available', 16, 1)
                RETURN
            END
            
            UPDATE [Sách]
            SET [Số lượng còn] = [Số lượng còn] - 1
            WHERE [Sách ID] = @BookID
        END
        
        -- Update request status to Approved
        UPDATE [Yêu cầu]
        SET [Trạng thái] = 1, -- 1 = Approved
            [Người duyệt ID] = @ApproverID,
            [Ngày duyệt] = GETUTCDATE(),
            [Hạn trả] = @DueDate
        WHERE [Yêu cầu ID] = @RequestID
        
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
        a.[Tài khoản ID],
        a.[Tên đăng nhập],
        u.[Họ tên],
        u.[Email],
        r.[Tên vai trò],
        u.[Loại người dùng]
    FROM [Tài khoản] a
    INNER JOIN [Người dùng] u ON a.[Tên đăng nhập] = u.[Tên đăng nhập]
    INNER JOIN [Vai Trò] r ON a.[Vai trò ID] = r.[Vai Trò ID]
    WHERE u.[Email] = @Email
    ORDER BY u.[Họ tên] ASC
END
GO
-- 25. Auto-approve 1-copy borrow request for Students/Lecturers
CREATE PROCEDURE sp_AutoApproveBorrowRequest
    @SenderID INT,
    @BookID INT,
    @LibrarianID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Check if book is available
        IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID AND [Số lượng còn] > 0)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('Book not available', 16, 1)
            RETURN
        END
        
        -- Check if user already has active borrow for this book
        IF EXISTS (SELECT 1 FROM [Yêu cầu] 
                   WHERE [Người gửi ID] = @SenderID 
                   AND [Sách ID] = @BookID 
                   AND [Trạng thái] IN (0, 1)
                   AND [Ngày trả] IS NULL)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR('User already has an active borrow for this book', 16, 1)
            RETURN
        END
        
        -- Insert and approve request
        DECLARE @RequestID INT
        INSERT INTO [Yêu cầu] (
            [Người gửi ID], [Sách ID], [Loại yêu cầu], [Trạng thái],
            [Người duyệt ID], [Ngày duyệt], [Hạn trả], [Số lượng yêu cầu]
        ) VALUES (
            @SenderID, @BookID, 'Mượn', 1,
            ISNULL(@LibrarianID, @SenderID), GETUTCDATE(), DATEADD(DAY, 30, GETUTCDATE()), 1
        )
        
        SET @RequestID = SCOPE_IDENTITY()
        
        -- Update book stock
        UPDATE [Sách]
        SET [Số lượng còn] = [Số lượng còn] - 1
        WHERE [Sách ID] = @BookID
        
        COMMIT TRANSACTION
        SELECT @RequestID AS RequestID, 'Borrow approved successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
END
GO

-- 26. Approve request with auto book add/reprint for Lecturer/Student requests
CREATE PROCEDURE sp_ApproveRequestWithAutoBookAdd
    @RequestID INT,
    @ApproverID INT,
    @DueDate DATETIME NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    
    BEGIN TRY
        -- Get request details
        DECLARE @BookID INT, @RequestType NVARCHAR(50), @RequestedTitle NVARCHAR(300)
        DECLARE @RequestedAuthor NVARCHAR(200), @RequestedCategory NVARCHAR(100), @RequestedQuantity INT
        
        SELECT 
            @BookID = [Sách ID], 
            @RequestType = [Loại yêu cầu],
            @RequestedTitle = [Tiêu đề yêu cầu],
            @RequestedAuthor = [Tác giả yêu cầu],
            @RequestedCategory = [Thể loại yêu cầu],
            @RequestedQuantity = ISNULL([Số lượng yêu cầu], 1)
        FROM [Yêu cầu]
        WHERE [Yêu cầu ID] = @RequestID
        
        -- Handle different request types
        IF @RequestType = 'Thêm sách mới'
        BEGIN
            -- Add new book to library
            IF @BookID IS NULL
            BEGIN
                INSERT INTO [Sách] ([Tiêu đề], [Tác giả], [Thể loại], [Số lượng tổng], [Số lượng còn])
                VALUES (@RequestedTitle, @RequestedAuthor, @RequestedCategory, @RequestedQuantity, @RequestedQuantity)
                SET @BookID = SCOPE_IDENTITY()
            END
            
            -- Update request with BookID
            UPDATE [Yêu cầu] 
            SET [Sách ID] = @BookID 
            WHERE [Yêu cầu ID] = @RequestID
        END
        ELSE IF @RequestType = 'Tái bản' AND @BookID IS NOT NULL
        BEGIN
            -- Increase quantity for reprint request
            UPDATE [Sách]
            SET [Số lượng tổng] = [Số lượng tổng] + @RequestedQuantity,
                [Số lượng còn] = [Số lượng còn] + @RequestedQuantity
            WHERE [Sách ID] = @BookID
        END
        ELSE IF @BookID IS NOT NULL AND @RequestType = 'Mượn'
        BEGIN
            -- Check if book is available for borrow
            IF NOT EXISTS (SELECT 1 FROM [Sách] WHERE [Sách ID] = @BookID AND [Số lượng còn] > 0)
            BEGIN
                ROLLBACK TRANSACTION
                RAISERROR('Book not available', 16, 1)
                RETURN
            END
            
            -- Update book stock for borrow request
            UPDATE [Sách]
            SET [Số lượng còn] = [Số lượng còn] - 1
            WHERE [Sách ID] = @BookID
        END
        
        -- Update request status to approved
        UPDATE [Yêu cầu]
        SET [Trạng thái] = 1,
            [Người duyệt ID] = @ApproverID,
            [Ngày duyệt] = GETUTCDATE(),
            [Hạn trả] = @DueDate
        WHERE [Yêu cầu ID] = @RequestID
        
        COMMIT TRANSACTION
        SELECT 'Request approved successfully' AS Message
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION
        THROW
    END CATCH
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
