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
    @Description NVARCHAR(500) = NULL,
    @RequestedTitle NVARCHAR(200) = NULL,
    @RequestedAuthor NVARCHAR(100) = NULL,
    @RequestedCategory NVARCHAR(50) = NULL,
    @RequestedQuantity INT = NULL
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
            
            IF @RequestedQuantity IS NULL OR @RequestedQuantity <= 0
            BEGIN
                RAISERROR(N'Số lượng mượn phải lớn hơn 0', 16, 1);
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
            
            IF @Available < @RequestedQuantity
            BEGIN
                RAISERROR(N'Sách không đủ số lượng để mượn', 16, 1);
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
            
            IF @RequestedQuantity IS NULL OR @RequestedQuantity <= 0
            BEGIN
                RAISERROR(N'Số lượng trả phải lớn hơn 0', 16, 1);
                RETURN;
            END
        END
        ELSE IF @RequestType = N'ThemSachMoi'
        BEGIN
            -- Yêu cầu thêm sách mới: phải có thông tin sách
            IF @RequestedTitle IS NULL OR LEN(@RequestedTitle) = 0
            BEGIN
                RAISERROR(N'Yêu cầu thêm sách mới phải có tên sách', 16, 1);
                RETURN;
            END
            IF @RequestedAuthor IS NULL OR LEN(@RequestedAuthor) = 0
            BEGIN
                RAISERROR(N'Yêu cầu thêm sách mới phải có tác giả', 16, 1);
                RETURN;
            END
            IF @RequestedQuantity IS NULL OR @RequestedQuantity <= 0
            BEGIN
                RAISERROR(N'Số lượng phải lớn hơn 0', 16, 1);
                RETURN;
            END
        END
        ELSE IF @RequestType = N'TaiBan'
        BEGIN
            -- Yêu cầu tái bản: phải có thông tin sách
            IF @RequestedTitle IS NULL OR LEN(@RequestedTitle) = 0
            BEGIN
                RAISERROR(N'Yêu cầu tái bản phải có tên sách', 16, 1);
                RETURN;
            END
            IF @RequestedQuantity IS NULL OR @RequestedQuantity <= 0
            BEGIN
                RAISERROR(N'Số lượng tái bản phải lớn hơn 0', 16, 1);
                RETURN;
            END
        END
        ELSE IF @RequestType = N'GiaHan'
        BEGIN
            -- Yêu cầu gia hạn: phải có BookID
            IF @BookID IS NULL
            BEGIN
                RAISERROR(N'Yêu cầu gia hạn phải chỉ định BookID', 16, 1);
                RETURN;
            END
            -- Kiểm tra có đang mượn sách này không
            IF NOT EXISTS (
                SELECT 1 FROM Requests
                WHERE SenderID = @SenderID AND BookID = @BookID
                    AND RequestType = N'Muon' AND Status = 1
                    AND NOT EXISTS (
                        SELECT 1 FROM Requests r2
                        WHERE r2.SenderID = @SenderID AND r2.BookID = @BookID
                            AND r2.RequestType = N'Tra' AND r2.Status IN (0, 1)
                            AND r2.RequestDate > Requests.RequestDate
                    )
            )
            BEGIN
                RAISERROR(N'Bạn không có sách này đang mượn để gia hạn', 16, 1);
                RETURN;
            END
        END
        
        -- Thêm yêu cầu
        INSERT INTO Requests (SenderID, BookID, RequestType, Description, 
                              RequestedTitle, RequestedAuthor, RequestedCategory, RequestedQuantity,
                              RequestDate, Status)
        VALUES (@SenderID, @BookID, @RequestType, @Description,
                @RequestedTitle, @RequestedAuthor, @RequestedCategory, @RequestedQuantity,
                GETDATE(), 0);
        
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
        
        DECLARE @BookID INT, @CurrentStatus INT, @RequestType NVARCHAR(20), @SenderID INT, @RequestedQuantity INT;
        
        -- Lấy thông tin yêu cầu
        SELECT 
            @BookID = BookID, 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @SenderID = SenderID,
            @RequestedQuantity = ISNULL(RequestedQuantity, 1)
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
        
        IF @Available < @RequestedQuantity
        BEGIN
            RAISERROR(N'Sách không đủ số lượng để duyệt yêu cầu', 16, 1);
            RETURN;
        END
        
        -- Cập nhật yêu cầu
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE(),
            DueDate = DATEADD(day, 7, GETDATE())
        WHERE RequestID = @RequestID;
        
        -- Giảm số lượng sách
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity - @RequestedQuantity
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
        
        DECLARE @BookID INT, @CurrentStatus INT, @RequestType NVARCHAR(20), @SenderID INT, @RequestedQuantity INT;
        
        -- Lấy thông tin yêu cầu
        SELECT 
            @BookID = BookID, 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @SenderID = SenderID,
            @RequestedQuantity = ISNULL(RequestedQuantity, 1)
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
            ApprovalDate = GETDATE(),
            ReturnDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        -- Tăng số lượng sách
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity + @RequestedQuantity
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
        COALESCE(b.Title, r.RequestedTitle) AS [Tên sách],
        COALESCE(b.Author, r.RequestedAuthor) AS [Tác giả YC],
        COALESCE(b.Category, r.RequestedCategory) AS [Thể loại YC],
        r.RequestedQuantity AS [Số lượng YC],
        r.Description AS [Mô tả],
        r.RequestDate AS [Ngày gửi],
        CASE r.Status 
            WHEN 0 THEN N'Chờ duyệt'
            WHEN 1 THEN N'Đã duyệt'
            WHEN 2 THEN N'Từ chối'
        END AS [Trạng thái],
        u.FullName AS [Người duyệt],
        r.ApprovalDate AS [Ngày duyệt],
        CASE 
            WHEN r.RequestType = 'Muon' AND r.Status = 1 AND r.DueDate IS NOT NULL AND r.DueDate >= GETDATE() 
            THEN DATEDIFF(day, GETDATE(), r.DueDate) 
            ELSE NULL 
        END AS DaysRemaining,
        CASE 
            WHEN r.RequestType = 'Muon' AND r.Status = 1 AND r.DueDate IS NOT NULL AND r.DueDate < GETDATE() 
            THEN DATEDIFF(day, r.DueDate, GETDATE()) 
            ELSE NULL 
        END AS OverdueDays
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
        COALESCE(b.Title, r.RequestedTitle) AS [Tên sách],
        COALESCE(b.Author, r.RequestedAuthor) AS [Tác giả YC],
        COALESCE(b.Category, r.RequestedCategory) AS [Thể loại YC],
        r.RequestedQuantity AS [Số lượng YC],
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
        Title,
        Author,
        Category,
        TotalQuantity,
        AvailableQuantity,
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
        
        DECLARE @CurrentStatus INT, @RequestType NVARCHAR(20), @BookID INT;
        DECLARE @ReqTitle NVARCHAR(200), @ReqAuthor NVARCHAR(100), 
                @ReqCategory NVARCHAR(50), @ReqQuantity INT;
        
        SELECT 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @BookID = BookID,
            @ReqTitle = RequestedTitle,
            @ReqAuthor = RequestedAuthor,
            @ReqCategory = RequestedCategory,
            @ReqQuantity = RequestedQuantity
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
        
        -- Xử lý theo loại yêu cầu
        IF @RequestType = N'ThemSachMoi'
        BEGIN
            -- Kiểm tra dữ liệu sách
            IF @ReqTitle IS NULL OR @ReqAuthor IS NULL OR @ReqQuantity IS NULL OR @ReqQuantity <= 0
            BEGIN
                RAISERROR(N'Yêu cầu thiếu thông tin sách (Tên, Tác giả, Số lượng)', 16, 1);
                RETURN;
            END
            
            -- Thêm sách mới vào Books
            INSERT INTO Books (Title, Author, Category, TotalQuantity, AvailableQuantity)
            VALUES (@ReqTitle, @ReqAuthor, @ReqCategory, @ReqQuantity, @ReqQuantity);
            
            DECLARE @NewBookID INT = SCOPE_IDENTITY();
            
            -- Cập nhật BookID trong Requests để liên kết
            UPDATE Requests
            SET BookID = @NewBookID
            WHERE RequestID = @RequestID;
        END
        ELSE IF @RequestType = N'TaiBan'
        BEGIN
            -- Kiểm tra dữ liệu tái bản
            IF @ReqQuantity IS NULL OR @ReqQuantity <= 0
            BEGIN
                RAISERROR(N'Số lượng tái bản phải lớn hơn 0', 16, 1);
                RETURN;
            END
            
            IF @BookID IS NOT NULL
            BEGIN
                -- Tái bản cho sách đã có trong hệ thống
                UPDATE Books
                SET TotalQuantity = TotalQuantity + @ReqQuantity,
                    AvailableQuantity = AvailableQuantity + @ReqQuantity
                WHERE BookID = @BookID;
            END
            ELSE IF @ReqTitle IS NOT NULL AND @ReqAuthor IS NOT NULL
            BEGIN
                -- Tái bản nhưng sách chưa có → thêm mới
                INSERT INTO Books (Title, Author, Category, TotalQuantity, AvailableQuantity)
                VALUES (@ReqTitle, @ReqAuthor, @ReqCategory, @ReqQuantity, @ReqQuantity);
                
                DECLARE @NewReprintBookID INT = SCOPE_IDENTITY();
                
                UPDATE Requests
                SET BookID = @NewReprintBookID
                WHERE RequestID = @RequestID;
            END
            ELSE
            BEGIN
                RAISERROR(N'Yêu cầu tái bản thiếu thông tin sách hoặc BookID', 16, 1);
                RETURN;
            END
        END
        
        -- Cập nhật trạng thái yêu cầu
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        COMMIT TRANSACTION;
        
        SELECT 
            @RequestID AS RequestID,
            N'Thành công' AS Status,
            N'Yêu cầu đã được duyệt và xử lý thành công!' AS Message;
        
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
        COALESCE(b.Title, r.RequestedTitle) AS [Tên sách],
        COALESCE(b.Author, r.RequestedAuthor) AS [Tác giả YC],
        COALESCE(b.Category, r.RequestedCategory) AS [Thể loại YC],
        r.RequestedQuantity AS [Số lượng YC],
        b.AvailableQuantity AS [SL còn],
        r.Description AS [Mô tả],
        r.RequestDate AS [Ngày gửi],
        CASE r.Status 
            WHEN 0 THEN N'Chờ duyệt'
            WHEN 1 THEN N'Đã duyệt'
            WHEN 2 THEN N'Từ chối'
        END AS [Trạng thái],
        approver.FullName AS [Người duyệt],
        r.ApprovalDate AS [Ngày duyệt],
        CASE 
            WHEN r.RequestType = 'Muon' AND r.Status = 1 AND r.DueDate IS NOT NULL AND r.DueDate >= GETDATE() 
            THEN DATEDIFF(day, GETDATE(), r.DueDate) 
            ELSE NULL 
        END AS DaysRemaining,
        CASE 
            WHEN r.RequestType = 'Muon' AND r.Status = 1 AND r.DueDate IS NOT NULL AND r.DueDate < GETDATE() 
            THEN DATEDIFF(day, r.DueDate, GETDATE()) 
            ELSE NULL 
        END AS OverdueDays
    FROM Requests r
    INNER JOIN Users u ON r.SenderID = u.UserID
    LEFT JOIN Books b ON r.BookID = b.BookID
    LEFT JOIN Users approver ON r.ApproverID = approver.UserID
    WHERE (@Status IS NULL OR r.Status = @Status)
        AND (@RequestType IS NULL OR r.RequestType = @RequestType)
    ORDER BY r.RequestDate DESC;
END
GO

-- =============================================
-- SP13: ĐĂNG NHẬP (Login)
-- =============================================
IF OBJECT_ID('sp_Login', 'P') IS NOT NULL
    DROP PROCEDURE sp_Login;
GO

CREATE PROCEDURE sp_Login
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT a.Password, a.Status, r.RoleName
    FROM Accounts a
    INNER JOIN Roles r ON a.RoleID = r.RoleID
    WHERE a.Username = @Username;
END
GO

-- =============================================
-- SP14: ĐĂNG KÝ TÀI KHOẢN (Register)
-- =============================================
IF OBJECT_ID('sp_Register', 'P') IS NOT NULL
    DROP PROCEDURE sp_Register;
GO

CREATE PROCEDURE sp_Register
    @Username NVARCHAR(50),
    @Password NVARCHAR(255),
    @Email NVARCHAR(100),
    @RoleName NVARCHAR(50) -- 'Student', 'Lecturer', 'Librarian'
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra username đã tồn tại
        IF EXISTS (SELECT 1 FROM Accounts WHERE Username = @Username)
        BEGIN
            RAISERROR(N'Tên đăng nhập đã tồn tại.', 16, 1);
            RETURN;
        END
        
        -- Lấy RoleID
        DECLARE @RoleID INT;
        SELECT @RoleID = RoleID FROM Roles WHERE RoleName = @RoleName;
        
        IF @RoleID IS NULL
        BEGIN
            -- Tạo role nếu chưa có
            INSERT INTO Roles (RoleName) VALUES (@RoleName);
            SET @RoleID = SCOPE_IDENTITY();
        END
        
        -- Tạo tài khoản
        INSERT INTO Accounts (Username, Password, RoleID, Status)
        VALUES (@Username, @Password, @RoleID, N'Active');
        
        -- Tạo thông tin người dùng
        -- UserType map từ RoleName
        DECLARE @UserType NVARCHAR(20) = @RoleName;
        
        INSERT INTO Users (FullName, Email, Username, UserType)
        VALUES (@Username, @Email, @Username, @UserType);
        
        COMMIT TRANSACTION;
        
        SELECT N'Thành công' AS Status, N'Đăng ký thành công!' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- SP15: LẤY TÀI KHOẢN THEO EMAIL (ForgotPassword)
-- =============================================
IF OBJECT_ID('sp_GetAccountsByEmail', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAccountsByEmail;
GO

CREATE PROCEDURE sp_GetAccountsByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT a.Username, r.RoleName
    FROM Users u
    INNER JOIN Accounts a ON u.Username = a.Username
    INNER JOIN Roles r ON a.RoleID = r.RoleID
    WHERE u.Email = @Email AND a.Status = N'Active';
END
GO

-- =============================================
-- SP16: ĐỔI MẬT KHẨU (ChangePassword)
-- =============================================
IF OBJECT_ID('sp_ChangePassword', 'P') IS NOT NULL
    DROP PROCEDURE sp_ChangePassword;
GO

CREATE PROCEDURE sp_ChangePassword
    @Username NVARCHAR(50),
    @NewPassword NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Username = @Username)
    BEGIN
        RAISERROR(N'Không tìm thấy tài khoản.', 16, 1);
        RETURN;
    END
    
    UPDATE Accounts
    SET Password = @NewPassword
    WHERE Username = @Username;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

-- =============================================
-- SP17: LẤY SÁCH ĐANG MƯỢN CỦA NGƯỜI DÙNG (cho Return)
-- Trả về sách mà user đã mượn (Muon, Status=1 Duyệt)
-- nhưng chưa có yêu cầu trả được duyệt (Tra, Status=1)
-- và chưa có yêu cầu trả đang chờ (Tra, Status=0)
-- =============================================
IF OBJECT_ID('sp_GetBorrowedBooks', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetBorrowedBooks;
GO

CREATE PROCEDURE sp_GetBorrowedBooks
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RequestID,
        b.BookID,
        b.Title,
        b.Author,
        b.Category,
        r.RequestedQuantity AS [Số lượng YC],
        r.DueDate,
        CASE 
            WHEN r.DueDate IS NOT NULL AND r.DueDate >= GETDATE() 
            THEN DATEDIFF(day, GETDATE(), r.DueDate) 
            ELSE NULL 
        END AS DaysRemaining,
        CASE 
            WHEN r.DueDate IS NOT NULL AND r.DueDate < GETDATE() 
            THEN DATEDIFF(day, r.DueDate, GETDATE()) 
            ELSE NULL 
        END AS OverdueDays
    FROM Requests r
    INNER JOIN Books b ON r.BookID = b.BookID
    WHERE r.SenderID = @UserID
        AND r.RequestType = N'Muon'
        AND r.Status = 1  -- Đã duyệt mượn
        AND NOT EXISTS (
            -- Chưa có yêu cầu trả đã duyệt hoặc đang chờ cho cùng sách & user
            SELECT 1 FROM Requests r2
            WHERE r2.SenderID = @UserID
                AND r2.BookID = r.BookID
                AND r2.RequestType = N'Tra'
                AND r2.Status IN (0, 1)  -- Đang chờ hoặc đã duyệt
                AND r2.RequestDate > r.RequestDate
        )
    ORDER BY b.Title;
END
GO

PRINT N'✓ Đã tạo thành công 17 Stored Procedures';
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
PRINT N'  13. sp_Login                - Đăng nhập';
PRINT N'  14. sp_Register             - Đăng ký tài khoản';
PRINT N'  15. sp_GetAccountsByEmail   - Lấy tài khoản theo email';
PRINT N'  16. sp_ChangePassword       - Đổi mật khẩu';
PRINT N'  17. sp_GetBorrowedBooks     - Lấy sách đang mượn của người dùng';
PRINT N'  18. sp_ApproveRequest       - Duyệt yêu cầu (route tự động)';
PRINT N'  19. sp_ApproveExtend        - Duyệt gia hạn';
GO

-- =============================================
-- SP18: DUYỆT YÊU CẦU TỰ ĐỘNG (Route theo RequestType)
-- Librarian.cs gọi SP này cho Muon/Tra/GiaHan
-- =============================================
IF OBJECT_ID('sp_ApproveRequest', 'P') IS NOT NULL
    DROP PROCEDURE sp_ApproveRequest;
GO

CREATE PROCEDURE sp_ApproveRequest
    @RequestID INT,
    @ApproverID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @RequestType NVARCHAR(20);
    
    SELECT @RequestType = RequestType
    FROM Requests
    WHERE RequestID = @RequestID;
    
    IF @RequestType IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
        RETURN;
    END
    
    IF @RequestType = N'Muon'
    BEGIN
        EXEC sp_ApproveBorrow @RequestID = @RequestID, @ApproverID = @ApproverID;
    END
    ELSE IF @RequestType = N'Tra'
    BEGIN
        EXEC sp_ApproveReturn @RequestID = @RequestID, @ApproverID = @ApproverID;
    END
    ELSE IF @RequestType = N'GiaHan'
    BEGIN
        EXEC sp_ApproveExtend @RequestID = @RequestID, @ApproverID = @ApproverID;
    END
    ELSE IF @RequestType IN (N'ThemSachMoi', N'TaiBan')
    BEGIN
        EXEC sp_ApproveGenericRequest @RequestID = @RequestID, @ApproverID = @ApproverID;
    END
    ELSE
    BEGIN
        RAISERROR(N'Loại yêu cầu không hợp lệ: %s', 16, 1, @RequestType);
    END
END
GO

-- =============================================
-- SP19: DUYỆT GIA HẠN (Thủ thư)
-- Gia hạn thêm 7 ngày từ DueDate hiện tại (hoặc từ hôm nay nếu đã quá hạn)
-- =============================================
IF OBJECT_ID('sp_ApproveExtend', 'P') IS NOT NULL
    DROP PROCEDURE sp_ApproveExtend;
GO

CREATE PROCEDURE sp_ApproveExtend
    @RequestID INT,
    @ApproverID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @BookID INT, @CurrentStatus INT, @RequestType NVARCHAR(20), @SenderID INT;
        
        SELECT 
            @BookID = BookID, 
            @CurrentStatus = Status, 
            @RequestType = RequestType,
            @SenderID = SenderID
        FROM Requests
        WHERE RequestID = @RequestID;
        
        IF @CurrentStatus IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu với RequestID này', 16, 1);
            RETURN;
        END
        
        IF @RequestType != N'GiaHan'
        BEGIN
            RAISERROR(N'Yêu cầu này không phải là yêu cầu gia hạn', 16, 1);
            RETURN;
        END
        
        IF @CurrentStatus != 0
        BEGIN
            RAISERROR(N'Yêu cầu này đã được xử lý trước đó', 16, 1);
            RETURN;
        END
        
        -- Tìm yêu cầu mượn gốc đang active để gia hạn DueDate
        DECLARE @BorrowRequestID INT, @CurrentDueDate DATETIME;
        
        SELECT TOP 1 @BorrowRequestID = r.RequestID, @CurrentDueDate = r.DueDate
        FROM Requests r
        WHERE r.SenderID = @SenderID
            AND r.BookID = @BookID
            AND r.RequestType = N'Muon'
            AND r.Status = 1
            AND NOT EXISTS (
                SELECT 1 FROM Requests r2
                WHERE r2.SenderID = @SenderID
                    AND r2.BookID = r.BookID
                    AND r2.RequestType = N'Tra'
                    AND r2.Status IN (0, 1)
                    AND r2.RequestDate > r.RequestDate
            )
        ORDER BY r.RequestDate DESC;
        
        IF @BorrowRequestID IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy yêu cầu mượn đang active cho sách này', 16, 1);
            RETURN;
        END
        
        -- Gia hạn: thêm 7 ngày từ DueDate hiện tại hoặc từ hôm nay (nếu đã quá hạn)
        DECLARE @NewDueDate DATETIME;
        IF @CurrentDueDate IS NOT NULL AND @CurrentDueDate > GETDATE()
            SET @NewDueDate = DATEADD(day, 7, @CurrentDueDate);
        ELSE
            SET @NewDueDate = DATEADD(day, 7, GETDATE());
        
        -- Cập nhật DueDate trên yêu cầu mượn gốc
        UPDATE Requests
        SET DueDate = @NewDueDate
        WHERE RequestID = @BorrowRequestID;
        
        -- Cập nhật yêu cầu gia hạn
        UPDATE Requests
        SET Status = 1,
            ApproverID = @ApproverID,
            ApprovalDate = GETDATE()
        WHERE RequestID = @RequestID;
        
        COMMIT TRANSACTION;
        
        SELECT 
            @RequestID AS RequestID,
            @SenderID AS SenderID,
            @BookID AS BookID,
            N'Thành công' AS Status,
            N'Yêu cầu gia hạn đã được duyệt! Hạn mới: ' + CONVERT(NVARCHAR, @NewDueDate, 103) AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
