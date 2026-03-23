-- SQL Migration Script: Rename Database Tables to Vietnamese
-- Created: 2026-03-23
-- Purpose: Upgrade database schema to use Vietnamese naming conventions
-- 
-- TABLE MAPPING:
-- Roles -> VaiTro
-- Accounts -> TaiKhoan  
-- Users -> NguoiDung
-- Books -> Sach
-- Requests -> YeuCau
-- RefreshTokens -> LamMoiToken

SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Step 1: Drop all dependent foreign key constraints
    -- This is necessary because we'll be renaming tables that other tables reference
    
    PRINT 'Step 1: Dropping dependent foreign key constraints...';
    
    -- Drop FK from Accounts -> Roles
    IF OBJECT_ID(N'FK_Accounts_Roles', N'F') IS NOT NULL
        ALTER TABLE Accounts DROP CONSTRAINT FK_Accounts_Roles;
    
    -- Drop FK from RefreshTokens -> Accounts
    IF OBJECT_ID(N'FK_RefreshTokens_Accounts', N'F') IS NOT NULL
        ALTER TABLE RefreshTokens DROP CONSTRAINT FK_RefreshTokens_Accounts;
    
    -- Drop FK from Users -> Accounts
    IF OBJECT_ID(N'FK_Users_Accounts', N'F') IS NOT NULL
        ALTER TABLE [Users] DROP CONSTRAINT FK_Users_Accounts;
    
    -- Drop FK from Requests -> Users (Sender)
    IF OBJECT_ID(N'FK_Requests_Users_Sender', N'F') IS NOT NULL
        ALTER TABLE Requests DROP CONSTRAINT FK_Requests_Users_Sender;
    
    -- Drop FK from Requests -> Books
    IF OBJECT_ID(N'FK_Requests_Books', N'F') IS NOT NULL
        ALTER TABLE Requests DROP CONSTRAINT FK_Requests_Books;
    
    -- Drop FK from Requests -> Users (Approver)
    IF OBJECT_ID(N'FK_Requests_Users_Approver', N'F') IS NOT NULL
        ALTER TABLE Requests DROP CONSTRAINT FK_Requests_Users_Approver;

    PRINT 'Step 2: Renaming tables...';
    
    -- Rename tables (in dependency order - least dependent first)
    EXEC sp_rename 'Roles', N'VaiTrò';
    PRINT N'  - Roles -> VaiTrò';
    
    EXEC sp_rename 'Books', N'Sách';
    PRINT N'  - Books -> Sách';
    
    EXEC sp_rename 'Accounts', N'Tài Khoản';
    PRINT N'  - Accounts -> Tài Khoản';
    
    EXEC sp_rename 'Users', N'Người Dùng';
    PRINT N'  - Users -> Người Dùng';
    
    EXEC sp_rename 'Requests', N'Yêu Cầu';
    PRINT N'  - Requests -> Yêu Cầu';
    
    EXEC sp_rename 'RefreshTokens', N'Làm Mới Token';
    PRINT N'  - RefreshTokens -> Làm Mới Token';

    PRINT 'Step 3: Renaming primary keys...';
    
    -- Rename primary keys
    EXEC sp_rename N'Vai Trò.PK__Roles__8AFACE3A', N'PK_VaiTrò';
    EXEC sp_rename N'Sách.PK__Books__3DE0C707', N'PK_Sách';
    EXEC sp_rename N'Tài Khoản.PK__Accounts__349DA587', N'PK_Tài Khoản';
    EXEC sp_rename N'Người Dùng.PK__Users__1788CCAC', N'PK_Người Dùng';
    EXEC sp_rename N'Yêu Cầu.PK__Requests__33A264FA', N'PK_Yêu Cầu';
    EXEC sp_rename N'Làm Mới Token.PK__RefreshTokID', N'PK_Làm Mới Token';

    PRINT 'Step 4: Recreating foreign key constraints...';
    
    -- Recreate FK constraints with new table names
    ALTER TABLE TàiKhoản 
        ADD CONSTRAINT FK_TàiKhoản_VaiTrò FOREIGN KEY (RoleID) REFERENCES VaiTrò(RoleID);
    PRINT N'  - FK_TàiKhoản_VaiTrò created';
    
    ALTER TABLE LàmMớiToken 
        ADD CONSTRAINT FK_LàmMớiToken_TàiKhoản FOREIGN KEY (AccountID) REFERENCES TàiKhoản(AccountID) ON DELETE CASCADE;
    PRINT N'  - FK_LàmMớiToken_TàiKhoản created';
    
    ALTER TABLE NgườiDùng 
        ADD CONSTRAINT FK_NgườiDùng_TàiKhoản FOREIGN KEY (Username) REFERENCES TàiKhoản(Username);
    PRINT N'  - FK_NgườiDùng_TàiKhoản created';
    
    ALTER TABLE YêuCầu 
        ADD CONSTRAINT FK_YêuCầu_NgườiDùng_Sender FOREIGN KEY (SenderID) REFERENCES NgườiDùng(UserID) ON DELETE NO ACTION;
    PRINT N'  - FK_YêuCầu_NgườiDùng_Sender created';
    
    ALTER TABLE YêuCầu 
        ADD CONSTRAINT FK_YêuCầu_Sách FOREIGN KEY (BookID) REFERENCES Sách(BookID) ON DELETE SET NULL;
    PRINT N'  - FK_YêuCầu_Sách created';
    
    ALTER TABLE YêuCầu 
        ADD CONSTRAINT FK_YêuCầu_NgườiDùng_Approver FOREIGN KEY (ApproverID) REFERENCES NgườiDùng(UserID) ON DELETE SET NULL;
    PRINT N'  - FK_YêuCầu_NgườiDùng_Approver created';

    PRINT 'Step 5: Verifying table structure...';
    
    -- Verify tables exist with new names
    IF OBJECT_ID(N'Vai Trò', N'U') IS NOT NULL
        PRINT N'  ✓ Vai Trò table verified';
    IF OBJECT_ID(N'Tài Khoản', N'U') IS NOT NULL
        PRINT N'  ✓ Tài Khoản table verified';
    IF OBJECT_ID(N'Người Dùng', N'U') IS NOT NULL
        PRINT N'  ✓ Người Dùng table verified';
    IF OBJECT_ID(N'Sách', N'U') IS NOT NULL
        PRINT N'  ✓ Sách table verified';
    IF OBJECT_ID(N'Yêu Cầu', N'U') IS NOT NULL
        PRINT N'  ✓ Yêu Cầu table verified';
    IF OBJECT_ID(N'Làm Mới Token', N'U') IS NOT NULL
        PRINT N'  ✓ Làm Mới Token table verified';

    COMMIT TRANSACTION;
    
    PRINT '';
    PRINT 'Migration completed successfully!';
    PRINT 'All tables have been renamed to Vietnamese naming conventions.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();
    
    PRINT 'ERROR: ' + @ErrorMessage;
    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;

SET NOCOUNT OFF;
