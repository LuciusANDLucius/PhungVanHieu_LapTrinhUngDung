-- =============================================================================
-- Ho ten sinh vien: Phung Van Hieu | MSSV: 2124110192
-- Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenDb)
-- Mo ta: Script T-SQL khoi tao toan bo CSDL 6 bang 3NF, Seed Data & 3 Stored Procedures Buoi 5
-- =============================================================================
IF DB_ID(N'PhungVanHieuMocGardenDb') IS NULL
    CREATE DATABASE [PhungVanHieuMocGardenDb];
GO

USE [PhungVanHieuMocGardenDb];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryId] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(100) NOT NULL,
        [Description] nvarchar(255) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    CREATE TABLE [Products] (
        [ProductId] int NOT NULL IDENTITY,
        [Barcode] nvarchar(50) NOT NULL,
        [ProductName] nvarchar(150) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [StockQuantity] int NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (1, N''Rau ăn lá'', N''Cải xanh, xà lách, rau muống, cải ngọt trồng hữu cơ''),
    (2, N''Củ & Rễ'', N''Cà rốt, khoai tây, củ dền, khoai lang''),
    (3, N''Quả & Cà'', N''Cà chua, dưa leo, bí đỏ, ớt chuông''),
    (4, N''Trái cây sạch'', N''Cam, ổi, chuối, bơ theo mùa''),
    (5, N''Nấm & Đậu'', N''Nấm rơm, nấm hương, đậu hũ, giá đỗ''),
    (6, N''Rau thơm & Gia vị'', N''Hành lá, ngò rí, gừng, sả, ớt'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [Price], [ProductName], [StockQuantity])
    VALUES (1, N''8936001000011'', 1, 18000.0, N''Cải xanh hữu cơ (bó 500g)'', 40),
    (2, N''8936001000028'', 1, 25000.0, N''Xà lách lô lô xanh (500g)'', 30),
    (3, N''8936001000035'', 1, 12000.0, N''Rau muống sạch (bó 400g)'', 50),
    (4, N''8936001000042'', 2, 28000.0, N''Cà rốt Đà Lạt (kg)'', 60),
    (5, N''8936001000059'', 2, 32000.0, N''Khoai tây Đà Lạt (kg)'', 70),
    (6, N''8936001000066'', 2, 35000.0, N''Củ dền đỏ (kg)'', 25),
    (7, N''8936001000073'', 3, 45000.0, N''Cà chua bi (hộp 500g)'', 35),
    (8, N''8936001000080'', 3, 30000.0, N''Dưa leo baby (kg)'', 45),
    (9, N''8936001000097'', 3, 22000.0, N''Bí đỏ hồ lô (kg)'', 20),
    (10, N''8936001000103'', 4, 38000.0, N''Cam sành (kg)'', 55),
    (11, N''8936001000110'', 4, 42000.0, N''Ổi lê Đài Loan (kg)'', 30),
    (12, N''8936001000127'', 4, 65000.0, N''Bơ sáp (kg)'', 18),
    (13, N''8936001000134'', 5, 38000.0, N''Nấm rơm tươi (hộp 300g)'', 22),
    (14, N''8936001000141'', 5, 8000.0, N''Đậu hũ non (hộp)'', 80),
    (15, N''8936001000158'', 5, 10000.0, N''Giá đỗ sạch (500g)'', 40),
    (16, N''8936001000165'', 6, 6000.0, N''Hành lá (bó 100g)'', 90),
    (17, N''8936001000172'', 6, 7000.0, N''Sả cây (bó 200g)'', 60),
    (18, N''8936001000189'', 6, 20000.0, N''Gừng tươi (500g)'', 35)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034644_InitialCreateDatabase'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212034644_InitialCreateDatabase', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034722_AddCustomersTable'
)
BEGIN
    CREATE TABLE [Customers] (
        [CustomerId] int NOT NULL IDENTITY,
        [CustomerName] nvarchar(100) NOT NULL,
        [PhoneNumber] varchar(15) NOT NULL,
        [Address] nvarchar(200) NULL,
        [RewardPoints] int NOT NULL DEFAULT 0,
        [MembershipRank] nvarchar(50) NOT NULL DEFAULT N'Chuẩn',
        CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034722_AddCustomersTable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (1, N''12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM'', N''Nguyễn Văn A'', N''Vàng'', ''0901122334'', 150),
    (2, N''45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM'', N''Trần Thị B'', N''Bạc'', ''0918877665'', 50),
    (3, N''78 Cách Mạng Tháng 8, Phường Bàn Cờ, TP.HCM'', N''Lê Văn C'', N''Chuẩn'', ''0983344556'', 10),
    (4, N''9 Phan Xích Long, Phường Phú Nhuận, TP.HCM'', N''Phạm Thu Hà'', N''Vàng'', ''0932211443'', 320),
    (5, N''23 Xô Viết Nghệ Tĩnh, Phường Bình Thạnh, TP.HCM'', N''Võ Minh Khôi'', N''Bạc'', ''0977665544'', 85),
    (6, N''6 Hoàng Hoa Thám, Phường Tân Sơn Nhất, TP.HCM'', N''Đặng Ngọc Lan'', N''Chuẩn'', ''0966778899'', 20)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212034722_AddCustomersTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212034722_AddCustomersTable', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderId] int NOT NULL IDENTITY,
        [OrderCode] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CustomerId] int NOT NULL,
        [CashierUsername] nvarchar(50) NOT NULL,
        [TotalItems] int NOT NULL,
        [FinalAmount] decimal(18,2) NOT NULL,
        [RewardPoints] int NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [Users] (
        [UserId] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE TABLE [OrderDetails] (
        [OrderDetailId] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [ProductId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
        CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Rau ăn lá hữu cơ'', [Description] = N''Cải xanh, xà lách, rau muống, cải ngọt, cải bó xôi''
    WHERE [CategoryId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Củ & Rễ sạch'', [Description] = N''Cà rốt Đà Lạt, khoai tây, củ dền, khoai lang mật''
    WHERE [CategoryId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Quả & Cà tươi'', [Description] = N''Cà chua bi, dưa leo baby, bí đỏ hồ lô, ớt chuông''
    WHERE [CategoryId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Trái cây Việt theo mùa'', [Description] = N''Cam sành, ổi lê, bơ sáp Đắk Lắk, thanh long ruột đỏ''
    WHERE [CategoryId] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Trái cây nhập khẩu'', [Description] = N''Táo Envy, nho đen không hạt, kiwi vàng, lê Hàn Quốc''
    WHERE [CategoryId] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Categories] SET [CategoryName] = N''Nấm tươi các loại'', [Description] = N''Nấm rơm, nấm đùi gà, nấm kim châm, nấm hương tươi''
    WHERE [CategoryId] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (7, N''Đậu hũ & Giá đỗ sạch'', N''Đậu hũ non hữu cơ, tàu hũ ky, giá đỗ xanh không hóa chất''),
    (8, N''Rau thơm & Gia vị tươi'', N''Hành lá, ngò rí, gừng tươi, sả cây, ớt hiểm, tỏi Lý Sơn''),
    (9, N''Rau mầm & Salad trộn'', N''Rau mầm cải ngọt, mầm hướng dương, hộp salad trộn sẵn''),
    (10, N''Ngũ cốc & Hạt dinh dưỡng'', N''Yến mạch cán dẹt, hạt chia, óc chó, hạnh nhân rang mộc''),
    (11, N''Gạo sạch & Nông sản khô'', N''Gạo ST25 hữu cơ, đậu xanh tách vỏ, mè đen, nấm mèo khô''),
    (12, N''Trứng & Thực phẩm tự nhiên'', N''Trứng gà ta thả vườn, mật ong rừng nguyên chất, dầu ép lạnh''),
    (13, N''Nước ép & Trà thảo mộc'', N''Nước ép cần tây tươi, nước ép ổi hồng, trà hoa cúc sấy lạnh''),
    (14, N''Gia vị hữu cơ & Nước chấm'', N''Nước tương lên men tự nhiên, muối hồng Himalaya, đường mía thô''),
    (15, N''Bao bì sinh học & Giỏ quà'', N''Túi phân hủy sinh học, hộp giấy kraft, giỏ quà trái cây Mộc Garden'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (7, N''123 Lê Lợi, Phường Bến Thành, TP.HCM'', N''Trần Văn Hoàng'', N''Bạc'', ''0903123456'', 120),
    (8, N''45 Điện Biên Phủ, Phường Gia Định, TP.HCM'', N''Nguyễn Thị Kim Loan'', N''Vàng'', ''0918234567'', 350),
    (9, N''102 Quang Trung, Phường Hạnh Thông, TP.HCM'', N''Phạm Hồng Nhung'', N''Bạch Kim'', ''0988456789'', 520),
    (10, N''312 Ba Tháng Hai, Phường Diên Hồng, TP.HCM'', N''Hoàng Quốc Bảo'', N''Chuẩn'', ''0944789012'', 15),
    (11, N''56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM'', N''Bùi Lan Hương'', N''Vàng'', ''0966890123'', 410),
    (12, N''18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM'', N''Ngô Thanh Vân'', N''Bạch Kim'', ''0971012345'', 650),
    (13, N''234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM'', N''Đỗ Thị Mỹ Duyên'', N''Bạc'', ''0933678901'', 210),
    (14, N''142 Phạm Thế Hiển, Phường Phú Định, TP.HCM'', N''Phan Bích Thủy'', N''Vàng'', ''0936456789'', 480)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber])
    VALUES (15, N''56 Võ Văn Tần, Phường Xuân Hòa, TP.HCM'', N''Dương Gia Huy'', N''Chuẩn'', ''0977567890'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([OrderId], [CashierUsername], [CreatedDate], [CustomerId], [FinalAmount], [OrderCode], [RewardPoints], [TotalItems])
    VALUES (1, N''cashier01'', ''2026-12-01T08:30:00.0000000'', 1, 80000.0, N''HD20261201-001'', 8, 5),
    (2, N''cashier01'', ''2026-12-01T09:15:00.0000000'', 2, 221000.0, N''HD20261201-002'', 22, 3),
    (3, N''cashier02'', ''2026-12-01T10:05:00.0000000'', 3, 56000.0, N''HD20261201-003'', 5, 5),
    (4, N''cashier02'', ''2026-12-02T08:45:00.0000000'', 4, 260000.0, N''HD20261202-001'', 26, 2),
    (5, N''cashier03'', ''2026-12-02T11:20:00.0000000'', 5, 115000.0, N''HD20261202-002'', 11, 3),
    (6, N''cashier03'', ''2026-12-03T14:10:00.0000000'', 6, 142000.0, N''HD20261203-001'', 14, 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Củ dền đỏ hữu cơ (kg)'', [StockQuantity] = 15
    WHERE [ProductId] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [StockQuantity] = 18
    WHERE [ProductId] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Cam sành Vĩnh Long (kg)''
    WHERE [ProductId] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [ProductName] = N''Bơ sáp Đắk Lắk (kg)'', [StockQuantity] = 12
    WHERE [ProductId] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [Price] = 145000.0, [ProductName] = N''Táo Envy New Zealand (kg)'', [StockQuantity] = 16
    WHERE [ProductId] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [CategoryId] = 6, [Price] = 38000.0, [ProductName] = N''Nấm rơm tươi (hộp 300g)'', [StockQuantity] = 22
    WHERE [ProductId] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [CategoryId] = 7, [ProductName] = N''Đậu hũ non hữu cơ (hộp)'', [StockQuantity] = 80
    WHERE [ProductId] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [CategoryId] = 8, [Price] = 8000.0, [ProductName] = N''Hành lá & Ngò rí sạch (bó 150g)''
    WHERE [ProductId] = 16;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [CategoryId] = 9, [Price] = 36000.0, [ProductName] = N''Hộp Salad trộn thập cẩm (300g)'', [StockQuantity] = 19
    WHERE [ProductId] = 17;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    EXEC(N'UPDATE [Products] SET [CategoryId] = 10, [Price] = 85000.0, [ProductName] = N''Hạt chia hữu cơ Úc (gói 250g)'', [StockQuantity] = 28
    WHERE [ProductId] = 18;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([UserId], [FullName], [IsActive], [PasswordHash], [Role], [Username])
    VALUES (1, N''Nguyễn Quản Trị'', CAST(1 AS bit), N''7676AAAFB027C825BD9ABAB78B234070E702752F625B752E55E55B48E607E358'', N''Admin'', N''admin''),
    (2, N''Trần Cửa Hàng Trưởng'', CAST(1 AS bit), N''324D52EA400E79AE65163F0B369E295C4993D26204C66317EE8E53F31AE003E3'', N''Admin'', N''manager01''),
    (3, N''Lê Thu Ngân 1'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier01''),
    (4, N''Phạm Thu Ngân 2'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier02''),
    (5, N''Hoàng Thu Ngân 3'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier03''),
    (6, N''Vũ Thu Ngân 4'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier04''),
    (7, N''Đỗ Thu Ngân 5'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier05''),
    (8, N''Ngô Thu Ngân 6'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier06''),
    (9, N''Bùi Thu Ngân 7'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier07''),
    (10, N''Đặng Thủ Kho 1'', CAST(1 AS bit), N''2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385'', N''Warehouse'', N''warehouse01''),
    (11, N''Trương Thủ Kho 2'', CAST(1 AS bit), N''2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385'', N''Warehouse'', N''warehouse02''),
    (12, N''Lý Kiểm Kê'', CAST(1 AS bit), N''2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385'', N''Warehouse'', N''warehouse03''),
    (13, N''Mai Thu Ngân 8'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier08''),
    (14, N''Dương Thu Ngân 9'', CAST(1 AS bit), N''015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB'', N''Cashier'', N''cashier09''),
    (15, N''Hồ Nhân Viên Nghỉ Việc'', CAST(0 AS bit), N''CF2D3705A7D1FBAC1A379E63566E40849F10EDE9771EA1FFFDD1A8680F6AB334'', N''Cashier'', N''staff_lock'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (1, 36000.0, 1, 1, 2, 18000.0),
    (2, 28000.0, 1, 4, 1, 28000.0),
    (3, 16000.0, 1, 16, 2, 8000.0),
    (4, 145000.0, 2, 13, 1, 145000.0),
    (5, 76000.0, 2, 10, 2, 38000.0),
    (6, 36000.0, 3, 3, 3, 12000.0),
    (7, 20000.0, 3, 15, 2, 10000.0),
    (9, 65000.0, 4, 12, 1, 65000.0),
    (10, 90000.0, 5, 7, 2, 45000.0),
    (11, 25000.0, 5, 2, 1, 25000.0),
    (12, 72000.0, 6, 17, 2, 36000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([OrderId], [CashierUsername], [CreatedDate], [CustomerId], [FinalAmount], [OrderCode], [RewardPoints], [TotalItems])
    VALUES (7, N''cashier04'', ''2026-12-03T16:40:00.0000000'', 7, 94000.0, N''HD20261203-002'', 9, 3),
    (8, N''cashier04'', ''2026-12-04T09:05:00.0000000'', 8, 170000.0, N''HD20261204-001'', 17, 2),
    (9, N''cashier05'', ''2026-12-04T13:30:00.0000000'', 9, 122000.0, N''HD20261204-002'', 12, 3),
    (10, N''cashier05'', ''2026-12-05T10:50:00.0000000'', 10, 114000.0, N''HD20261205-001'', 11, 4),
    (11, N''cashier06'', ''2026-12-05T17:15:00.0000000'', 11, 290000.0, N''HD20261205-002'', 29, 2),
    (12, N''cashier06'', ''2026-12-06T08:20:00.0000000'', 12, 195000.0, N''HD20261206-001'', 19, 1),
    (13, N''cashier07'', ''2026-12-06T15:00:00.0000000'', 13, 130000.0, N''HD20261206-002'', 13, 2),
    (14, N''cashier07'', ''2026-12-07T12:10:00.0000000'', 14, 114000.0, N''HD20261207-001'', 11, 3),
    (15, N''cashier01'', ''2026-12-07T18:45:00.0000000'', 15, 66000.0, N''HD20261207-002'', 6, 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalItems') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [Price], [ProductName], [StockQuantity])
    VALUES (19, N''8936001000196'', 11, 195000.0, N''Gạo ST25 hữu cơ (túi 5kg)'', 25),
    (20, N''8936001000202'', 13, 35000.0, N''Nước ép cần tây táo xanh (chai 330ml)'', 14)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'Price', N'ProductName', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (8, 195000.0, 4, 19, 1, 195000.0),
    (13, 70000.0, 6, 20, 2, 35000.0),
    (14, 64000.0, 7, 5, 2, 32000.0),
    (15, 30000.0, 7, 8, 1, 30000.0),
    (16, 170000.0, 8, 18, 2, 85000.0),
    (17, 84000.0, 9, 11, 2, 42000.0),
    (18, 38000.0, 9, 14, 1, 38000.0),
    (19, 70000.0, 10, 6, 2, 35000.0),
    (20, 44000.0, 10, 9, 2, 22000.0),
    (21, 290000.0, 11, 13, 2, 145000.0),
    (22, 195000.0, 12, 19, 1, 195000.0),
    (23, 130000.0, 13, 12, 2, 65000.0),
    (24, 114000.0, 14, 10, 3, 38000.0),
    (25, 36000.0, 15, 1, 2, 18000.0),
    (26, 30000.0, 15, 15, 3, 10000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_Barcode] ON [Products] ([Barcode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_PhoneNumber] ON [Customers] ([PhoneNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_CategoryName] ON [Categories] ([CategoryName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Orders_OrderCode] ON [Orders] ([OrderCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212040828_InitFullDatabaseWithSeedData'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212040828_InitFullDatabaseWithSeedData', N'8.0.11');
END;
GO

COMMIT;
GO



-- =============================================================================
-- BUOI 5: TAO CAC STORED PROCEDURES BAO CAO DOANH THU & TOP SAN PHAM MOC GARDEN
-- =============================================================================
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
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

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
