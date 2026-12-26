-- =============================================================================
-- Ho ten sinh vien: Phung Van Hieu | MSSV: 2124110192
-- Do an: Thiet ke va Lap trinh Phan mem Quan ly Kho hang va Ban hang da tang
-- Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenEnterpriseDb)
-- =============================================================================
IF DB_ID(N'PhungVanHieuMocGardenEnterpriseDb') IS NULL
    CREATE DATABASE [PhungVanHieuMocGardenEnterpriseDb];
GO
USE [PhungVanHieuMocGardenEnterpriseDb];
GO

CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(100) NOT NULL,
    [Description] nvarchar(255) NULL,
    [RequiredTempZone] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
);
GO


CREATE TABLE [Certificates] (
    [CertificateId] int NOT NULL IDENTITY,
    [CertificateNo] nvarchar(60) NOT NULL,
    [SourceType] nvarchar(30) NOT NULL,
    [HolderName] nvarchar(150) NOT NULL,
    [StandardName] nvarchar(50) NOT NULL,
    [CertOrganization] nvarchar(80) NOT NULL,
    [VerifyPortalUrl] nvarchar(255) NOT NULL,
    [GrowingAreaCode] nvarchar(60) NULL,
    [AreaHectares] decimal(10,2) NOT NULL,
    [AllowedProductScope] nvarchar(400) NOT NULL,
    [IssueDate] datetime2 NOT NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [CertificateImageUrl] nvarchar(255) NULL,
    CONSTRAINT [PK_Certificates] PRIMARY KEY ([CertificateId])
);
GO


CREATE TABLE [Customers] (
    [CustomerId] int NOT NULL IDENTITY,
    [CustomerName] nvarchar(100) NOT NULL,
    [PhoneNumber] varchar(15) NOT NULL,
    [Address] nvarchar(200) NULL,
    [RewardPoints] int NOT NULL,
    [MembershipRank] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO


CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Role] nvarchar(30) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);
GO


CREATE TABLE [Products] (
    [ProductId] int NOT NULL IDENTITY,
    [SkuBarcode] nvarchar(50) NOT NULL,
    [ProductName] nvarchar(150) NOT NULL,
    [CategoryId] int NOT NULL,
    [SaleMode] nvarchar(30) NOT NULL,
    [UnitName] nvarchar(30) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [DefaultSourceType] nvarchar(30) NOT NULL,
    [RequiredTempZone] nvarchar(30) NOT NULL,
    [PluCode] nvarchar(15) NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Orders] (
    [OrderId] int NOT NULL IDENTITY,
    [OrderCode] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CustomerId] int NOT NULL,
    [CashierUsername] nvarchar(50) NOT NULL,
    [TotalLines] int NOT NULL,
    [FinalAmount] decimal(18,2) NOT NULL,
    [RewardPoints] int NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE CASCADE
);
GO


CREATE TABLE [FarmingLogs] (
    [FarmingLogId] int NOT NULL IDENTITY,
    [PlotCode] nvarchar(40) NOT NULL,
    [ProductId] int NOT NULL,
    [SeedVariety] nvarchar(100) NOT NULL,
    [SowingDate] datetime2 NOT NULL,
    [LastInputUsed] nvarchar(150) NOT NULL,
    [LastApplicationDate] datetime2 NOT NULL,
    [IsolationDays] int NOT NULL,
    [RecordedByUsername] nvarchar(50) NOT NULL,
    [CareNotes] nvarchar(300) NULL,
    CONSTRAINT [PK_FarmingLogs] PRIMARY KEY ([FarmingLogId]),
    CONSTRAINT [FK_FarmingLogs_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Batches] (
    [BatchId] int NOT NULL IDENTITY,
    [BatchCode] nvarchar(50) NOT NULL,
    [ProductId] int NOT NULL,
    [SourceType] nvarchar(30) NOT NULL,
    [CertificateId] int NOT NULL,
    [FarmingLogId] int NULL,
    [ContractNo] nvarchar(60) NULL,
    [GrowingAreaCode] nvarchar(60) NULL,
    [OriginCountry] nvarchar(60) NULL,
    [CustomsDeclarationNo] nvarchar(60) NULL,
    [PhytosanitaryNo] nvarchar(60) NULL,
    [PhytosanitaryImageUrl] nvarchar(255) NULL,
    [PluCode] nvarchar(15) NULL,
    [HarvestOrImportDate] datetime2 NOT NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [InitialQty] decimal(18,3) NOT NULL,
    [Tier2Qty] decimal(18,3) NOT NULL,
    [Tier2StorageZone] nvarchar(30) NOT NULL,
    [Tier1Qty] decimal(18,3) NOT NULL,
    [SoldQty] decimal(18,3) NOT NULL,
    [DisposedQty] decimal(18,3) NOT NULL,
    [ApprovalStatus] nvarchar(30) NOT NULL,
    [QcCheckedExpiry] bit NOT NULL,
    [QcCheckedScope] bit NOT NULL,
    [QcCheckedAcreage] bit NOT NULL,
    [QcCheckedOrganization] bit NOT NULL,
    [QcReviewNotes] nvarchar(300) NULL,
    [CreatedByUsername] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ApprovedByUserId] int NULL,
    [ApprovedByUsername] nvarchar(50) NULL,
    [ApprovedByFullName] nvarchar(100) NULL,
    [ApprovedAt] datetime2 NULL,
    [DigitalStampHash] nvarchar(128) NULL,
    [RecallOrDisposalReason] nvarchar(250) NULL,
    CONSTRAINT [PK_Batches] PRIMARY KEY ([BatchId]),
    CONSTRAINT [FK_Batches_Certificates_CertificateId] FOREIGN KEY ([CertificateId]) REFERENCES [Certificates] ([CertificateId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Batches_FarmingLogs_FarmingLogId] FOREIGN KEY ([FarmingLogId]) REFERENCES [FarmingLogs] ([FarmingLogId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Batches_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [OrderDetails] (
    [OrderDetailId] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [BatchId] int NOT NULL,
    [StampCode] nvarchar(60) NULL,
    [SaleMode] nvarchar(30) NOT NULL,
    [Quantity] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [LineTotal] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
    CONSTRAINT [FK_OrderDetails_Batches_BatchId] FOREIGN KEY ([BatchId]) REFERENCES [Batches] ([BatchId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [PackageStamps] (
    [StampId] int NOT NULL IDENTITY,
    [StampCode] nvarchar(60) NOT NULL,
    [BatchId] int NOT NULL,
    [PrintedAt] datetime2 NOT NULL,
    [PrintedByUsername] nvarchar(50) NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [SoldOrderId] int NULL,
    [SoldAt] datetime2 NULL,
    [CustomerScanCount] int NOT NULL,
    [LastScannedAt] datetime2 NULL,
    CONSTRAINT [PK_PackageStamps] PRIMARY KEY ([StampId]),
    CONSTRAINT [FK_PackageStamps_Batches_BatchId] FOREIGN KEY ([BatchId]) REFERENCES [Batches] ([BatchId]) ON DELETE CASCADE
);
GO


CREATE TABLE [StockMovements] (
    [MovementId] int NOT NULL IDENTITY,
    [BatchId] int NOT NULL,
    [MovementType] nvarchar(40) NOT NULL,
    [FromLocation] nvarchar(30) NOT NULL,
    [ToLocation] nvarchar(30) NOT NULL,
    [Quantity] decimal(18,3) NOT NULL,
    [Note] nvarchar(255) NULL,
    [PerformedByUsername] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_StockMovements] PRIMARY KEY ([MovementId]),
    CONSTRAINT [FK_StockMovements_Batches_BatchId] FOREIGN KEY ([BatchId]) REFERENCES [Batches] ([BatchId]) ON DELETE CASCADE
);
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description', N'RequiredTempZone') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description], [RequiredTempZone])
VALUES (1, N'Rau ăn lá VietGAP (Tự trồng)', N'Canh tác tại Trang trại Mộc Garden, bảo quản Kho mát Tầng 2', N'Cool_VietGAP'),
(2, N'Củ quả Đà Lạt (Đối tác nội địa)', N'Thu mua HTX đối tác có mã vùng trồng & VietGAP', N'Cool_VietGAP'),
(3, N'Trái cây đặc sản Nội địa', N'Bơ sáp, cam sành, bưởi da xanh truy xuất vùng trồng', N'Cool_VietGAP'),
(4, N'Trái cây Nhập khẩu Organic & GlobalG.A.P.', N'Bảo quản bắt buộc tại Kho lạnh sâu 0-4°C Tầng 2', N'DeepCold_Import');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description', N'RequiredTempZone') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CertificateId', N'AllowedProductScope', N'AreaHectares', N'CertOrganization', N'CertificateImageUrl', N'CertificateNo', N'ExpiryDate', N'GrowingAreaCode', N'HolderName', N'IssueDate', N'SourceType', N'StandardName', N'Status', N'VerifyPortalUrl') AND [object_id] = OBJECT_ID(N'[Certificates]'))
    SET IDENTITY_INSERT [Certificates] ON;
INSERT INTO [Certificates] ([CertificateId], [AllowedProductScope], [AreaHectares], [CertOrganization], [CertificateImageUrl], [CertificateNo], [ExpiryDate], [GrowingAreaCode], [HolderName], [IssueDate], [SourceType], [StandardName], [Status], [VerifyPortalUrl])
VALUES (1, N'Cải xanh hữu cơ Mộc Garden, Xà lách Thủy tinh Mộc Garden, Rau muống, Cải bó xôi', 4.5, N'TQC CGLOBAL', N'/uploads/certificates/cert-mocgarden-vietgap.svg', N'VietGAP-TT-TQC-2026-0188', '2028-06-01T00:00:00.0000000', N'VN-79-CUCHI-MG01', N'Trang trại Hữu cơ Mộc Garden - Nông trường Củ Chi', '2025-06-01T00:00:00.0000000', N'SelfGrown_VietGAP', N'VietGAP', N'Active', N'https://tqc.vn/tra-cuu-chung-nhan'),
(2, N'Cà chua bi giống Nhật (HTX Đà Lạt), Khoai lang mật Đà Lạt (Bán cân), Bơ sáp 034 Đắk Lắk (Bán cân)', 12.0, N'Vinacontrol', N'/uploads/certificates/cert-dalat-partner-vietgap.svg', N'VietGAP-TT-VNC-2026-4092', '2027-12-31T00:00:00.0000000', N'VN-68-DALAT-DL09', N'HTX Nông nghiệp Công nghệ cao Đà Lạt Xanh', '2025-03-15T00:00:00.0000000', N'Domestic_Partner', N'VietGAP', N'Active', N'https://www.vinacontrol.com.vn/'),
(3, N'Táo Envy Organic New Zealand (Bán cân), Kiwi Vàng Zespri New Zealand (Hộp 1kg), Nho Mẫu Đơn Organic Hàn Quốc', 48.0, N'GlobalG.A.P. / BioGro NZ', N'/uploads/certificates/cert-globalgap-import.svg', N'GGN-4059883192004-USDA', '2027-10-30T00:00:00.0000000', N'NZ-HB-ORCHARD-08', N'Hawke''s Bay Organic Orchards Ltd. (New Zealand)', '2025-01-10T00:00:00.0000000', N'Imported_Official', N'GlobalG.A.P. & USDA Organic', N'Active', N'https://database.globalgap.org/'),
(4, N'Cà chua bi giống Nhật (HTX Đà Lạt)', 2.1, N'Quacert', N'/uploads/certificates/cert-dalat-partner-vietgap.svg', N'VietGAP-QC-EXPIRED-2024-99', '2025-01-01T00:00:00.0000000', N'VN-75-BIENHOA-03', N'Nông trại Liên Kết Cũ (Đã hết hạn giấy phép - Dùng test khóa tự động)', '2023-01-01T00:00:00.0000000', N'Domestic_Partner', N'VietGAP', N'Expired', N'https://quacert.gov.vn/');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CertificateId', N'AllowedProductScope', N'AreaHectares', N'CertOrganization', N'CertificateImageUrl', N'CertificateNo', N'ExpiryDate', N'GrowingAreaCode', N'HolderName', N'IssueDate', N'SourceType', N'StandardName', N'Status', N'VerifyPortalUrl') AND [object_id] = OBJECT_ID(N'[Certificates]'))
    SET IDENTITY_INSERT [Certificates] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
    SET IDENTITY_INSERT [Customers] ON;
INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
VALUES (1, N'12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM', N'Nguyễn Minh Anh', N'Vàng', '0901122334', 180),
(2, N'45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM', N'Trần Thu Thảo', N'Bạc', '0918877665', 95),
(3, N'102 Quang Trung, Phường Hạnh Thông, TP.HCM', N'Phạm Hồng Nhung', N'Bạch Kim', '0988456789', 540),
(15, N'Quầy bán lẻ Tầng 1 - Mộc Garden', N'Khách vãng lai Mộc Garden', N'Chuẩn', '0900000000', 0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
    SET IDENTITY_INSERT [Customers] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [FullName], [IsActive], [PasswordHash], [Role], [Username])
VALUES (1, N'Phùng Văn Hiếu (Quản trị Hệ thống)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Admin', N'admin'),
(2, N'Nguyễn Kỹ Thuật (Trang trại Củ Chi)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'FarmStaff', N'farm01'),
(3, N'Trần Minh Nông (Nhà kính Đà Lạt)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'FarmStaff', N'farm02'),
(4, N'Lê Thanh Kiểm (Trưởng bộ phận QC - Giữ dấu mộc)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'QC', N'qc01'),
(5, N'Phạm Bảo Châu (Chuyên viên Thẩm định QC)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'QC', N'qc02'),
(6, N'Đặng Thủ Kho (Quản lý Kho Tầng 2 & Tầng 1)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Warehouse', N'warehouse01'),
(7, N'Võ Quốc Tuấn (Thủ kho Lạnh sâu Tầng 2)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Warehouse', N'warehouse02'),
(8, N'Hoàng Thu Ngân (Quầy POS Tầng 1 - Ca sáng)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Cashier', N'cashier01'),
(9, N'Bùi Ngọc Ánh (Quầy POS Tầng 1 - Ca chiều)', CAST(1 AS bit), N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Cashier', N'cashier02');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalLines') AND [object_id] = OBJECT_ID(N'[Orders]'))
    SET IDENTITY_INSERT [Orders] ON;
INSERT INTO [Orders] ([OrderId], [CashierUsername], [CreatedDate], [CustomerId], [FinalAmount], [OrderCode], [RewardPoints], [TotalLines])
VALUES (1, N'cashier01', '2026-12-24T17:20:00.0000000', 1, 291500.0, N'HD-MG-20261224-001', 29, 3);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CashierUsername', N'CreatedDate', N'CustomerId', N'FinalAmount', N'OrderCode', N'RewardPoints', N'TotalLines') AND [object_id] = OBJECT_ID(N'[Orders]'))
    SET IDENTITY_INSERT [Orders] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'CategoryId', N'DefaultSourceType', N'PluCode', N'Price', N'ProductName', N'RequiredTempZone', N'SaleMode', N'SkuBarcode', N'UnitName') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([ProductId], [CategoryId], [DefaultSourceType], [PluCode], [Price], [ProductName], [RequiredTempZone], [SaleMode], [SkuBarcode], [UnitName])
VALUES (1, 1, N'SelfGrown_VietGAP', NULL, 22000.0, N'Cải xanh hữu cơ Mộc Garden', N'Cool_VietGAP', N'PrePacked', N'8936001000011', N'Khay 500g'),
(2, 1, N'SelfGrown_VietGAP', NULL, 28000.0, N'Xà lách Thủy tinh Mộc Garden', N'Cool_VietGAP', N'PrePacked', N'8936001000028', N'Khay 400g'),
(3, 2, N'Domestic_Partner', NULL, 45000.0, N'Cà chua bi giống Nhật (HTX Đà Lạt)', N'Cool_VietGAP', N'PrePacked', N'8936001000073', N'Hộp 500g'),
(4, 2, N'Domestic_Partner', NULL, 38000.0, N'Khoai lang mật Đà Lạt (Bán cân)', N'Cool_VietGAP', N'BulkByWeight', N'8936001000042', N'Kg'),
(5, 3, N'Domestic_Partner', NULL, 68000.0, N'Bơ sáp 034 Đắk Lắk (Bán cân)', N'Cool_VietGAP', N'BulkByWeight', N'8936001000127', N'Kg'),
(6, 4, N'Imported_Official', N'93616', 165000.0, N'Táo Envy Organic New Zealand (Bán cân)', N'DeepCold_Import', N'BulkByWeight', N'9421001009361', N'Kg'),
(7, 4, N'Imported_Official', N'4030', 185000.0, N'Kiwi Vàng Zespri New Zealand (Hộp 1kg)', N'DeepCold_Import', N'PrePacked', N'9421001004030', N'Hộp 1kg'),
(8, 4, N'Imported_Official', N'94022', 240000.0, N'Nho Mẫu Đơn Organic Hàn Quốc', N'DeepCold_Import', N'PrePacked', N'8801001009401', N'Hộp 600g');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'CategoryId', N'DefaultSourceType', N'PluCode', N'Price', N'ProductName', N'RequiredTempZone', N'SaleMode', N'SkuBarcode', N'UnitName') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BatchId', N'ApprovalStatus', N'ApprovedAt', N'ApprovedByFullName', N'ApprovedByUserId', N'ApprovedByUsername', N'BatchCode', N'CertificateId', N'ContractNo', N'CreatedAt', N'CreatedByUsername', N'CustomsDeclarationNo', N'DigitalStampHash', N'DisposedQty', N'ExpiryDate', N'FarmingLogId', N'GrowingAreaCode', N'HarvestOrImportDate', N'InitialQty', N'OriginCountry', N'PhytosanitaryImageUrl', N'PhytosanitaryNo', N'PluCode', N'ProductId', N'QcCheckedAcreage', N'QcCheckedExpiry', N'QcCheckedOrganization', N'QcCheckedScope', N'QcReviewNotes', N'RecallOrDisposalReason', N'SoldQty', N'SourceType', N'Tier1Qty', N'Tier2Qty', N'Tier2StorageZone') AND [object_id] = OBJECT_ID(N'[Batches]'))
    SET IDENTITY_INSERT [Batches] ON;
INSERT INTO [Batches] ([BatchId], [ApprovalStatus], [ApprovedAt], [ApprovedByFullName], [ApprovedByUserId], [ApprovedByUsername], [BatchCode], [CertificateId], [ContractNo], [CreatedAt], [CreatedByUsername], [CustomsDeclarationNo], [DigitalStampHash], [DisposedQty], [ExpiryDate], [FarmingLogId], [GrowingAreaCode], [HarvestOrImportDate], [InitialQty], [OriginCountry], [PhytosanitaryImageUrl], [PhytosanitaryNo], [PluCode], [ProductId], [QcCheckedAcreage], [QcCheckedExpiry], [QcCheckedOrganization], [QcCheckedScope], [QcReviewNotes], [RecallOrDisposalReason], [SoldQty], [SourceType], [Tier1Qty], [Tier2Qty], [Tier2StorageZone])
VALUES (3, N'Approved', '2026-12-22T14:15:00.0000000', N'Lê Thanh Kiểm (Trưởng bộ phận QC)', 4, N'qc01', N'LOT-ND-202612-01', 2, N'HD-DLX-2026/128', '2026-12-22T13:00:00.0000000', N'warehouse01', NULL, N'MGSIG-B108E79A511B2F6913A0DA11EE055DE7', 0.0, '2027-01-05T00:00:00.0000000', NULL, N'VN-68-DALAT-DL09', '2026-12-22T00:00:00.0000000', 40.0, NULL, NULL, NULL, NULL, 3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'Hợp đồng HTX Đà Lạt Xanh hợp lệ, chứng nhận Vinacontrol khớp phạm vi Cà chua bi.', NULL, 0.0, N'Domestic_Partner', 20.0, 20.0, N'Cool_VietGAP'),
(4, N'Approved', '2026-12-20T10:00:00.0000000', N'Lê Thanh Kiểm (Trưởng bộ phận QC)', 4, N'qc01', N'LOT-NK-202612-01', 3, NULL, '2026-12-20T09:00:00.0000000', N'warehouse02', N'TK-105889234110/NK', N'MGSIG-F7CF522E424CC015EA6F8E24FD48CD39', 0.0, '2027-02-15T00:00:00.0000000', NULL, NULL, '2026-12-20T00:00:00.0000000', 80.0, N'New Zealand', N'/uploads/certificates/cert-phyto-import.svg', N'PHYTO-NZ-2026-77812', N'93616', 6, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'Đủ tờ khai hải quan, giấy kiểm dịch thực vật New Zealand, mã PLU đầu 9 (Organic), lưu Kho lạnh sâu 2°C.', NULL, 1.5, N'Imported_Official', 28.5, 50.0, N'DeepCold_Import'),
(6, N'Recalled', '2026-12-10T08:00:00.0000000', N'Lê Thanh Kiểm (Trưởng bộ phận QC)', 4, N'qc01', N'LOT-ND-OLD-EXPIRED', 2, N'HD-DLX-2026/099', '2026-12-10T07:30:00.0000000', N'warehouse01', NULL, N'MGSIG-369A350C0BD8B0B9FBF10D175F045BAA', 5.0, '2026-12-20T00:00:00.0000000', NULL, N'VN-68-DALAT-DL09', '2026-12-10T00:00:00.0000000', 15.0, NULL, NULL, NULL, NULL, 3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, N'Lô hàng đã quá hạn sử dụng ngày 20/12/2026 - Đã xuất hủy 5 hộp tồn cuối và khóa mã QR.', 10.0, N'Domestic_Partner', 0.0, 0.0, N'Cool_VietGAP');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BatchId', N'ApprovalStatus', N'ApprovedAt', N'ApprovedByFullName', N'ApprovedByUserId', N'ApprovedByUsername', N'BatchCode', N'CertificateId', N'ContractNo', N'CreatedAt', N'CreatedByUsername', N'CustomsDeclarationNo', N'DigitalStampHash', N'DisposedQty', N'ExpiryDate', N'FarmingLogId', N'GrowingAreaCode', N'HarvestOrImportDate', N'InitialQty', N'OriginCountry', N'PhytosanitaryImageUrl', N'PhytosanitaryNo', N'PluCode', N'ProductId', N'QcCheckedAcreage', N'QcCheckedExpiry', N'QcCheckedOrganization', N'QcCheckedScope', N'QcReviewNotes', N'RecallOrDisposalReason', N'SoldQty', N'SourceType', N'Tier1Qty', N'Tier2Qty', N'Tier2StorageZone') AND [object_id] = OBJECT_ID(N'[Batches]'))
    SET IDENTITY_INSERT [Batches] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FarmingLogId', N'CareNotes', N'IsolationDays', N'LastApplicationDate', N'LastInputUsed', N'PlotCode', N'ProductId', N'RecordedByUsername', N'SeedVariety', N'SowingDate') AND [object_id] = OBJECT_ID(N'[FarmingLogs]'))
    SET IDENTITY_INSERT [FarmingLogs] ON;
INSERT INTO [FarmingLogs] ([FarmingLogId], [CareNotes], [IsolationDays], [LastApplicationDate], [LastInputUsed], [PlotCode], [ProductId], [RecordedByUsername], [SeedVariety], [SowingDate])
VALUES (1, N'Tưới nhỏ giọt nước giếng lọc, không sâu bệnh, đủ tiêu chuẩn cắt gốc.', 7, '2026-12-12T00:00:00.0000000', N'Phân trùn quế hữu cơ & Chế phẩm vi sinh Trichoderma', N'LUONG-A01', 1, N'farm01', N'Giống Cải xanh mỡ F1 Điền Trang', '2026-11-20T00:00:00.0000000'),
(2, N'Trồng thủy canh hồi lưu trong nhà màng, lá giòn ngọt.', 7, '2026-12-14T00:00:00.0000000', N'Dịch đạm cá hữu cơ vi sinh', N'NHAKINH-B02', 2, N'farm02', N'Xà lách Thủy tinh Rijk Zwaan (Hà Lan)', '2026-11-18T00:00:00.0000000'),
(3, N'Vừa phun thảo mộc sinh học ngày 24/12, đang trong thời gian cách ly 10 ngày.', 10, '2026-12-24T00:00:00.0000000', N'Chế phẩm thảo mộc tỏi ớt sinh học phòng rầy', N'LUONG-C05-CACHLY', 1, N'farm01', N'Cải xanh hữu cơ lứa mới', '2026-12-05T00:00:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FarmingLogId', N'CareNotes', N'IsolationDays', N'LastApplicationDate', N'LastInputUsed', N'PlotCode', N'ProductId', N'RecordedByUsername', N'SeedVariety', N'SowingDate') AND [object_id] = OBJECT_ID(N'[FarmingLogs]'))
    SET IDENTITY_INSERT [FarmingLogs] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BatchId', N'ApprovalStatus', N'ApprovedAt', N'ApprovedByFullName', N'ApprovedByUserId', N'ApprovedByUsername', N'BatchCode', N'CertificateId', N'ContractNo', N'CreatedAt', N'CreatedByUsername', N'CustomsDeclarationNo', N'DigitalStampHash', N'DisposedQty', N'ExpiryDate', N'FarmingLogId', N'GrowingAreaCode', N'HarvestOrImportDate', N'InitialQty', N'OriginCountry', N'PhytosanitaryImageUrl', N'PhytosanitaryNo', N'PluCode', N'ProductId', N'QcCheckedAcreage', N'QcCheckedExpiry', N'QcCheckedOrganization', N'QcCheckedScope', N'QcReviewNotes', N'RecallOrDisposalReason', N'SoldQty', N'SourceType', N'Tier1Qty', N'Tier2Qty', N'Tier2StorageZone') AND [object_id] = OBJECT_ID(N'[Batches]'))
    SET IDENTITY_INSERT [Batches] ON;
INSERT INTO [Batches] ([BatchId], [ApprovalStatus], [ApprovedAt], [ApprovedByFullName], [ApprovedByUserId], [ApprovedByUsername], [BatchCode], [CertificateId], [ContractNo], [CreatedAt], [CreatedByUsername], [CustomsDeclarationNo], [DigitalStampHash], [DisposedQty], [ExpiryDate], [FarmingLogId], [GrowingAreaCode], [HarvestOrImportDate], [InitialQty], [OriginCountry], [PhytosanitaryImageUrl], [PhytosanitaryNo], [PluCode], [ProductId], [QcCheckedAcreage], [QcCheckedExpiry], [QcCheckedOrganization], [QcCheckedScope], [QcReviewNotes], [RecallOrDisposalReason], [SoldQty], [SourceType], [Tier1Qty], [Tier2Qty], [Tier2StorageZone])
VALUES (1, N'Approved', '2026-12-23T08:30:00.0000000', N'Lê Thanh Kiểm (Trưởng bộ phận QC)', 4, N'qc01', N'LOT-VG-202612-01', 1, NULL, '2026-12-23T07:15:00.0000000', N'farm01', NULL, N'MGSIG-E4D15B760B3462D59592DB002CA42843', 0.0, '2026-12-30T00:00:00.0000000', 1, N'VN-79-CUCHI-MG01', '2026-12-23T00:00:00.0000000', 30.0, NULL, NULL, NULL, NULL, 1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'Đã đối chiếu sổ canh tác LUONG-A01 (đủ 7 ngày cách ly) và chứng nhận TQC còn hiệu lực.', NULL, 2.0, N'SelfGrown_VietGAP', 18.0, 10.0, N'Cool_VietGAP'),
(2, N'Approved', '2026-12-24T09:00:00.0000000', N'Lê Thanh Kiểm (Trưởng bộ phận QC)', 4, N'qc01', N'LOT-VG-202612-02', 1, NULL, '2026-12-24T08:00:00.0000000', N'farm01', NULL, N'MGSIG-95842102C97B28BDF77EB3A431E4352F', 0.0, '2027-01-04T00:00:00.0000000', 1, N'VN-79-CUCHI-MG01', '2026-12-24T00:00:00.0000000', 25.0, NULL, NULL, NULL, NULL, 1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'Đạt chuẩn VietGAP TQC, lưu kho mát Tầng 2 chờ xuất FEFO sau LOT-VG-202612-01.', NULL, 0.0, N'SelfGrown_VietGAP', 0.0, 25.0, N'Cool_VietGAP'),
(5, N'Pending_QC', NULL, NULL, NULL, NULL, N'LOT-VG-202612-03', 1, NULL, '2026-12-25T16:00:00.0000000', N'farm02', NULL, NULL, 0.0, '2027-01-03T00:00:00.0000000', 2, N'VN-79-CUCHI-MG01', '2026-12-25T00:00:00.0000000', 35.0, NULL, NULL, NULL, NULL, 2, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), NULL, NULL, 0.0, N'SelfGrown_VietGAP', 0.0, 0.0, N'Cool_VietGAP');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BatchId', N'ApprovalStatus', N'ApprovedAt', N'ApprovedByFullName', N'ApprovedByUserId', N'ApprovedByUsername', N'BatchCode', N'CertificateId', N'ContractNo', N'CreatedAt', N'CreatedByUsername', N'CustomsDeclarationNo', N'DigitalStampHash', N'DisposedQty', N'ExpiryDate', N'FarmingLogId', N'GrowingAreaCode', N'HarvestOrImportDate', N'InitialQty', N'OriginCountry', N'PhytosanitaryImageUrl', N'PhytosanitaryNo', N'PluCode', N'ProductId', N'QcCheckedAcreage', N'QcCheckedExpiry', N'QcCheckedOrganization', N'QcCheckedScope', N'QcReviewNotes', N'RecallOrDisposalReason', N'SoldQty', N'SourceType', N'Tier1Qty', N'Tier2Qty', N'Tier2StorageZone') AND [object_id] = OBJECT_ID(N'[Batches]'))
    SET IDENTITY_INSERT [Batches] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'BatchId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'SaleMode', N'StampCode', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
    SET IDENTITY_INSERT [OrderDetails] ON;
INSERT INTO [OrderDetails] ([OrderDetailId], [BatchId], [LineTotal], [OrderId], [ProductId], [Quantity], [SaleMode], [StampCode], [UnitPrice])
VALUES (3, 4, 247500.0, 1, 6, 1.5, N'BulkByWeight', NULL, 165000.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'BatchId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'SaleMode', N'StampCode', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
    SET IDENTITY_INSERT [OrderDetails] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StampId', N'BatchId', N'CustomerScanCount', N'LastScannedAt', N'PrintedAt', N'PrintedByUsername', N'SoldAt', N'SoldOrderId', N'StampCode', N'Status') AND [object_id] = OBJECT_ID(N'[PackageStamps]'))
    SET IDENTITY_INSERT [PackageStamps] ON;
INSERT INTO [PackageStamps] ([StampId], [BatchId], [CustomerScanCount], [LastScannedAt], [PrintedAt], [PrintedByUsername], [SoldAt], [SoldOrderId], [StampCode], [Status])
VALUES (6, 3, 0, NULL, '2026-12-22T15:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-ND01-0001', N'OnShelf_Tier1'),
(7, 3, 0, NULL, '2026-12-22T15:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-ND01-0002', N'OnShelf_Tier1'),
(8, 6, 0, NULL, '2026-12-10T09:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-OLD-EXP01', N'Recalled_Or_Disposed');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StampId', N'BatchId', N'CustomerScanCount', N'LastScannedAt', N'PrintedAt', N'PrintedByUsername', N'SoldAt', N'SoldOrderId', N'StampCode', N'Status') AND [object_id] = OBJECT_ID(N'[PackageStamps]'))
    SET IDENTITY_INSERT [PackageStamps] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MovementId', N'BatchId', N'CreatedAt', N'FromLocation', N'MovementType', N'Note', N'PerformedByUsername', N'Quantity', N'ToLocation') AND [object_id] = OBJECT_ID(N'[StockMovements]'))
    SET IDENTITY_INSERT [StockMovements] ON;
INSERT INTO [StockMovements] ([MovementId], [BatchId], [CreatedAt], [FromLocation], [MovementType], [Note], [PerformedByUsername], [Quantity], [ToLocation])
VALUES (3, 4, '2026-12-20T10:00:00.0000000', N'Import_Port', N'QC_Approved', N'Nhập Táo Envy Organic vào Kho lạnh sâu 2°C Tầng 2', N'qc01', 80.0, N'Tier2_DeepCold_Import'),
(4, 4, '2026-12-21T08:00:00.0000000', N'Tier2_DeepCold_Import', N'Transfer_Tier2_To_Tier1_FEFO', N'Đưa ra tủ mát trưng bày hàng cân Tầng 1', N'warehouse02', 30.0, N'Tier1_RetailShelf'),
(5, 6, '2026-12-21T07:30:00.0000000', N'Tier1_RetailShelf', N'Disposal_Expired', N'Xuất hủy 5 hộp cà chua quá hạn ngày 20/12 & khóa mã QR', N'warehouse01', 5.0, N'Disposed_Waste');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MovementId', N'BatchId', N'CreatedAt', N'FromLocation', N'MovementType', N'Note', N'PerformedByUsername', N'Quantity', N'ToLocation') AND [object_id] = OBJECT_ID(N'[StockMovements]'))
    SET IDENTITY_INSERT [StockMovements] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'BatchId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'SaleMode', N'StampCode', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
    SET IDENTITY_INSERT [OrderDetails] ON;
INSERT INTO [OrderDetails] ([OrderDetailId], [BatchId], [LineTotal], [OrderId], [ProductId], [Quantity], [SaleMode], [StampCode], [UnitPrice])
VALUES (1, 1, 22000.0, 1, 1, 1.0, N'PrePacked', N'MG-VG01-0001', 22000.0),
(2, 1, 22000.0, 1, 1, 1.0, N'PrePacked', N'MG-VG01-0002', 22000.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'BatchId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'SaleMode', N'StampCode', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
    SET IDENTITY_INSERT [OrderDetails] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StampId', N'BatchId', N'CustomerScanCount', N'LastScannedAt', N'PrintedAt', N'PrintedByUsername', N'SoldAt', N'SoldOrderId', N'StampCode', N'Status') AND [object_id] = OBJECT_ID(N'[PackageStamps]'))
    SET IDENTITY_INSERT [PackageStamps] ON;
INSERT INTO [PackageStamps] ([StampId], [BatchId], [CustomerScanCount], [LastScannedAt], [PrintedAt], [PrintedByUsername], [SoldAt], [SoldOrderId], [StampCode], [Status])
VALUES (1, 1, 2, NULL, '2026-12-23T09:00:00.0000000', N'warehouse01', '2026-12-24T17:20:00.0000000', 1, N'MG-VG01-0001', N'Sold'),
(2, 1, 1, NULL, '2026-12-23T09:00:00.0000000', N'warehouse01', '2026-12-24T17:20:00.0000000', 1, N'MG-VG01-0002', N'Sold'),
(3, 1, 0, NULL, '2026-12-23T09:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-VG01-0003', N'OnShelf_Tier1'),
(4, 1, 0, NULL, '2026-12-23T09:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-VG01-0004', N'OnShelf_Tier1'),
(5, 1, 0, NULL, '2026-12-23T09:00:00.0000000', N'warehouse01', NULL, NULL, N'MG-VG01-0005', N'OnShelf_Tier1');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StampId', N'BatchId', N'CustomerScanCount', N'LastScannedAt', N'PrintedAt', N'PrintedByUsername', N'SoldAt', N'SoldOrderId', N'StampCode', N'Status') AND [object_id] = OBJECT_ID(N'[PackageStamps]'))
    SET IDENTITY_INSERT [PackageStamps] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MovementId', N'BatchId', N'CreatedAt', N'FromLocation', N'MovementType', N'Note', N'PerformedByUsername', N'Quantity', N'ToLocation') AND [object_id] = OBJECT_ID(N'[StockMovements]'))
    SET IDENTITY_INSERT [StockMovements] ON;
INSERT INTO [StockMovements] ([MovementId], [BatchId], [CreatedAt], [FromLocation], [MovementType], [Note], [PerformedByUsername], [Quantity], [ToLocation])
VALUES (1, 1, '2026-12-23T08:30:00.0000000', N'Farm_CuChi', N'QC_Approved', N'QC Lê Thanh Kiểm đóng dấu mộc số & nhập Kho mát Tầng 2', N'qc01', 30.0, N'Tier2_Cool_VietGAP'),
(2, 1, '2026-12-23T09:10:00.0000000', N'Tier2_Cool_VietGAP', N'Transfer_Tier2_To_Tier1_FEFO', N'Xuất FEFO xuống kệ bán lẻ Tầng 1', N'warehouse01', 20.0, N'Tier1_RetailShelf');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MovementId', N'BatchId', N'CreatedAt', N'FromLocation', N'MovementType', N'Note', N'PerformedByUsername', N'Quantity', N'ToLocation') AND [object_id] = OBJECT_ID(N'[StockMovements]'))
    SET IDENTITY_INSERT [StockMovements] OFF;
GO


CREATE UNIQUE INDEX [IX_Batches_BatchCode] ON [Batches] ([BatchCode]);
GO


CREATE INDEX [IX_Batches_CertificateId] ON [Batches] ([CertificateId]);
GO


CREATE INDEX [IX_Batches_FarmingLogId] ON [Batches] ([FarmingLogId]);
GO


CREATE INDEX [IX_Batches_ProductId] ON [Batches] ([ProductId]);
GO


CREATE UNIQUE INDEX [IX_Certificates_CertificateNo] ON [Certificates] ([CertificateNo]);
GO


CREATE UNIQUE INDEX [IX_Customers_PhoneNumber] ON [Customers] ([PhoneNumber]);
GO


CREATE INDEX [IX_FarmingLogs_ProductId] ON [FarmingLogs] ([ProductId]);
GO


CREATE INDEX [IX_OrderDetails_BatchId] ON [OrderDetails] ([BatchId]);
GO


CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
GO


CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
GO


CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
GO


CREATE UNIQUE INDEX [IX_Orders_OrderCode] ON [Orders] ([OrderCode]);
GO


CREATE INDEX [IX_PackageStamps_BatchId] ON [PackageStamps] ([BatchId]);
GO


CREATE UNIQUE INDEX [IX_PackageStamps_StampCode] ON [PackageStamps] ([StampCode]);
GO


CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO


CREATE UNIQUE INDEX [IX_Products_SkuBarcode] ON [Products] ([SkuBarcode]);
GO


CREATE INDEX [IX_StockMovements_BatchId] ON [StockMovements] ([BatchId]);
GO


CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
GO



-- =============================================================================
-- BUOI 5: STORED PROCEDURES BAO CAO DOANH THU CA BAN & TOP 5 SAN PHAM MOC GARDEN
-- =============================================================================
CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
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

CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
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

CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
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
