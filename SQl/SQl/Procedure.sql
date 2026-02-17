-- STORED PROCEDURES - HỆ THỐNG QUẢN LÝ THƯ VIỆN
-- Database: LibraryManagement
-- =============================================

USE LibraryManagement;
GO

-- =============================================
-- SP1: GỬI YÊU CẦU (Sinh viên/Giảng viên)
-- =============================================
IF OBJECT_ID('sp_SubmitRequest', 'P') IS NOT NULL
    DROP PROCEDURE sp_SubmitRequest;
GO

CREATE PROCEDURE sp_SubmitRequest
    @SenderID INT,
    @BookID INT = NULL,
    @RequestType NVARCHAR(20),
    @Description NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra người dùng tồn tại
        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @SenderID)
        BEGIN
            RAISERROR(N'Người dùng không tồn tại', 16, 1);
            RETURN;
        END
        
        -- Xử lý theo loại yêu cầu
        IF @RequestType = N'Muon'
        BEGIN
            IF @BookID IS NULL
            BEGIN
                RAISERROR(N'Yêu cầu mượn sách phải chỉ định BookID', 16, 1);
                RETURN;
            END
            
            DECLARE @Available INT;
            SELECT @Available = AvailableQuantity 
            FROM Books 
            WHERE BookID = @BookID;
            
            IF @Available IS NULL
            BEGIN
                RAISERROR(N'Không tìm thấy sách với BookID này', 16, 1);
                RETURN;
            END
            
            IF @Available <= 0
            BEGIN
                RAISERROR(N'Sách đã hết. Không thể tạo yêu cầu mượn', 16, 1);
                RETURN;
            END
        END
        ELSE IF @RequestType = N'Tra'
        BEGIN
            IF @BookID IS NULL
            BEGIN
                RAISERROR(N'Yêu cầu trả sách phải chỉ định BookID', 16, 1);
                RETURN;
            END
        END
        ELSE IF @RequestType IN (N'ThemSachMoi', N'TaiBan')
        BEGIN
            IF @Description IS NULL OR LEN(@Description) < 10
            BEGIN
                RAISERROR(N'Yêu cầu thêm sách/tái bản phải có mô tả chi tiết (tối thiểu 10 ký tự)', 16, 1);
                RETURN;
            END
        END
        
        -- Thêm yêu cầu
        INSERT INTO Requests (SenderID, BookID, RequestType, Description, RequestDate, Status)
        VALUES (@SenderID, @BookID, @RequestType, @Description, GETDATE(), 0);
        
        DECLARE @NewRequestID INT = SCOPE_IDENTITY();
        
        COMMIT TRANSACTION;
        
        SELECT 
            @NewRequestID AS RequestID,
            N'Thành công' AS Status,
            N'Yêu cầu đã được gửi thành công!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP2: DUYỆT MƯỢN SÁCH (Thủ thư)
-- =============================================
IF OBJECT_ID('sp_ApproveBorrow', 'P') IS NOT NULL
    DROP PROCEDURE sp_ApproveBorrow;
GO

CREATE PROCEDURE sp_ApproveBorrow
    @RequestID INT,
    @ApproverID INT 
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @BookID INT, @CurrentStatus INT, @RequestType NVARCHAR(20), @SenderID INT;
        
        -- Lấy thông tin yêu cầu
        SELECT 
            @BookID = BookID, 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @SenderID = SenderID
        FROM Requests
        WHERE RequestID = @RequestID;
        
        -- Kiểm tra yêu cầu tồn tại
        IF @BookID IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra loại yêu cầu
        IF @RequestType != N'Muon'
        BEGIN
            RAISERROR(N'Yêu cầu này không phải là yêu cầu mượn sách', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra trạng thái
        IF @CurrentStatus != 0
        BEGIN
            DECLARE @StatusText NVARCHAR(50) = CASE @CurrentStatus 
                WHEN 1 THEN N'đã được duyệt' 
                WHEN 2 THEN N'đã bị từ chối' 
            END;
            RAISERROR(N'Yêu cầu này %s trước đó', 16, 1, @StatusText);
            RETURN;
        END
        
        -- Kiểm tra số lượng sách
        DECLARE @Available INT;
        SELECT @Available = AvailableQuantity FROM Books WHERE BookID = @BookID;
        
        IF @Available <= 0
        BEGIN
            RAISERROR(N'Sách đã hết. Không thể duyệt yêu cầu', 16, 1);
            RETURN;
        END
        
        -- Cập nhật yêu cầu
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        -- Giảm số lượng sách
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity - 1
        WHERE BookID = @BookID;
        
        COMMIT TRANSACTION;
        
        -- Trả kết quả
        SELECT 
            @RequestID AS RequestID,
            @SenderID AS SenderID,
            @BookID AS BookID,
            N'Thành công' AS Status,
            N'Yêu cầu mượn sách đã được duyệt!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP3: DUYỆT TRẢ SÁCH (Thủ thư)
-- =============================================
IF OBJECT_ID('sp_ApproveReturn', 'P') IS NOT NULL
    DROP PROCEDURE sp_ApproveReturn;
GO

CREATE PROCEDURE sp_ApproveReturn
    @RequestID INT,
    @ApproverID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @BookID INT, @CurrentStatus INT, @RequestType NVARCHAR(20), @SenderID INT;
        
        -- Lấy thông tin yêu cầu
        SELECT 
            @BookID = BookID, 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @SenderID = SenderID
        FROM Requests
        WHERE RequestID = @RequestID;
        
        -- Kiểm tra yêu cầu tồn tại
        IF @BookID IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra loại yêu cầu
        IF @RequestType != N'Tra'
        BEGIN
            RAISERROR(N'Yêu cầu này không phải là yêu cầu trả sách', 16, 1);
            RETURN;
        END
        
        -- Kiểm tra trạng thái
        IF @CurrentStatus != 0
        BEGIN
            DECLARE @StatusText NVARCHAR(50) = CASE @CurrentStatus 
                WHEN 1 THEN N'đã được duyệt' 
                WHEN 2 THEN N'đã bị từ chối' 
            END;
            RAISERROR(N'Yêu cầu này %s trước đó', 16, 1, @StatusText);
            RETURN;
        END
        
        -- Cập nhật yêu cầu
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        -- Tăng số lượng sách
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity + 1
        WHERE BookID = @BookID;
        
        COMMIT TRANSACTION;
        
        -- Trả kết quả
        SELECT 
            @RequestID AS RequestID,
            @SenderID AS SenderID,
            @BookID AS BookID,
            N'Thành công' AS Status,
            N'Yêu cầu trả sách đã được duyệt!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP4: QUẢN LÝ KHO SÁCH (Thủ thư)
-- =============================================
IF OBJECT_ID('sp_ManageStock', 'P') IS NOT NULL
    DROP PROCEDURE sp_ManageStock;
GO

CREATE PROCEDURE sp_ManageStock
    @BookID INT = NULL,
    @Title NVARCHAR(200) = NULL,
    @Author NVARCHAR(100) = NULL,
    @Category NVARCHAR(50) = NULL,
    @QuantityToAdd INT = 0,
    @OperationType NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF @OperationType = N'AddNew'
        BEGIN
            -- Kiểm tra thông tin bắt buộc
            IF @Title IS NULL OR @Author IS NULL
            BEGIN
                RAISERROR(N'Phải cung cấp Tên sách và Tác giả khi thêm sách mới', 16, 1);
                RETURN;
            END
            
            IF @QuantityToAdd <= 0
            BEGIN
                RAISERROR(N'Số lượng phải lớn hơn 0', 16, 1);
                RETURN;
            END
            
            -- Thêm sách mới
            INSERT INTO Books (Title, Author, Category, TotalQuantity, AvailableQuantity)
            VALUES (@Title, @Author, @Category, @QuantityToAdd, @QuantityToAdd);
            
            DECLARE @NewBookID INT = SCOPE_IDENTITY();
            
            COMMIT TRANSACTION;
            
            SELECT 
                @NewBookID AS BookID,
                @Title AS Title,
                @QuantityToAdd AS Quantity,
                N'Thành công' AS Status,
                N'Đã thêm sách mới vào hệ thống!' AS Message;
        END
        ELSE IF @OperationType = N'UpdateStock'
        BEGIN
            -- Kiểm tra BookID
            IF @BookID IS NULL
            BEGIN
                RAISERROR(N'Phải chỉ định BookID khi cập nhật kho', 16, 1);
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM Books WHERE BookID = @BookID)
            BEGIN
                RAISERROR(N'Không tìm thấy sách với BookID này', 16, 1);
                RETURN;
            END
            
            IF @QuantityToAdd = 0
            BEGIN
                RAISERROR(N'Số lượng cập nhật phải khác 0', 16, 1);
                RETURN;
            END
            
            -- Cập nhật số lượng
            UPDATE Books
            SET TotalQuantity = TotalQuantity + @QuantityToAdd,
                AvailableQuantity = AvailableQuantity + @QuantityToAdd
            WHERE BookID = @BookID;
            
            COMMIT TRANSACTION;
            
            SELECT 
                @BookID AS BookID,
                @QuantityToAdd AS QuantityChanged,
                N'Thành công' AS Status,
                N'Đã cập nhật số lượng sách trong kho!' AS Message;
        END
        ELSE
        BEGIN
            RAISERROR(N'OperationType không hợp lệ. Sử dụng "AddNew" hoặc "UpdateStock"', 16, 1);
            RETURN;
        END
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP5: TỪ CHỐI YÊU CẦU (Thủ thư)
-- =============================================
IF OBJECT_ID('sp_RejectRequest', 'P') IS NOT NULL
    DROP PROCEDURE sp_RejectRequest;
GO

CREATE PROCEDURE sp_RejectRequest
    @RequestID INT,
    @ApproverID INT,
    @RejectReason NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @CurrentStatus INT, @RequestType NVARCHAR(20);
        
        -- Kiểm tra yêu cầu
        SELECT @CurrentStatus = Status, @RequestType = RequestType
        FROM Requests
        WHERE RequestID = @RequestID;
        
        IF @CurrentStatus IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
            RETURN;
        END
        
        IF @CurrentStatus != 0
        BEGIN
            RAISERROR(N'Yêu cầu này đã được xử lý trước đó', 16, 1);
            RETURN;
        END
        
        -- Cập nhật trạng thái từ chối
        UPDATE Requests
        SET Status = 2,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE(),
            Description = ISNULL(Description + N' | Lý do từ chối: ', N'Lý do từ chối: ') + ISNULL(@RejectReason, N'Không phù hợp')
        WHERE RequestID = @RequestID;
        
        COMMIT TRANSACTION;
        
        SELECT 
            @RequestID AS RequestID,
            N'Thành công' AS Status,
            N'Yêu cầu đã bị từ chối!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP6: XEM YÊU CẦU CỦA TÔI (User)
-- =============================================
IF OBJECT_ID('sp_ViewMyRequests', 'P') IS NOT NULL
    DROP PROCEDURE sp_ViewMyRequests;
GO

CREATE PROCEDURE sp_ViewMyRequests
    @UserID INT,
    @Status INT = NULL -- NULL: tất cả, 0: Chờ, 1: Duyệt, 2: Từ chối
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        r.RequestType AS [Loại yêu cầu],
        b.Title AS [Tên sách],
        r.Description AS [Mô tả],
        r.RequestDate AS [Ngày gửi],
        CASE r.Status 
            WHEN 0 THEN N'Chờ duyệt'
            WHEN 1 THEN N'Đã duyệt'
            WHEN 2 THEN N'Từ chối'
        END AS [Trạng thái],
        u.FullName AS [Người duyệt],
        r.ApprovalDate AS [Ngày duyệt]
    FROM Requests r
    LEFT JOIN Books b ON r.BookID = b.BookID
    LEFT JOIN Users u ON r.ApproverID = u.UserID
    WHERE r.SenderID = @UserID
        AND (@Status IS NULL OR r.Status = @Status)
    ORDER BY r.RequestDate DESC;
END
GO

-- =============================================
-- SP7: XEM YÊU CẦU CHỜ DUYỆT (Admin)
-- =============================================
IF OBJECT_ID('sp_ViewPendingRequests', 'P') IS NOT NULL
    DROP PROCEDURE sp_ViewPendingRequests;
GO

CREATE PROCEDURE sp_ViewPendingRequests
    @RequestType NVARCHAR(20) = NULL -- NULL: tất cả loại
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        u.FullName AS [Người gửi],
        u.UserType AS [Loại user],
        r.RequestType AS [Loại yêu cầu],
        b.Title AS [Tên sách],
        b.AvailableQuantity AS [SL còn],
        r.Description AS [Mô tả],
        r.RequestDate AS [Ngày gửi],
        DATEDIFF(HOUR, r.RequestDate, GETDATE()) AS [Số giờ chờ]
    FROM Requests r
    INNER JOIN Users u ON r.SenderID = u.UserID
    LEFT JOIN Books b ON r.BookID = b.BookID
    WHERE r.Status = 0
        AND (@RequestType IS NULL OR r.RequestType = @RequestType)
    ORDER BY r.RequestDate ASC;
END
GO

-- =============================================
-- SP8: THỐNG KÊ SÁCH (Admin)
-- =============================================
IF OBJECT_ID('sp_BookStatistics', 'P') IS NOT NULL
    DROP PROCEDURE sp_BookStatistics;
GO

CREATE PROCEDURE sp_BookStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        b.BookID,
        b.Title AS [Tên sách],
        b.Author AS [Tác giả],
        b.Category AS [Thể loại],
        b.TotalQuantity AS [Tổng SL],
        b.AvailableQuantity AS [SL còn],
        b.TotalQuantity - b.AvailableQuantity AS [Đang mượn],
        COUNT(CASE WHEN r.RequestType = N'Muon' AND r.Status = 0 THEN 1 END) AS [Chờ mượn],
        CAST(ROUND(
            CASE 
                WHEN b.TotalQuantity > 0 
                THEN (b.TotalQuantity - b.AvailableQuantity) * 100.0 / b.TotalQuantity 
                ELSE 0 
            END, 2) AS DECIMAL(5,2)) AS [% Sử dụng]
    FROM Books b
    LEFT JOIN Requests r ON b.BookID = r.BookID
    GROUP BY 
        b.BookID, b.Title, b.Author, b.Category, 
        b.TotalQuantity, b.AvailableQuantity
    ORDER BY [% Sử dụng] DESC, b.Title;
END
GO

-- =============================================
-- SP9: LẤY UserID THEO Username
-- =============================================
IF OBJECT_ID('sp_GetUserIdByUsername', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetUserIdByUsername;
GO

CREATE PROCEDURE sp_GetUserIdByUsername
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT UserID
    FROM Users
    WHERE Username = @Username;
END
GO

-- =============================================
-- SP10: LẤY DANH SÁCH SÁCH (cho ComboBox)
-- =============================================
IF OBJECT_ID('sp_GetBooks', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetBooks;
GO

CREATE PROCEDURE sp_GetBooks
    @OnlyAvailable BIT = 0 -- 0: tất cả sách, 1: chỉ sách còn
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        BookID,
        Title + N' (' + Author + N') [Còn: ' + CAST(AvailableQuantity AS NVARCHAR) + N']' AS Display
    FROM Books
    WHERE (@OnlyAvailable = 0 OR AvailableQuantity > 0)
    ORDER BY Title;
END
GO

-- =============================================
-- SP11: DUYỆT YÊU CẦU CHUNG (ThemSachMoi / TaiBan)
-- =============================================
IF OBJECT_ID('sp_ApproveGenericRequest', 'P') IS NOT NULL
    DROP PROCEDURE sp_ApproveGenericRequest;
GO

CREATE PROCEDURE sp_ApproveGenericRequest
    @RequestID INT,
    @ApproverID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @CurrentStatus INT, @RequestType NVARCHAR(20);
        
        SELECT @CurrentStatus = Status, @RequestType = RequestType
        FROM Requests
        WHERE RequestID = @RequestID;
        
        IF @CurrentStatus IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
            RETURN;
        END
        
        IF @RequestType NOT IN (N'ThemSachMoi', N'TaiBan')
        BEGIN
            RAISERROR(N'Procedure này chỉ áp dụng cho yêu cầu ThemSachMoi hoặc TaiBan', 16, 1);
            RETURN;
        END
        
        IF @CurrentStatus != 0
        BEGIN
            RAISERROR(N'Yêu cầu này đã được xử lý trước đó', 16, 1);
            RETURN;
        END
        
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        COMMIT TRANSACTION;
        
        SELECT 
            @RequestID AS RequestID,
            N'Thành công' AS Status,
            N'Yêu cầu đã được duyệt!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP12: XEM TẤT CẢ YÊU CẦU (Thủ thư - mọi trạng thái)
-- =============================================
IF OBJECT_ID('sp_ViewAllRequests', 'P') IS NOT NULL
    DROP PROCEDURE sp_ViewAllRequests;
GO

CREATE PROCEDURE sp_ViewAllRequests
    @Status INT = NULL, -- NULL: tất cả, 0: Chờ, 1: Duyệt, 2: Từ chối
    @RequestType NVARCHAR(20) = NULL -- NULL: tất cả loại
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        u.FullName AS [Người gửi],
        u.UserType AS [Loại user],
        r.RequestType AS [Loại yêu cầu],
        b.Title AS [Tên sách],
        b.AvailableQuantity AS [SL còn],
        r.Description AS [Mô tả],
        r.RequestDate AS [Ngày gửi],
        CASE r.Status 
            WHEN 0 THEN N'Chờ duyệt'
            WHEN 1 THEN N'Đã duyệt'
            WHEN 2 THEN N'Từ chối'
        END AS [Trạng thái],
        approver.FullName AS [Người duyệt],
        r.ApprovalDate AS [Ngày duyệt]
    FROM Requests r
    INNER JOIN Users u ON r.SenderID = u.UserID
    LEFT JOIN Books b ON r.BookID = b.BookID
    LEFT JOIN Users approver ON r.ApproverID = approver.UserID
    WHERE (@Status IS NULL OR r.Status = @Status)
        AND (@RequestType IS NULL OR r.RequestType = @RequestType)
    ORDER BY r.RequestDate DESC;
END
GO

PRINT N'✓ Đã tạo thành công 12 Stored Procedures';
PRINT N'';
PRINT N'Danh sách Procedures:';
PRINT N'  1.  sp_SubmitRequest        - Gửi yêu cầu';
PRINT N'  2.  sp_ApproveBorrow        - Duyệt mượn sách';
PRINT N'  3.  sp_ApproveReturn        - Duyệt trả sách';
PRINT N'  4.  sp_ManageStock          - Quản lý kho sách';
PRINT N'  5.  sp_RejectRequest        - Từ chối yêu cầu';
PRINT N'  6.  sp_ViewMyRequests       - Xem yêu cầu của tôi';
PRINT N'  7.  sp_ViewPendingRequests  - Xem yêu cầu chờ duyệt';
PRINT N'  8.  sp_BookStatistics       - Thống kê sách';
PRINT N'  9.  sp_GetUserIdByUsername  - Lấy UserID theo Username';
PRINT N'  10. sp_GetBooks             - Lấy danh sách sách';
PRINT N'  11. sp_ApproveGenericRequest- Duyệt yêu cầu ThemSachMoi/TaiBan';
PRINT N'  12. sp_ViewAllRequests      - Xem tất cả yêu cầu (Thủ thư)';
GO