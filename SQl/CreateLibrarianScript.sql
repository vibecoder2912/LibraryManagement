-- Get the RoleID for Librarian
DECLARE @LibrarianRoleID INT;
SELECT @LibrarianRoleID = RoleID FROM Roles WHERE RoleName = N'Librarian';

-- If not found, insert and get the new RoleID
IF @LibrarianRoleID IS NULL
BEGIN
    INSERT INTO Roles (RoleName) VALUES (N'Librarian');
    SELECT @LibrarianRoleID = SCOPE_IDENTITY();
END

-- Insert into Accounts
INSERT INTO Accounts (Username, Password, RoleID)
VALUES (N'Việt thủ thư', N'viet1229', @LibrarianRoleID);

-- Insert into Users (UserType is NULL for librarian)
INSERT INTO Users (FullName, Email, Phone, UserType, Username)
VALUES (N'Việt thủ thư', N'tahuuviet2006@gmail.com', N'0362821204', NULL, N'Việt thủ thư');