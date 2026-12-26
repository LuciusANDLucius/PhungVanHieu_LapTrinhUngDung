-- =============================================================================
-- Ho ten sinh vien: Phung Van Hieu | MSSV: 2124110192
-- Do an: Thiet ke va Lap trinh Phan mem Quan ly Kho hang va Ban hang da tang
-- Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenEnterpriseDb)
-- Mo ta: Script T-SQL tao 3 Stored Procedures Bao cao Doanh thu & Top San pham (Buoi 5 - Tiet 3)
-- =============================================================================

IF DB_ID(N'PhungVanHieuMocGardenEnterpriseDb') IS NULL
    CREATE DATABASE [PhungVanHieuMocGardenEnterpriseDb];
GO

USE [PhungVanHieuMocGardenEnterpriseDb];
GO

-- 1. Thong ke tong hop doanh thu ca ban theo nhan vien thu ngan (sp_GetRevenueByCashier)
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByCashier;
GO

CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Thong ke doanh thu ca ban theo khoang ngay (Bai tap 3.1 - sp_GetRevenueByDateRange)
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
        ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
        ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Thong ke Top 5 san pham rau cu qua Moc Garden ban chay nhat (Bai tap 3.2 - sp_GetTop5SellingProducts)
IF OBJECT_ID('sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.SkuBarcode AS Barcode,
        p.ProductName,
        p.SaleMode,
        p.UnitName,
        ISNULL(SUM(od.Quantity), 0) AS TotalQuantitySold,
        ISNULL(SUM(od.LineTotal), 0) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.SkuBarcode, p.ProductName, p.SaleMode, p.UnitName
    ORDER BY TotalRevenue DESC, TotalQuantitySold DESC;
END
GO
