-- =============================================
-- MIGRATION SCRIPT: Add DueDate, ReturnDate, Quantity, BorrowRequestID to Requests
-- Run this on an existing LibraryManagement database
-- =============================================
USE LibraryManagement;
GO

-- Add new columns if they don't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Requests') AND name = 'Quantity')
    ALTER TABLE Requests ADD Quantity INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Requests') AND name = 'DueDate')
    ALTER TABLE Requests ADD DueDate DATETIME NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Requests') AND name = 'ReturnDate')
    ALTER TABLE Requests ADD ReturnDate DATETIME NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Requests') AND name = 'BorrowRequestID')
    ALTER TABLE Requests ADD BorrowRequestID INT NULL;
GO

-- Add FK for BorrowRequestID -> Requests.RequestID (self-referencing)
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Requests_BorrowRequest')
    ALTER TABLE Requests ADD CONSTRAINT FK_Requests_BorrowRequest
        FOREIGN KEY (BorrowRequestID) REFERENCES Requests(RequestID);
GO

PRINT N'Schema migration complete.';
