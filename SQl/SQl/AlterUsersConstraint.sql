-- =============================================
-- MIGRATION: Cập nhật CHECK constraint trên bảng Users
-- Cho phép UserType = 'Librarian' (trước đây chỉ có 'Student', 'Lecturer')
-- =============================================
-- Lý do: Librarian cần có bản ghi trong Users để có UserID,
-- vì sp_GetUserIdByUsername, sp_ApproveBorrow, sp_ApproveGenericRequest
-- đều cần ApproverID là UserID hợp lệ từ bảng Users.
-- =============================================

USE LibraryManagement;
GO

-- Bước 1: Tìm và xóa CHECK constraint cũ trên cột UserType
DECLARE @ConstraintName NVARCHAR(200);

SELECT @ConstraintName = dc.name
FROM sys.check_constraints dc
INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
WHERE dc.parent_object_id = OBJECT_ID('Users')
  AND c.name = 'UserType';

IF @ConstraintName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE Users DROP CONSTRAINT ' + @ConstraintName);
    PRINT N'✓ Đã xóa constraint cũ: ' + @ConstraintName;
END
ELSE
BEGIN
    PRINT N'⚠ Không tìm thấy CHECK constraint trên cột UserType';
END
GO

-- Bước 2: Thêm CHECK constraint mới cho phép 'Librarian' và 'Admin'
ALTER TABLE Users
ADD CONSTRAINT CHK_Users_UserType CHECK (UserType IN (N'Student', N'Lecturer', N'Librarian', N'Admin'));
GO

PRINT N'✓ Đã thêm constraint mới: CHK_Users_UserType (Student, Lecturer, Librarian, Admin)';
GO
