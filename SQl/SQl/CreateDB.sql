-- Tạo Database mới
IF DB_ID('LibraryManagement') IS NOT NULL
    DROP DATABASE LibraryManagement;
GO

CREATE DATABASE LibraryManagement;
GO

USE LibraryManagement;
GO

-- =============================================
-- PHẦN 1: TẠO CẤU TRÚC BẢNG
-- =============================================

-- Bảng 1: Vai trò (Roles)
CREATE TABLE Roles (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- Bảng 2: Tài khoản (Accounts)
CREATE TABLE Accounts (
    Username NVARCHAR(50) PRIMARY KEY,
    Password NVARCHAR(255) NOT NULL, -- Trong thực tế nên mã hóa
    RoleID INT NOT NULL,
    Status NVARCHAR(20) DEFAULT N'Active' CHECK (Status IN (N'Active', N'Locked')),
    CONSTRAINT FK_Accounts_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
GO

-- Bảng 3: Người dùng (Users)
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    UserType NVARCHAR(20) CHECK (UserType IN (N'Student', N'Lecturer', N'Librarian', N'Admin')),
    Username NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Users_Accounts FOREIGN KEY (Username) REFERENCES Accounts(Username)
);
GO

-- Bảng 4: Sách (Books)
CREATE TABLE Books (
    BookID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50),
    TotalQuantity INT DEFAULT 0 CHECK (TotalQuantity >= 0),
    AvailableQuantity INT DEFAULT 0 CHECK (AvailableQuantity >= 0),
    CONSTRAINT CHK_Books_Quantity CHECK (AvailableQuantity <= TotalQuantity)
);
GO

-- Bảng 5: Yêu cầu (Requests) - Bảng trung tâm
CREATE TABLE Requests (
    RequestID INT PRIMARY KEY IDENTITY(1,1),
    SenderID INT NOT NULL, -- Người gửi yêu cầu
    BookID INT NULL, -- NULL nếu là yêu cầu thêm sách mới
    RequestType NVARCHAR(20) NOT NULL CHECK (RequestType IN (N'Muon', N'Tra', N'ThemSachMoi', N'TaiBan')),
    Description NVARCHAR(500), -- Mô tả chi tiết từ Giảng viên
    RequestedTitle NVARCHAR(200) NULL, -- Tên sách yêu cầu (ThemSachMoi/TaiBan)
    RequestedAuthor NVARCHAR(100) NULL, -- Tác giả yêu cầu
    RequestedCategory NVARCHAR(50) NULL, -- Thể loại yêu cầu
    RequestedQuantity INT NULL, -- Số lượng yêu cầu
    RequestDate DATETIME DEFAULT GETDATE(),
    Status INT DEFAULT 0 CHECK (Status IN (0, 1, 2)), -- 0: Chờ, 1: Duyệt, 2: Từ chối
    ApproverID INT NULL, -- Thủ thư duyệt
    ApprovalDate DATETIME NULL,
    CONSTRAINT FK_Requests_Sender FOREIGN KEY (SenderID) REFERENCES Users(UserID),
    CONSTRAINT FK_Requests_Book FOREIGN KEY (BookID) REFERENCES Books(BookID),
    CONSTRAINT FK_Requests_Approver FOREIGN KEY (ApproverID) REFERENCES Users(UserID)
);
GO

-- =============================================
-- PHẦN 2: DỮ LIỆU MẪU
-- =============================================

-- Thêm vai trò
INSERT INTO Roles (RoleName) VALUES (N'Student'), (N'Lecturer'), (N'Librarian'), (N'Admin');
GO

-- Thêm sách mẫu
INSERT INTO Books (Title, Author, Category, TotalQuantity, AvailableQuantity) VALUES
(N'Lập trình C#', N'Nguyễn Văn A', N'Công nghệ', 5, 5),
(N'Cơ sở dữ liệu', N'Trần Thị B', N'Công nghệ', 3, 3),
(N'Giải tích 1', N'Lê Văn C', N'Toán học', 4, 4),
(N'Vật lý đại cương', N'Phạm Thị D', N'Vật lý', 2, 2),
(N'Triết học Mác-Lênin', N'Hoàng Văn E', N'Chính trị', 6, 6);
GO