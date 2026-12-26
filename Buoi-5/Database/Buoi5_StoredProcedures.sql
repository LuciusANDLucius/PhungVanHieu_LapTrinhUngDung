-- =============================================================================
-- Ho ten sinh vien: Phung Van Hieu
-- Ma sinh vien: 2124110192
-- Ngay tao: 26/12/2026
-- Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenDb)
-- Mo ta: Script T-SQL tao Stored Procedures cho Buoi 5 (Tiet 3 & Bai tap mo rong)
-- =============================================================================

IF DB_ID(N'PhungVanHieuMocGardenDb') IS NULL
    CREATE DATABASE [PhungVanHieuMocGardenDb];
GO

USE [PhungVanHieuMocGardenDb];
GO

-- =============================================================================
-- 1. THU TUC CHUAN TIET 3: Thong ke tong hop doanh thu ca ban theo thu ngan
-- =============================================================================
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByCashier;
GO

CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    -- SET NOCOUNT ON: Ngan SQL Server gui thong bao so dong bi anh huong (DoneInProc)
    -- Giup toi uu toc do truyen goi tin qua mang cho SqlDataReader
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- =============================================================================
-- 2. BAI TAP MO RONG 3.1: Bao cao Doanh thu theo Khoang ngay (Co tham so)
-- =============================================================================
IF OBJECT_ID('sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- =============================================================================
-- 3. BAI TAP MO RONG 3.2: Top 5 San pham Rau cu qua Moc Garden Ban chay nhat
-- =============================================================================
IF OBJECT_ID('sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

-- Cau lenh kiem thu nhanh tren SSMS:
-- EXEC sp_GetRevenueByCashier;
-- EXEC sp_GetRevenueByDateRange '2026-12-01 00:00:00', '2026-12-31 23:59:59';
-- EXEC sp_GetTop5SellingProducts;
