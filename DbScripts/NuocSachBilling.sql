USE master;
GO

IF DB_ID(N'NuocSachBillingDb') IS NULL
BEGIN
    CREATE DATABASE NuocSachBillingDb;
END
GO

USE NuocSachBillingDb;
GO

IF OBJECT_ID(N'dbo.WaterBills', N'U') IS NOT NULL DROP TABLE dbo.WaterBills;
IF OBJECT_ID(N'dbo.MeterReadings', N'U') IS NOT NULL DROP TABLE dbo.MeterReadings;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NOT NULL DROP TABLE dbo.AppUsers;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode NVARCHAR(20) NOT NULL,
    Username NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NULL,
    Department NVARCHAR(100) NULL,
    PhoneNumber NVARCHAR(20) NULL,
    [Role] NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE UNIQUE INDEX IX_Users_EmployeeCode ON dbo.Users(EmployeeCode);
CREATE UNIQUE INDEX IX_Users_Username ON dbo.Users(Username);
GO

CREATE TABLE dbo.Customers
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode NVARCHAR(20) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    PhoneNumber NVARCHAR(20) NULL,
    MeterSerial NVARCHAR(50) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),
    Note NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE UNIQUE INDEX IX_Customers_CustomerCode ON dbo.Customers(CustomerCode);
CREATE UNIQUE INDEX IX_Customers_MeterSerial ON dbo.Customers(MeterSerial);
GO

CREATE TABLE dbo.MeterReadings
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    BillingMonth DATE NOT NULL,
    PreviousIndex INT NOT NULL,
    CurrentIndex INT NOT NULL,
    Consumption INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    RecordedAt DATETIME2 NOT NULL CONSTRAINT DF_MeterReadings_RecordedAt DEFAULT (SYSDATETIME()),
    RecordedByUserId INT NOT NULL,
    Note NVARCHAR(1000) NULL,
    CONSTRAINT FK_MeterReadings_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
    CONSTRAINT FK_MeterReadings_Users FOREIGN KEY (RecordedByUserId) REFERENCES dbo.Users(Id),
    CONSTRAINT CK_MeterReadings_Indexes CHECK (CurrentIndex >= PreviousIndex)
);
GO

CREATE UNIQUE INDEX IX_MeterReadings_CustomerId_BillingMonth ON dbo.MeterReadings(CustomerId, BillingMonth);
GO

CREATE TABLE dbo.WaterBills
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    MeterReadingId INT NOT NULL,
    BillCode NVARCHAR(30) NOT NULL,
    BillingMonth DATE NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    DueDate DATE NOT NULL,
    IsPaid BIT NOT NULL CONSTRAINT DF_WaterBills_IsPaid DEFAULT (0),
    PaidAt DATETIME2 NULL,
    Note NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_WaterBills_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_WaterBills_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
    CONSTRAINT FK_WaterBills_MeterReadings FOREIGN KEY (MeterReadingId) REFERENCES dbo.MeterReadings(Id)
);
GO

CREATE UNIQUE INDEX IX_WaterBills_BillCode ON dbo.WaterBills(BillCode);
CREATE UNIQUE INDEX IX_WaterBills_CustomerId_BillingMonth ON dbo.WaterBills(CustomerId, BillingMonth);
CREATE UNIQUE INDEX IX_WaterBills_MeterReadingId ON dbo.WaterBills(MeterReadingId);
GO

CREATE OR ALTER PROCEDURE dbo.sp_AppUser_Upsert
    @Id INT = NULL,
    @EmployeeCode NVARCHAR(20),
    @Username NVARCHAR(50),
    @FullName NVARCHAR(150),
    @Email NVARCHAR(150) = NULL,
    @Department NVARCHAR(100) = NULL,
    @PhoneNumber NVARCHAR(20) = NULL,
    @Role NVARCHAR(20),
    @PasswordHash NVARCHAR(500),
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL
    BEGIN
        INSERT INTO dbo.Users(EmployeeCode, Username, FullName, Email, Department, PhoneNumber, Role, PasswordHash, IsActive)
        VALUES(@EmployeeCode, @Username, @FullName, @Email, @Department, @PhoneNumber, @Role, @PasswordHash, @IsActive);
        RETURN;
    END

    UPDATE dbo.Users
    SET EmployeeCode = @EmployeeCode,
        Username = @Username,
        FullName = @FullName,
        Email = @Email,
        Department = @Department,
        PhoneNumber = @PhoneNumber,
        Role = @Role,
        PasswordHash = @PasswordHash,
        IsActive = @IsActive
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Customer_Upsert
    @Id INT = NULL,
    @CustomerCode NVARCHAR(20),
    @FullName NVARCHAR(150),
    @Address NVARCHAR(250),
    @PhoneNumber NVARCHAR(20) = NULL,
    @MeterSerial NVARCHAR(50),
    @UnitPrice DECIMAL(18,2),
    @Note NVARCHAR(1000) = NULL,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL
    BEGIN
        INSERT INTO dbo.Customers(CustomerCode, FullName, Address, PhoneNumber, MeterSerial, UnitPrice, Note, IsActive)
        VALUES(@CustomerCode, @FullName, @Address, @PhoneNumber, @MeterSerial, @UnitPrice, @Note, @IsActive);
        RETURN;
    END

    UPDATE dbo.Customers
    SET CustomerCode = @CustomerCode,
        FullName = @FullName,
        Address = @Address,
        PhoneNumber = @PhoneNumber,
        MeterSerial = @MeterSerial,
        UnitPrice = @UnitPrice,
        Note = @Note,
        IsActive = @IsActive
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Customer_Deactivate
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Customers SET IsActive = 0 WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MeterReading_Upsert
    @Id INT = NULL,
    @CustomerId INT,
    @BillingMonth DATE,
    @PreviousIndex INT,
    @CurrentIndex INT,
    @RecordedByUserId INT,
    @Note NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UnitPrice DECIMAL(18,2);
    DECLARE @Consumption INT = @CurrentIndex - @PreviousIndex;
    DECLARE @TotalAmount DECIMAL(18,2);

    SELECT @UnitPrice = UnitPrice
    FROM dbo.Customers
    WHERE Id = @CustomerId;

    SET @TotalAmount = @Consumption * @UnitPrice;

    IF @Id IS NULL
    BEGIN
        INSERT INTO dbo.MeterReadings
        (
            CustomerId, BillingMonth, PreviousIndex, CurrentIndex, Consumption,
            UnitPrice, TotalAmount, RecordedByUserId, Note
        )
        VALUES
        (
            @CustomerId, @BillingMonth, @PreviousIndex, @CurrentIndex, @Consumption,
            @UnitPrice, @TotalAmount, @RecordedByUserId, @Note
        );

        SET @Id = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE dbo.MeterReadings
        SET CustomerId = @CustomerId,
            BillingMonth = @BillingMonth,
            PreviousIndex = @PreviousIndex,
            CurrentIndex = @CurrentIndex,
            Consumption = @Consumption,
            UnitPrice = @UnitPrice,
            TotalAmount = @TotalAmount,
            RecordedByUserId = @RecordedByUserId,
            Note = @Note
        WHERE Id = @Id;
    END

    EXEC dbo.sp_WaterBill_SyncByMeterReading @MeterReadingId = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MeterReading_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.WaterBills WHERE MeterReadingId = @Id AND IsPaid = 0;
    DELETE FROM dbo.MeterReadings WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_WaterBill_SyncByMeterReading
    @MeterReadingId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE
        @CustomerId INT,
        @BillingMonth DATE,
        @Amount DECIMAL(18,2),
        @BillCode NVARCHAR(30),
        @DueDate DATE,
        @CustomerCode NVARCHAR(20);

    SELECT
        @CustomerId = mr.CustomerId,
        @BillingMonth = mr.BillingMonth,
        @Amount = mr.TotalAmount,
        @CustomerCode = c.CustomerCode
    FROM dbo.MeterReadings mr
    INNER JOIN dbo.Customers c ON c.Id = mr.CustomerId
    WHERE mr.Id = @MeterReadingId;

    SET @BillCode = CONCAT(N'HD-', FORMAT(@BillingMonth, 'yyyyMM'), N'-', @CustomerCode);
    SET @DueDate = DATEADD(DAY, 9, DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(@BillingMonth), MONTH(@BillingMonth), 1)));

    IF EXISTS (SELECT 1 FROM dbo.WaterBills WHERE MeterReadingId = @MeterReadingId)
    BEGIN
        UPDATE dbo.WaterBills
        SET CustomerId = @CustomerId,
            BillingMonth = @BillingMonth,
            BillCode = @BillCode,
            Amount = @Amount,
            DueDate = @DueDate
        WHERE MeterReadingId = @MeterReadingId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.WaterBills(CustomerId, MeterReadingId, BillCode, BillingMonth, Amount, DueDate)
        VALUES(@CustomerId, @MeterReadingId, @BillCode, @BillingMonth, @Amount, @DueDate);
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_WaterBill_UpdateStatus
    @Id INT,
    @DueDate DATE,
    @IsPaid BIT,
    @PaidAt DATETIME2 = NULL,
    @Note NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.WaterBills
    SET DueDate = @DueDate,
        IsPaid = @IsPaid,
        PaidAt = CASE WHEN @IsPaid = 1 THEN ISNULL(@PaidAt, SYSDATETIME()) ELSE NULL END,
        Note = @Note
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Report_Bills
    @Keyword NVARCHAR(100) = NULL,
    @FromMonth DATE = NULL,
    @ToMonth DATE = NULL,
    @IsPaid BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        wb.Id,
        wb.BillCode,
        wb.BillingMonth,
        wb.Amount,
        wb.DueDate,
        wb.IsPaid,
        wb.PaidAt,
        c.CustomerCode,
        c.FullName,
        c.Address,
        mr.Consumption
    FROM dbo.WaterBills wb
    INNER JOIN dbo.Customers c ON c.Id = wb.CustomerId
    INNER JOIN dbo.MeterReadings mr ON mr.Id = wb.MeterReadingId
    WHERE
        (@Keyword IS NULL OR @Keyword = N'' OR
            wb.BillCode LIKE N'%' + @Keyword + N'%' OR
            c.CustomerCode LIKE N'%' + @Keyword + N'%' OR
            c.FullName LIKE N'%' + @Keyword + N'%' OR
            c.Address LIKE N'%' + @Keyword + N'%')
        AND (@FromMonth IS NULL OR wb.BillingMonth >= @FromMonth)
        AND (@ToMonth IS NULL OR wb.BillingMonth <= @ToMonth)
        AND (@IsPaid IS NULL OR wb.IsPaid = @IsPaid)
    ORDER BY wb.BillingMonth DESC, wb.BillCode;
END
GO
