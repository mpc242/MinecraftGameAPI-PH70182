-- =====================================================================================
-- HỌC VIỆN FPT POLYTECHNIC
-- MÔN HỌC: LẬP TRÌNH BACK-END GAME (GAM106)
-- BÀI TẬP: ASSIGNMENT - GIAI ĐOẠN 1
-- YÊU CẦU: Y2 - CÀI ĐẶT CSDL VỚI HỆ QUẢN TRỊ CSDL SQL SERVER
-- TÊN DỰ ÁN: MINECRAFT BACK-END GAME DATABASE (MinecraftGameDB)
-- SINH VIÊN THỰC HIỆN: NGUYỄN VĂN A - MSSV: PS12345
-- =====================================================================================

USE master;
GO

-- 1. TẠO CƠ SỞ DỮ LIỆU
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'MinecraftGameDB')
BEGIN
    ALTER DATABASE MinecraftGameDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MinecraftGameDB;
END
GO

CREATE DATABASE MinecraftGameDB;
GO

USE MinecraftGameDB;
GO

-- =====================================================================================
-- 2. TẠO CÁC BẢNG DỮ LIỆU VỚI CÁC RÀNG BUỘC (PK, FK, UNIQUE, CHECK, DEFAULT)
-- =====================================================================================

-- Bảng 1: Chế độ chơi (GameModes)
-- 'Sinh tồn', 'Sáng tạo', 'Phiêu lưu', 'Khán giả', 'Cực khó'
CREATE TABLE GameModes (
    GameModeId INT IDENTITY(1,1) CONSTRAINT PK_GameModes PRIMARY KEY,
    ModeName NVARCHAR(50) NOT NULL CONSTRAINT UQ_GameModes_ModeName UNIQUE,
    Description NVARCHAR(255) NULL
);
GO

-- Bảng 2: Thế giới trong game (Worlds)
-- Một chế độ chơi có thể có nhiều World khác nhau
CREATE TABLE Worlds (
    WorldId INT IDENTITY(1,1) CONSTRAINT PK_Worlds PRIMARY KEY,
    WorldName NVARCHAR(100) NOT NULL,
    GameModeId INT NOT NULL,
    Seed NVARCHAR(50) NOT NULL DEFAULT '0',
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Worlds_GameModes FOREIGN KEY (GameModeId) 
        REFERENCES GameModes(GameModeId) ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- Bảng 3: Người chơi / Tài khoản nhân vật (Players)
-- Lưu email, mật khẩu, tên nhân vật, điểm exp tích lũy, thanh máu, thanh đói
CREATE TABLE Players (
    PlayerId INT IDENTITY(1,1) CONSTRAINT PK_Players PRIMARY KEY,
    Email NVARCHAR(100) NOT NULL CONSTRAINT UQ_Players_Email UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    PlayerName NVARCHAR(100) NOT NULL,
    Health INT NOT NULL DEFAULT 20 CONSTRAINT CK_Players_Health CHECK (Health >= 0 AND Health <= 20),
    Hunger INT NOT NULL DEFAULT 20 CONSTRAINT CK_Players_Hunger CHECK (Hunger >= 0 AND Hunger <= 20),
    ExpPoints INT NOT NULL DEFAULT 0 CONSTRAINT CK_Players_ExpPoints CHECK (ExpPoints >= 0),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active' CONSTRAINT CK_Players_Status CHECK (Status IN ('Active', 'Banned', 'Inactive'))
);
GO

-- Bảng 4: Người chơi tham gia Thế giới (PlayerWorlds) - Bảng kết nối n-n
CREATE TABLE PlayerWorlds (
    PlayerWorldId INT IDENTITY(1,1) CONSTRAINT PK_PlayerWorlds PRIMARY KEY,
    PlayerId INT NOT NULL,
    WorldId INT NOT NULL,
    JoinedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastPlayed DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_PlayerWorlds_Players FOREIGN KEY (PlayerId) 
        REFERENCES Players(PlayerId) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_PlayerWorlds_Worlds FOREIGN KEY (WorldId) 
        REFERENCES Worlds(WorldId) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT UQ_PlayerWorlds UNIQUE (PlayerId, WorldId)
);
GO

-- Bảng 5: Tài nguyên trong game (Resources)
-- Các loại tài nguyên: gỗ, đá, quặng sắt, quặng vàng, quặng kim cương,...
CREATE TABLE Resources (
    ResourceId INT IDENTITY(1,1) CONSTRAINT PK_Resources PRIMARY KEY,
    ResourceName NVARCHAR(100) NOT NULL,
    ResourceType NVARCHAR(50) NOT NULL CONSTRAINT CK_Resources_Type CHECK (ResourceType IN (N'Gỗ', N'Đá', N'Quặng', N'Nông sản', N'Khác')),
    Rarity NVARCHAR(50) NOT NULL DEFAULT N'Phổ biến' CONSTRAINT CK_Resources_Rarity CHECK (Rarity IN (N'Phổ biến', N'Hiếm', N'Rất hiếm', N'Huyền thoại')),
    StackSize INT NOT NULL DEFAULT 64 CONSTRAINT CK_Resources_StackSize CHECK (StackSize > 0 AND StackSize <= 64),
    Description NVARCHAR(255) NULL
);
GO

-- Bảng 6: Phân loại vật phẩm / Phương tiện (ItemTypes)
-- 'Vũ khí', 'Trang phục', 'Công cụ', 'Vật phẩm đặc biệt', 'Phương tiện'
CREATE TABLE ItemTypes (
    ItemTypeId INT IDENTITY(1,1) CONSTRAINT PK_ItemTypes PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL CONSTRAINT UQ_ItemTypes_TypeName UNIQUE,
    Description NVARCHAR(255) NULL
);
GO

-- Bảng 7: Cửa hàng vật phẩm & Phương tiện (Items)
-- Giá trị quy đổi bằng exp (ExpCost), hình ảnh, phiên bản
CREATE TABLE Items (
    ItemId INT IDENTITY(1,1) CONSTRAINT PK_Items PRIMARY KEY,
    ItemName NVARCHAR(150) NOT NULL,
    ItemTypeId INT NOT NULL,
    Version NVARCHAR(50) NOT NULL DEFAULT 'v1.0',
    ImageUrl NVARCHAR(255) NULL,
    ExpCost INT NOT NULL CONSTRAINT CK_Items_ExpCost CHECK (ExpCost >= 0),
    Description NVARCHAR(255) NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Items_ItemTypes FOREIGN KEY (ItemTypeId) 
        REFERENCES ItemTypes(ItemTypeId) ON UPDATE CASCADE
);
GO

-- Bảng 8: Nhiệm vụ & Quái vật (Quests)
-- Mỗi khi hoàn thành nhận được exp và 1 item phần thưởng
CREATE TABLE Quests (
    QuestId INT IDENTITY(1,1) CONSTRAINT PK_Quests PRIMARY KEY,
    QuestName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(255) NULL,
    ExpReward INT NOT NULL DEFAULT 0 CONSTRAINT CK_Quests_ExpReward CHECK (ExpReward >= 0),
    RewardItemId INT NULL,
    CONSTRAINT FK_Quests_Items FOREIGN KEY (RewardItemId) 
        REFERENCES Items(ItemId) ON DELETE SET NULL ON UPDATE CASCADE
);
GO

-- Bảng 9: Lịch sử hoàn thành nhiệm vụ của người chơi (PlayerQuests)
CREATE TABLE PlayerQuests (
    PlayerQuestId INT IDENTITY(1,1) CONSTRAINT PK_PlayerQuests PRIMARY KEY,
    PlayerId INT NOT NULL,
    QuestId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Completed' CONSTRAINT CK_PlayerQuests_Status CHECK (Status IN ('InProgress', 'Completed', 'Failed')),
    CompletedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_PlayerQuests_Players FOREIGN KEY (PlayerId) 
        REFERENCES Players(PlayerId) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_PlayerQuests_Quests FOREIGN KEY (QuestId) 
        REFERENCES Quests(QuestId) ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- Bảng 10: Lịch sử giao dịch mua Item & Phương tiện (PurchaseTransactions)
-- Ghi nhận thời gian, người chơi, item mua, số điểm exp đã trừ
CREATE TABLE PurchaseTransactions (
    TransactionId INT IDENTITY(1,1) CONSTRAINT PK_PurchaseTransactions PRIMARY KEY,
    PlayerId INT NOT NULL,
    ItemId INT NOT NULL,
    ExpSpent INT NOT NULL CONSTRAINT CK_PurchaseTransactions_ExpSpent CHECK (ExpSpent >= 0),
    PurchaseDate DATETIME NOT NULL DEFAULT GETDATE(),
    Notes NVARCHAR(255) NULL,
    CONSTRAINT FK_PurchaseTransactions_Players FOREIGN KEY (PlayerId) 
        REFERENCES Players(PlayerId) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_PurchaseTransactions_Items FOREIGN KEY (ItemId) 
        REFERENCES Items(ItemId) ON UPDATE CASCADE
);
GO

-- Bảng 11: Kho đồ người chơi (PlayerInventories)
CREATE TABLE PlayerInventories (
    InventoryId INT IDENTITY(1,1) CONSTRAINT PK_PlayerInventories PRIMARY KEY,
    PlayerId INT NOT NULL,
    ItemId INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1 CONSTRAINT CK_PlayerInventories_Quantity CHECK (Quantity > 0),
    AcquiredDate DATETIME NOT NULL DEFAULT GETDATE(),
    AcquiredSource NVARCHAR(50) NOT NULL DEFAULT 'StorePurchase' CONSTRAINT CK_PlayerInventories_Source CHECK (AcquiredSource IN ('StorePurchase', 'QuestReward', 'AdminGift')),
    CONSTRAINT FK_PlayerInventories_Players FOREIGN KEY (PlayerId) 
        REFERENCES Players(PlayerId) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_PlayerInventories_Items FOREIGN KEY (ItemId) 
        REFERENCES Items(ItemId) ON UPDATE CASCADE
);
GO

-- =====================================================================================
-- 3. NHẬP DỮ LIỆU MẪU (Ít nhất 5 bản ghi cho mỗi bảng)
-- =====================================================================================

-- 3.1. Dữ liệu bảng GameModes (5 bản ghi)
INSERT INTO GameModes (ModeName, Description) VALUES
(N'Sinh tồn', N'Thu thập tài nguyên, chế tạo, duy trì thức ăn máu và sinh tồn trước quái vật'),
(N'Sáng tạo', N'Tự do bay lượn, tài nguyên không giới hạn, thỏa sức xây dựng công trình'),
(N'Phiêu lưu', N'Khám phá bản đồ tùy biến với các thử thách và câu chuyện đặc thù'),
(N'Khán giả', N'Tàng hình, có thể bay xuyên qua các khối để quan sát thế giới game'),
(N'Cực khó', N'Chế độ Sinh tồn ở độ khó cao nhất và chỉ có duy nhất 1 mạng');
GO

-- 3.2. Dữ liệu bảng Worlds (5 bản ghi)
INSERT INTO Worlds (WorldName, GameModeId, Seed, CreatedDate) VALUES
(N'New Earth Survival', 1, '123456789', '2026-01-10 08:30:00'),
(N'Dream City Megabuild', 2, '987654321', '2026-02-15 14:00:00'),
(N'Nether Dungeon Quest', 3, '555666777', '2026-03-01 19:45:00'),
(N'SkyBlock Hardcore Isle', 1, '888999000', '2026-03-20 10:15:00'),
(N'PVP Arena Masters', 2, '111222333', '2026-04-05 16:20:00');
GO

-- 3.3. Dữ liệu bảng Players (5 bản ghi)
INSERT INTO Players (Email, PasswordHash, PlayerName, Health, Hunger, ExpPoints, CreatedDate, Status) VALUES
('steve@minecraft.net', 'AQAAAAIAAYagAAAAEG1a8+SteveHash123456789==', N'Steve Chinh Phục', 20, 20, 850, '2026-01-01 10:00:00', 'Active'),
('alex@minecraft.net', 'AQAAAAIAAYagAAAAEG1a8+AlexHash987654321==', N'Alex Thợ Săn', 18, 19, 420, '2026-01-05 11:30:00', 'Active'),
('notch@minecraft.net', 'AQAAAAIAAYagAAAAEG1a8+NotchHash55555555==', N'Notch Tạo Hóa', 20, 20, 1500, '2026-01-10 09:15:00', 'Active'),
('herobrine@minecraft.net', 'AQAAAAIAAYagAAAAEG1a8+HeroHash444444444==', N'Herobrine Bí Ẩn', 20, 15, 90, '2026-02-01 20:00:00', 'Active'),
('minerpro@minecraft.net', 'AQAAAAIAAYagAAAAEG1a8+MinerHash33333333==', N'Miner Dũng Cảm', 15, 16, 350, '2026-02-14 15:45:00', 'Active');
GO

-- 3.4. Dữ liệu bảng PlayerWorlds (6 bản ghi)
INSERT INTO PlayerWorlds (PlayerId, WorldId, JoinedDate, LastPlayed) VALUES
(1, 1, '2026-01-10 09:00:00', '2026-04-10 21:00:00'),
(2, 1, '2026-01-12 10:30:00', '2026-04-09 18:30:00'),
(3, 2, '2026-02-15 15:00:00', '2026-04-10 22:15:00'),
(4, 3, '2026-03-02 20:00:00', '2026-04-08 23:00:00'),
(5, 4, '2026-03-21 11:00:00', '2026-04-07 17:00:00'),
(1, 4, '2026-03-22 14:00:00', '2026-04-10 20:00:00');
GO

-- 3.5. Dữ liệu bảng Resources (6 bản ghi)
INSERT INTO Resources (ResourceName, ResourceType, Rarity, StackSize, Description) VALUES
(N'Gỗ sồi (Oak Wood)', N'Gỗ', N'Phổ biến', 64, N'Tài nguyên cơ bản thu được từ cây sồi dùng để chế tạo bàn chế tạo và công cụ'),
(N'Đá cuội (Cobblestone)', N'Đá', N'Phổ biến', 64, N'Đá khai thác từ lòng đất dùng làm vũ khí đá, lò nung và xây nhà'),
(N'Quặng sắt (Iron Ore)', N'Quặng', N'Phổ biến', 64, N'Quặng nung ra thỏi sắt để chế tạo giáp, vũ khí và công cụ bền chắc'),
(N'Quặng vàng (Gold Ore)', N'Quặng', N'Hiếm', 64, N'Quặng nung ra thỏi vàng dùng làm đồ trang trí, táo vàng và đường ray tăng tốc'),
(N'Quặng kim cương (Diamond Ore)', N'Quặng', N'Rất hiếm', 64, N'Khoáng sản quý giá bậc nhất dùng chế tạo trang bị kim cương siêu bền'),
(N'Quặng than đá (Coal Ore)', N'Quặng', N'Phổ biến', 64, N'Nhiên liệu đốt lò nung và chế tạo đuốc chiếu sáng');
GO

-- 3.6. Dữ liệu bảng ItemTypes (5 bản ghi)
INSERT INTO ItemTypes (TypeName, Description) VALUES
(N'Vũ khí', N'Các loại kiếm, cung tên, nỏ và đinh ba dùng chiến đấu tiêu diệt quái vật'),
(N'Trang phục', N'Các loại áo giáp, mũ, quần, giày và skin ngoại trang bảo vệ nhân vật'),
(N'Công cụ', N'Cúp, xẻng, rìu, cuốc dùng khai thác tài nguyên và canh tác'),
(N'Vật phẩm đặc biệt', N'Táo vàng, thuốc phép thuật, ngọc Ender và cánh cứng Elytra'),
(N'Phương tiện', N'Ngựa, thuyền, minecart giúp người chơi di chuyển nhanh chóng');
GO

-- 3.7. Dữ liệu bảng Items (10 bản ghi đa dạng phù hợp kiểm thử Y3)
INSERT INTO Items (ItemName, ItemTypeId, Version, ImageUrl, ExpCost, Description, IsAvailable) VALUES
(N'Kiếm kim cương sắc bén', 1, 'v1.0', '/images/items/diamond_sword.png', 250, N'Vũ khí kim cương gây sát thương cực lớn', 1),
(N'Cung kim cương vô tận', 1, 'v1.1', '/images/items/diamond_bow.png', 180, N'Cung tên cường hóa tầm bắn xa và độ chính xác cao', 1),
(N'Kiếm sắt hiệp sĩ', 1, 'v1.0', '/images/items/iron_sword.png', 80, N'Kiếm sắt cơ bản phù hợp tân thủ', 1),
(N'Giáp ngực kim cương', 2, 'v1.0', '/images/items/diamond_chestplate.png', 450, N'Áo giáp kim cương bảo vệ tối đa thân mình', 1),
(N'Giáp kim cương cổ đại Nether', 2, 'v2.0', '/images/items/ancient_diamond_armor.png', 650, N'Bộ giáp kim cương mạ kim loại cổ đại quý hiếm', 1),
(N'Cúp kim cương khai khoáng', 3, 'v1.0', '/images/items/diamond_pickaxe.png', 300, N'Công cụ đào bới mọi loại quặng quý', 1),
(N'Ngựa chiến bọc thép', 5, 'v1.0', '/images/items/armored_horse.png', 350, N'Phương tiện di chuyển trên bộ thần tốc và bền bỉ', 1),
(N'Thuyền gỗ sồi có rương', 5, 'v1.0', '/images/items/oak_boat.png', 50, N'Phương tiện di chuyển trên sông nước kèm rương chứa đồ', 1),
(N'Minecart tốc độ cao', 5, 'v1.2', '/images/items/minecart.png', 120, N'Xe goòng di chuyển siêu nhanh trên đường ray', 1),
(N'Quả táo vàng phù phép', 4, 'v1.0', '/images/items/enchanted_apple.png', 500, N'Hồi phục máu tức thì và ban tặng hiệu ứng bảo vệ', 1);
GO

-- 3.8. Dữ liệu bảng Quests (5 bản ghi)
INSERT INTO Quests (QuestName, Description, ExpReward, RewardItemId) VALUES
(N'Khai phá rừng rậm đầu tiên', N'Chặt đủ 10 khối gỗ sồi để chế tạo bàn chế tạo', 50, 8),
(N'Tiêu diệt 5 quái vật Zombie đêm', N'Bảo vệ nơi trú ẩn và hạ gục 5 zombie', 100, 3),
(N'Chinh phục mỏ đá bỏ hoang', N'Đào sâu xuống tầng mỏ và tìm quặng sắt', 200, 6),
(N'Thu phục chiến mã hoang dã', N'Dùng táo vàng để thuần hóa một chú ngựa hoang', 150, 7),
(N'Săn lùng kho báu rồng Ender', N'Vào cổng kết thúc và đối đầu với Rồng Ender', 1000, 1);
GO

-- 3.9. Dữ liệu bảng PlayerQuests (5 bản ghi)
INSERT INTO PlayerQuests (PlayerId, QuestId, Status, CompletedDate) VALUES
(1, 1, 'Completed', '2026-01-11 10:00:00'),
(1, 2, 'Completed', '2026-01-15 20:30:00'),
(2, 1, 'Completed', '2026-01-13 14:20:00'),
(3, 5, 'Completed', '2026-02-16 22:00:00'),
(5, 3, 'Completed', '2026-03-25 16:45:00');
GO

-- 3.10. Dữ liệu bảng PurchaseTransactions (7 bản ghi)
INSERT INTO PurchaseTransactions (PlayerId, ItemId, ExpSpent, PurchaseDate, Notes) VALUES
(1, 1, 250, '2026-01-20 10:15:00', N'Steve mua Kiếm kim cương'),
(1, 7, 350, '2026-01-25 15:30:00', N'Steve mua Ngựa chiến bọc thép'),
(2, 2, 180, '2026-02-02 09:40:00', N'Alex mua Cung kim cương'),
(2, 8, 50,  '2026-02-10 11:20:00', N'Alex mua Thuyền gỗ sồi'),
(3, 4, 450, '2026-02-18 16:50:00', N'Notch mua Giáp ngực kim cương'),
(3, 1, 250, '2026-02-25 19:10:00', N'Notch mua thêm Kiếm kim cương'),
(5, 9, 120, '2026-03-28 14:00:00', N'MinerPro mua Minecart');
GO

-- 3.11. Dữ liệu bảng PlayerInventories (6 bản ghi)
INSERT INTO PlayerInventories (PlayerId, ItemId, Quantity, AcquiredDate, AcquiredSource) VALUES
(1, 1, 1, '2026-01-20 10:15:00', 'StorePurchase'),
(1, 7, 1, '2026-01-25 15:30:00', 'StorePurchase'),
(2, 2, 1, '2026-02-02 09:40:00', 'StorePurchase'),
(2, 8, 1, '2026-02-10 11:20:00', 'StorePurchase'),
(3, 4, 1, '2026-02-18 16:50:00', 'StorePurchase'),
(5, 9, 1, '2026-03-28 14:00:00', 'StorePurchase');
GO

-- =====================================================================================
-- 4. CÁC CÂU TRUY VẤN MẪU PHỤC VỤ VÀ KIỂM THỬ YÊU CẦU Y3 (GIAI ĐOẠN 2)
-- =====================================================================================

-- Y3.1: Lấy thông tin tất cả các loại tài nguyên trong game
PRINT '=== Y3.1: Tất cả các loại tài nguyên trong game ===';
SELECT ResourceId, ResourceName, ResourceType, Rarity, StackSize, Description 
FROM Resources;
GO

-- Y3.2: Lấy thông tin tất cả người chơi theo từng chế độ chơi (Ví dụ: 'Sinh tồn')
PRINT '=== Y3.2: Người chơi theo chế độ chơi "Sinh tồn" ===';
DECLARE @ModeNameInput NVARCHAR(50) = N'Sinh tồn';
SELECT DISTINCT p.PlayerId, p.PlayerName, p.Email, p.ExpPoints, gm.ModeName, w.WorldName
FROM Players p
JOIN PlayerWorlds pw ON p.PlayerId = pw.PlayerId
JOIN Worlds w ON pw.WorldId = w.WorldId
JOIN GameModes gm ON w.GameModeId = gm.GameModeId
WHERE gm.ModeName = @ModeNameInput;
GO

-- Y3.3: Lấy tất cả các vũ khí có giá trị trên 100 điểm kinh nghiệm
PRINT '=== Y3.3: Các vũ khí có giá trị trên 100 exp ===';
SELECT i.ItemId, i.ItemName, it.TypeName, i.ExpCost, i.Version, i.Description
FROM Items i
JOIN ItemTypes it ON i.ItemTypeId = it.ItemTypeId
WHERE it.TypeName = N'Vũ khí' AND i.ExpCost > 100;
GO

-- Y3.4: Lấy thông tin các item mà người chơi có thể mua với số điểm kinh nghiệm tích lũy hiện tại (Ví dụ PlayerId = 2 có 420 exp)
PRINT '=== Y3.4: Item người chơi PlayerId = 2 có thể mua được ===';
DECLARE @TargetPlayerId INT = 2;
SELECT i.ItemId, i.ItemName, it.TypeName, i.ExpCost, p.ExpPoints AS PlayerCurrentExp
FROM Items i
JOIN ItemTypes it ON i.ItemTypeId = it.ItemTypeId
CROSS JOIN Players p
WHERE p.PlayerId = @TargetPlayerId AND i.ExpCost <= p.ExpPoints AND i.IsAvailable = 1;
GO

-- Y3.5: Lấy thông tin các item có tên chứa từ 'kim cương' và có giá trị dưới 500 điểm kinh nghiệm
PRINT '=== Y3.5: Item có tên chứa "kim cương" và giá trị < 500 exp ===';
SELECT ItemId, ItemName, ExpCost, Version, Description
FROM Items
WHERE LOWER(ItemName) LIKE N'%kim cương%' AND ExpCost < 500;
GO

-- Y3.6: Lấy thông tin tất cả các giao dịch mua item và phương tiện của một người chơi cụ thể, sắp xếp theo thời gian (Ví dụ PlayerId = 1)
PRINT '=== Y3.6: Lịch sử mua hàng của người chơi PlayerId = 1 theo thời gian ===';
DECLARE @SearchPlayerId INT = 1;
SELECT t.TransactionId, p.PlayerName, i.ItemName, it.TypeName, t.ExpSpent, t.PurchaseDate, t.Notes
FROM PurchaseTransactions t
JOIN Players p ON t.PlayerId = p.PlayerId
JOIN Items i ON t.ItemId = i.ItemId
JOIN ItemTypes it ON i.ItemTypeId = it.ItemTypeId
WHERE t.PlayerId = @SearchPlayerId
ORDER BY t.PurchaseDate ASC;
GO

-- Y3.7: Thêm thông tin của một item mới
PRINT '=== Y3.7: Thêm item mới vào cửa hàng ===';
INSERT INTO Items (ItemName, ItemTypeId, Version, ImageUrl, ExpCost, Description, IsAvailable)
VALUES (N'Rìu kim cương thần thoại', 3, 'v1.0', '/images/items/diamond_axe.png', 280, N'Rìu chặt cây và bổ củi siêu tốc', 1);
SELECT TOP 1 * FROM Items ORDER BY ItemId DESC;
GO

-- Y3.8: Cập nhật mật khẩu của người chơi
PRINT '=== Y3.8: Cập nhật mật khẩu người chơi PlayerId = 1 ===';
UPDATE Players
SET PasswordHash = 'AQAAAAIAAYagAAAAENewHashedPassword99999999=='
WHERE PlayerId = 1;
SELECT PlayerId, PlayerName, Email, PasswordHash FROM Players WHERE PlayerId = 1;
GO

-- Y3.9: Lấy danh sách các item được mua nhiều nhất
PRINT '=== Y3.9: Danh sách item được mua nhiều nhất ===';
SELECT i.ItemId, i.ItemName, it.TypeName, COUNT(t.TransactionId) AS TotalPurchaseCount, SUM(t.ExpSpent) AS TotalExpRevenue
FROM Items i
JOIN ItemTypes it ON i.ItemTypeId = it.ItemTypeId
JOIN PurchaseTransactions t ON i.ItemId = t.ItemId
GROUP BY i.ItemId, i.ItemName, it.TypeName
ORDER BY TotalPurchaseCount DESC, TotalExpRevenue DESC;
GO

-- Y3.10: Lấy danh sách tất cả người chơi và số lần họ đã mua hàng
PRINT '=== Y3.10: Tất cả người chơi và số lần mua hàng ===';
SELECT p.PlayerId, p.PlayerName, p.Email, p.ExpPoints, COUNT(t.TransactionId) AS TotalPurchases
FROM Players p
LEFT JOIN PurchaseTransactions t ON p.PlayerId = t.PlayerId
GROUP BY p.PlayerId, p.PlayerName, p.Email, p.ExpPoints
ORDER BY TotalPurchases DESC;
GO
