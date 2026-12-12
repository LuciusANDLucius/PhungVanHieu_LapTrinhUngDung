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


