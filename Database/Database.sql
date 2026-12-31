-- ============================================================
-- نظام تتبع الشحنات — سكربت إنشاء قاعدة البيانات
-- قاعدة البيانات: ShipmentTrackingDB
-- التنفيذ: مرة واحدة في SQL Server Management Studio (SSMS)
-- السكربت آمن لإعادة التشغيل: لا يعيد إنشاء ما هو موجود،
-- ولا يكرر إدخال البذور إن كانت الجداول غير فارغة.
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ShipmentTrackingDB')
BEGIN
    CREATE DATABASE ShipmentTrackingDB;
END
GO

USE ShipmentTrackingDB;
GO

-- ---------- جدول المستخدمين ----------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Users')
BEGIN
    CREATE TABLE dbo.Users (
        UserID       INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(64) NOT NULL,
        Role         NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'DataEntry', 'Employee'))
    );
END
GO

-- ---------- جدول الشحنات ----------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Shipments')
BEGIN
    CREATE TABLE dbo.Shipments (
        ShipmentID      INT IDENTITY(1,1) PRIMARY KEY,
        SenderName      NVARCHAR(100) NOT NULL,
        ReceiverName    NVARCHAR(100) NOT NULL,
        ShipmentStatus  NVARCHAR(20) NOT NULL,
        CurrentLocation NVARCHAR(100) NULL,
        ShipmentDate    DATE NOT NULL,
        Latitude        FLOAT NULL,
        Longitude       FLOAT NULL,
        CreatedAt       DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ---------- بذور المستخدمين (فقط إن كان الجدول فارغاً) ----------
-- كلمات المرور مجزأة SHA-256 (hex صغير):
--   admin / admin123       | dataentry / entry123     | employee / emp123
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES
        (N'admin',     N'240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', N'Admin'),
        (N'dataentry', N'e4b0f600a0aff32b06f7d0bffb5786e879af11d5cf40d1e146e4d37c8a863521', N'DataEntry'),
        (N'employee',  N'e03d3ec8d5035f8721f5dc64546e59ed790dbcb3b7b598fe57057ccd7b683b00', N'Employee');
END
GO

-- ---------- بذور الشحنات التجريبية (فقط إن كان الجدول فارغاً) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.Shipments)
BEGIN
    INSERT INTO dbo.Shipments (SenderName, ReceiverName, ShipmentStatus, CurrentLocation, ShipmentDate, Latitude, Longitude) VALUES
        (N'أحمد محمد', N'خالد علي',  N'جديد',       N'صنعاء', '2026-12-31', 15.3694, 44.1910),
        (N'محمد سعيد', N'سارة أحمد', N'في الطريق',  N'حجة',   '2026-12-30', 15.6967, 43.5988),
        (N'علي حسن',   N'فاطمة عمر', N'تم التوصيل', N'إب',    '2026-12-28', 13.9667, 44.1667);
END
GO
