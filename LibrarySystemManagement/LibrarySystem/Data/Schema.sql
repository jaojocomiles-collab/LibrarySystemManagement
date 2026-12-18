/* =====================================================================
   Library Management System - SQL Server schema
   Safe to run many times (it only creates what is missing).
   You can open this file in SSMS and press Execute, or let the app run it.
   ===================================================================== */
IF DB_ID(N'LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

/* ---------- Books ---------- */
IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
CREATE TABLE dbo.Books (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
    Isbn      NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Books_Isbn UNIQUE,
    Title     NVARCHAR(150) NOT NULL,
    Author    NVARCHAR(100) NOT NULL,
    Category  NVARCHAR(50)  NOT NULL CONSTRAINT DF_Books_Category DEFAULT (N''),
    Copies    INT NOT NULL CONSTRAINT CK_Books_Copies    CHECK (Copies >= 0),
    Available INT NOT NULL CONSTRAINT CK_Books_Available CHECK (Available >= 0),
    CONSTRAINT CK_Books_Available_Le_Copies CHECK (Available <= Copies)
);
GO

/* ---------- Members ---------- */
IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
CREATE TABLE dbo.Members (
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Members PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email    NVARCHAR(100) NOT NULL CONSTRAINT UQ_Members_Email UNIQUE,
    Phone    NVARCHAR(20)  NOT NULL CONSTRAINT DF_Members_Phone DEFAULT (N''),
    JoinedOn DATE NOT NULL CONSTRAINT DF_Members_JoinedOn DEFAULT (CAST(GETDATE() AS DATE))
);
GO

/* ---------- Loans (one row per borrowing) ---------- */
IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
CREATE TABLE dbo.Loans (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Loans PRIMARY KEY,
    BookId     INT NOT NULL CONSTRAINT FK_Loans_Books   FOREIGN KEY REFERENCES dbo.Books(Id),
    MemberId   INT NOT NULL CONSTRAINT FK_Loans_Members FOREIGN KEY REFERENCES dbo.Members(Id),
    BorrowedOn DATE NOT NULL,
    DueOn      DATE NOT NULL,
    ReturnedOn DATE NULL,
    Fine       DECIMAL(10,2) NOT NULL CONSTRAINT DF_Loans_Fine DEFAULT (0),
    CONSTRAINT CK_Loans_Dates CHECK (DueOn >= BorrowedOn AND (ReturnedOn IS NULL OR ReturnedOn >= BorrowedOn)),
    CONSTRAINT CK_Loans_Fine  CHECK (Fine >= 0)
);
GO

/* ---------- Users (login accounts; passwords are stored hashed) ---------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    FullName     NVARCHAR(100) NOT NULL,
    [Role]       NVARCHAR(20)  NOT NULL CONSTRAINT CK_Users_Role CHECK ([Role] IN (N'Admin', N'Librarian')),
    PasswordHash NVARCHAR(200) NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive   DEFAULT (1),
    MustChange   BIT NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT (0)
);
GO

/* ---------- Indexes for the joins and the "active loans" lookups ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Loans_BookId' AND object_id = OBJECT_ID(N'dbo.Loans'))
    CREATE INDEX IX_Loans_BookId ON dbo.Loans (BookId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Loans_MemberId' AND object_id = OBJECT_ID(N'dbo.Loans'))
    CREATE INDEX IX_Loans_MemberId ON dbo.Loans (MemberId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Loans_Active' AND object_id = OBJECT_ID(N'dbo.Loans'))
    CREATE INDEX IX_Loans_Active ON dbo.Loans (MemberId, DueOn) WHERE ReturnedOn IS NULL;
GO

/* ---------- Sample data (only when the tables are empty) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Books)
INSERT INTO dbo.Books (Isbn, Title, Author, Category, Copies, Available) VALUES
  (N'9780132350884', N'Clean Code', N'Robert C. Martin', N'Technology', 3, 3),
  (N'9780596517748', N'JavaScript: The Good Parts', N'Douglas Crockford', N'Technology', 2, 2),
  (N'9780142437230', N'Don Quixote', N'Miguel de Cervantes', N'Fiction', 2, 2),
  (N'9780553380163', N'A Brief History of Time', N'Stephen Hawking', N'Science', 1, 1);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Members)
INSERT INTO dbo.Members (FullName, Email, Phone) VALUES
  (N'Maria Santos',   N'maria@example.com', N'09171234567'),
  (N'Juan Dela Cruz', N'juan@example.com',  N'09181234567');
GO
