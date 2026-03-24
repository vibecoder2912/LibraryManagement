-- This script inserts an Admin user and (optionally) a Librarian user into the LibraryManagement database.
-- It assumes the database has already been initialized by CreateDB.sql and that roles are present.
-- Run this script as a user with INSERT privileges on [Tài khoản] and [Người dùng].

-- ---------------------------------------------------------------------------
-- Step 1: Verify roles exist
-- ---------------------------------------------------------------------------
SELECT [Vai trò ID], [Tên vai trò]
FROM [Vai Trò]
WHERE [Tên vai trò] IN (N'Admin', N'Librarian');

-- ---------------------------------------------------------------------------
-- Step 2: Generate password hashes (outside of SQL, do this in app code or console)
-- ---------------------------------------------------------------------------
-- You need Bcrypt password hashes for the passwords:
-- admin / REMOVED
-- thuthu / REMOVED
--
-- Example using C# and BCrypt.Net:
-- var hashAdmin = BCrypt.Net.BCrypt.HashPassword("REMOVED");
-- var hashLibrarian = BCrypt.Net.BCrypt.HashPassword("REMOVED");
--
-- Replace the placeholder values below with the real hash strings.

DECLARE @AdminHash NVARCHAR(MAX) = N'$2a$12$REPLACE_WITH_BCRYPT_HASH_FOR_REMOVED';
DECLARE @LibrarianHash NVARCHAR(MAX) = N'$2a$12$REPLACE_WITH_BCRYPT_HASH_FOR_REMOVED';

-- ---------------------------------------------------------------------------
-- Step 3: Find role IDs
-- ---------------------------------------------------------------------------
DECLARE @AdminRoleId INT = (SELECT [Vai trò ID] FROM [Vai Trò] WHERE [Tên vai trò] = N'Admin');
DECLARE @LibrarianRoleId INT = (SELECT [Vai trò ID] FROM [Vai Trò] WHERE [Tên vai trò] = N'Librarian');

IF @AdminRoleId IS NULL
BEGIN
    RAISERROR('Admin role not found. Please run CreateDB.sql first.', 16, 1);
    RETURN;
END

IF @LibrarianRoleId IS NULL
BEGIN
    RAISERROR('Librarian role not found. Please run CreateDB.sql first.', 16, 1);
    RETURN;
END

-- ---------------------------------------------------------------------------
-- Step 4: Insert Admin account
-- ---------------------------------------------------------------------------
INSERT INTO [Tài khoản] ([Tên đăng nhập], [Mật khẩu băm], [Vai trò ID], [Trạng thái])
VALUES (N'admin', @AdminHash, @AdminRoleId, N'Hoạt động');

INSERT INTO [Người dùng] ([Tên đăng nhập], [Họ tên], [Email], [SĐT], [Loại người dùng])
VALUES (N'admin', N'admin', N'admin@gmail.com', NULL, N'Admin');

-- ---------------------------------------------------------------------------
-- Step 5: Insert Librarian account (optional)
-- ---------------------------------------------------------------------------
INSERT INTO [Tài khoản] ([Tên đăng nhập], [Mật khẩu băm], [Vai trò ID], [Trạng thái])
VALUES (N'thuthu', @LibrarianHash, @LibrarianRoleId, N'Hoạt động');

INSERT INTO [Người dùng] ([Tên đăng nhập], [Họ tên], [Email], [SĐT], [Loại người dùng])
VALUES (N'thuthu', N'thủ thư', N'tahuuviet@gmail.com', NULL, N'Librarian');

-- ---------------------------------------------------------------------------
-- Step 6: Verify inserted rows
-- ---------------------------------------------------------------------------
SELECT * FROM [Tài khoản] WHERE [Tên đăng nhập] IN (N'admin', N'thuthu');
SELECT * FROM [Người dùng] WHERE [Tên đăng nhập] IN (N'admin', N'thuthu');
