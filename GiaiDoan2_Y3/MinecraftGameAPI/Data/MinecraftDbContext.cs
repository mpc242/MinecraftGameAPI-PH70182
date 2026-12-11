using System;
using Microsoft.EntityFrameworkCore;
using MinecraftGameAPI.Models;

namespace MinecraftGameAPI.Data
{
    public class MinecraftDbContext : DbContext
    {
        public MinecraftDbContext(DbContextOptions<MinecraftDbContext> options) : base(options)
        {
        }

        public DbSet<GameMode> GameModes { get; set; }
        public DbSet<World> Worlds { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<PlayerWorld> PlayerWorlds { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Quest> Quests { get; set; }
        public DbSet<PlayerQuest> PlayerQuests { get; set; }
        public DbSet<PurchaseTransaction> PurchaseTransactions { get; set; }
        public DbSet<PlayerInventory> PlayerInventories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GameMode>().HasIndex(g => g.ModeName).IsUnique();
            modelBuilder.Entity<Player>().HasIndex(p => p.Email).IsUnique();
            modelBuilder.Entity<ItemType>().HasIndex(it => it.TypeName).IsUnique();
            modelBuilder.Entity<PlayerWorld>().HasIndex(pw => new { pw.PlayerId, pw.WorldId }).IsUnique();

            // Seed data đồng bộ 100% với MinecraftGameDB_Y2.sql (Giai đoạn 1)
            modelBuilder.Entity<GameMode>().HasData(
                new GameMode { GameModeId = 1, ModeName = "Sinh tồn", Description = "Thu thập tài nguyên, chế tạo, duy trì thức ăn máu và sinh tồn trước quái vật" },
                new GameMode { GameModeId = 2, ModeName = "Sáng tạo", Description = "Tự do bay lượn, tài nguyên không giới hạn, thỏa sức xây dựng công trình" },
                new GameMode { GameModeId = 3, ModeName = "Phiêu lưu", Description = "Khám phá bản đồ tùy biến với các thử thách và câu chuyện đặc thù" },
                new GameMode { GameModeId = 4, ModeName = "Khán giả", Description = "Tàng hình, có thể bay xuyên qua các khối để quan sát thế giới game" },
                new GameMode { GameModeId = 5, ModeName = "Cực khó", Description = "Chế độ Sinh tồn ở độ khó cao nhất và chỉ có duy nhất 1 mạng" }
            );

            modelBuilder.Entity<World>().HasData(
                new World { WorldId = 1, WorldName = "New Earth Survival", GameModeId = 1, Seed = "123456789", CreatedDate = new DateTime(2026, 1, 10, 8, 30, 0) },
                new World { WorldId = 2, WorldName = "Dream City Megabuild", GameModeId = 2, Seed = "987654321", CreatedDate = new DateTime(2026, 2, 15, 14, 0, 0) },
                new World { WorldId = 3, WorldName = "Nether Dungeon Quest", GameModeId = 3, Seed = "555666777", CreatedDate = new DateTime(2026, 3, 1, 19, 45, 0) },
                new World { WorldId = 4, WorldName = "SkyBlock Hardcore Isle", GameModeId = 1, Seed = "888999000", CreatedDate = new DateTime(2026, 3, 20, 10, 15, 0) },
                new World { WorldId = 5, WorldName = "PVP Arena Masters", GameModeId = 2, Seed = "111222333", CreatedDate = new DateTime(2026, 4, 5, 16, 20, 0) }
            );

            modelBuilder.Entity<Player>().HasData(
                new Player { PlayerId = 1, Email = "steve@minecraft.net", PasswordHash = "AQAAAAIAAYagAAAAEG1a8+SteveHash123456789==", PlayerName = "Steve Chinh Phục", Health = 20, Hunger = 20, ExpPoints = 850, CreatedDate = new DateTime(2026, 1, 1, 10, 0, 0), Status = "Active" },
                new Player { PlayerId = 2, Email = "alex@minecraft.net", PasswordHash = "AQAAAAIAAYagAAAAEG1a8+AlexHash987654321==", PlayerName = "Alex Thợ Săn", Health = 18, Hunger = 19, ExpPoints = 420, CreatedDate = new DateTime(2026, 1, 5, 11, 30, 0), Status = "Active" },
                new Player { PlayerId = 3, Email = "notch@minecraft.net", PasswordHash = "AQAAAAIAAYagAAAAEG1a8+NotchHash55555555==", PlayerName = "Notch Tạo Hóa", Health = 20, Hunger = 20, ExpPoints = 1500, CreatedDate = new DateTime(2026, 1, 10, 9, 15, 0), Status = "Active" },
                new Player { PlayerId = 4, Email = "herobrine@minecraft.net", PasswordHash = "AQAAAAIAAYagAAAAEG1a8+HeroHash444444444==", PlayerName = "Herobrine Bí Ẩn", Health = 20, Hunger = 15, ExpPoints = 90, CreatedDate = new DateTime(2026, 2, 1, 20, 0, 0), Status = "Active" },
                new Player { PlayerId = 5, Email = "minerpro@minecraft.net", PasswordHash = "AQAAAAIAAYagAAAAEG1a8+MinerHash33333333==", PlayerName = "Miner Dũng Cảm", Health = 15, Hunger = 16, ExpPoints = 350, CreatedDate = new DateTime(2026, 2, 14, 15, 45, 0), Status = "Active" }
            );

            modelBuilder.Entity<PlayerWorld>().HasData(
                new PlayerWorld { PlayerWorldId = 1, PlayerId = 1, WorldId = 1, JoinedDate = new DateTime(2026, 1, 10, 9, 0, 0), LastPlayed = new DateTime(2026, 4, 10, 21, 0, 0) },
                new PlayerWorld { PlayerWorldId = 2, PlayerId = 2, WorldId = 1, JoinedDate = new DateTime(2026, 1, 12, 10, 30, 0), LastPlayed = new DateTime(2026, 4, 9, 18, 30, 0) },
                new PlayerWorld { PlayerWorldId = 3, PlayerId = 3, WorldId = 2, JoinedDate = new DateTime(2026, 2, 15, 15, 0, 0), LastPlayed = new DateTime(2026, 4, 10, 22, 15, 0) },
                new PlayerWorld { PlayerWorldId = 4, PlayerId = 4, WorldId = 3, JoinedDate = new DateTime(2026, 3, 2, 20, 0, 0), LastPlayed = new DateTime(2026, 4, 8, 23, 0, 0) },
                new PlayerWorld { PlayerWorldId = 5, PlayerId = 5, WorldId = 4, JoinedDate = new DateTime(2026, 3, 21, 11, 0, 0), LastPlayed = new DateTime(2026, 4, 7, 17, 0, 0) },
                new PlayerWorld { PlayerWorldId = 6, PlayerId = 1, WorldId = 4, JoinedDate = new DateTime(2026, 3, 22, 14, 0, 0), LastPlayed = new DateTime(2026, 4, 10, 20, 0, 0) }
            );

            modelBuilder.Entity<Resource>().HasData(
                new Resource { ResourceId = 1, ResourceName = "Gỗ sồi (Oak Wood)", ResourceType = "Gỗ", Rarity = "Phổ biến", StackSize = 64, Description = "Tài nguyên cơ bản thu được từ cây sồi dùng để chế tạo bàn chế tạo và công cụ" },
                new Resource { ResourceId = 2, ResourceName = "Đá cuội (Cobblestone)", ResourceType = "Đá", Rarity = "Phổ biến", StackSize = 64, Description = "Đá khai thác từ lòng đất dùng làm vũ khí đá, lò nung và xây nhà" },
                new Resource { ResourceId = 3, ResourceName = "Quặng sắt (Iron Ore)", ResourceType = "Quặng", Rarity = "Phổ biến", StackSize = 64, Description = "Quặng nung ra thỏi sắt để chế tạo giáp, vũ khí và công cụ bền chắc" },
                new Resource { ResourceId = 4, ResourceName = "Quặng vàng (Gold Ore)", ResourceType = "Quặng", Rarity = "Hiếm", StackSize = 64, Description = "Quặng nung ra thỏi vàng dùng làm đồ trang trí, táo vàng và đường ray tăng tốc" },
                new Resource { ResourceId = 5, ResourceName = "Quặng kim cương (Diamond Ore)", ResourceType = "Quặng", Rarity = "Rất hiếm", StackSize = 64, Description = "Khoáng sản quý giá bậc nhất dùng chế tạo trang bị kim cương siêu bền" },
                new Resource { ResourceId = 6, ResourceName = "Quặng than đá (Coal Ore)", ResourceType = "Quặng", Rarity = "Phổ biến", StackSize = 64, Description = "Nhiên liệu đốt lò nung và chế tạo đuốc chiếu sáng" }
            );

            modelBuilder.Entity<ItemType>().HasData(
                new ItemType { ItemTypeId = 1, TypeName = "Vũ khí", Description = "Các loại kiếm, cung tên, nỏ và đinh ba dùng chiến đấu tiêu diệt quái vật" },
                new ItemType { ItemTypeId = 2, TypeName = "Trang phục", Description = "Các loại áo giáp, mũ, quần, giày và skin ngoại trang bảo vệ nhân vật" },
                new ItemType { ItemTypeId = 3, TypeName = "Công cụ", Description = "Cúp, xẻng, rìu, cuốc dùng khai thác tài nguyên và canh tác" },
                new ItemType { ItemTypeId = 4, TypeName = "Vật phẩm đặc biệt", Description = "Táo vàng, thuốc phép thuật, ngọc Ender và cánh cứng Elytra" },
                new ItemType { ItemTypeId = 5, TypeName = "Phương tiện", Description = "Ngựa, thuyền, minecart giúp người chơi di chuyển nhanh chóng" }
            );

            modelBuilder.Entity<Item>().HasData(
                new Item { ItemId = 1, ItemName = "Kiếm kim cương sắc bén", ItemTypeId = 1, Version = "v1.0", ImageUrl = "/images/items/diamond_sword.png", ExpCost = 250, Description = "Vũ khí kim cương gây sát thương cực lớn", IsAvailable = true },
                new Item { ItemId = 2, ItemName = "Cung kim cương vô tận", ItemTypeId = 1, Version = "v1.1", ImageUrl = "/images/items/diamond_bow.png", ExpCost = 180, Description = "Cung tên cường hóa tầm bắn xa và độ chính xác cao", IsAvailable = true },
                new Item { ItemId = 3, ItemName = "Kiếm sắt hiệp sĩ", ItemTypeId = 1, Version = "v1.0", ImageUrl = "/images/items/iron_sword.png", ExpCost = 80, Description = "Kiếm sắt cơ bản phù hợp tân thủ", IsAvailable = true },
                new Item { ItemId = 4, ItemName = "Giáp ngực kim cương", ItemTypeId = 2, Version = "v1.0", ImageUrl = "/images/items/diamond_chestplate.png", ExpCost = 450, Description = "Áo giáp kim cương bảo vệ tối đa thân mình", IsAvailable = true },
                new Item { ItemId = 5, ItemName = "Giáp kim cương cổ đại Nether", ItemTypeId = 2, Version = "v2.0", ImageUrl = "/images/items/ancient_diamond_armor.png", ExpCost = 650, Description = "Bộ giáp kim cương mạ kim loại cổ đại quý hiếm", IsAvailable = true },
                new Item { ItemId = 6, ItemName = "Cúp kim cương khai khoáng", ItemTypeId = 3, Version = "v1.0", ImageUrl = "/images/items/diamond_pickaxe.png", ExpCost = 300, Description = "Công cụ đào bới mọi loại quặng quý", IsAvailable = true },
                new Item { ItemId = 7, ItemName = "Ngựa chiến bọc thép", ItemTypeId = 5, Version = "v1.0", ImageUrl = "/images/items/armored_horse.png", ExpCost = 350, Description = "Phương tiện di chuyển trên bộ thần tốc và bền bỉ", IsAvailable = true },
                new Item { ItemId = 8, ItemName = "Thuyền gỗ sồi có rương", ItemTypeId = 5, Version = "v1.0", ImageUrl = "/images/items/oak_boat.png", ExpCost = 50, Description = "Phương tiện di chuyển trên sông nước kèm rương chứa đồ", IsAvailable = true },
                new Item { ItemId = 9, ItemName = "Minecart tốc độ cao", ItemTypeId = 5, Version = "v1.2", ImageUrl = "/images/items/minecart.png", ExpCost = 120, Description = "Xe goòng di chuyển siêu nhanh trên đường ray", IsAvailable = true },
                new Item { ItemId = 10, ItemName = "Quả táo vàng phù phép", ItemTypeId = 4, Version = "v1.0", ImageUrl = "/images/items/enchanted_apple.png", ExpCost = 500, Description = "Hồi phục máu tức thì và ban tặng hiệu ứng bảo vệ", IsAvailable = true }
            );

            modelBuilder.Entity<Quest>().HasData(
                new Quest { QuestId = 1, QuestName = "Khai phá rừng rậm đầu tiên", Description = "Chặt đủ 10 khối gỗ sồi để chế tạo bàn chế tạo", ExpReward = 50, RewardItemId = 8 },
                new Quest { QuestId = 2, QuestName = "Tiêu diệt 5 quái vật Zombie đêm", Description = "Bảo vệ nơi trú ẩn và hạ gục 5 zombie", ExpReward = 100, RewardItemId = 3 },
                new Quest { QuestId = 3, QuestName = "Chinh phục mỏ đá bỏ hoang", Description = "Đào sâu xuống tầng mỏ và tìm quặng sắt", ExpReward = 200, RewardItemId = 6 },
                new Quest { QuestId = 4, QuestName = "Thu phục chiến mã hoang dã", Description = "Dùng táo vàng để thuần hóa một chú ngựa hoang", ExpReward = 150, RewardItemId = 7 },
                new Quest { QuestId = 5, QuestName = "Săn lùng kho báu rồng Ender", Description = "Vào cổng kết thúc và đối đầu với Rồng Ender", ExpReward = 1000, RewardItemId = 1 }
            );

            modelBuilder.Entity<PlayerQuest>().HasData(
                new PlayerQuest { PlayerQuestId = 1, PlayerId = 1, QuestId = 1, Status = "Completed", CompletedDate = new DateTime(2026, 1, 11, 10, 0, 0) },
                new PlayerQuest { PlayerQuestId = 2, PlayerId = 1, QuestId = 2, Status = "Completed", CompletedDate = new DateTime(2026, 1, 15, 20, 30, 0) },
                new PlayerQuest { PlayerQuestId = 3, PlayerId = 2, QuestId = 1, Status = "Completed", CompletedDate = new DateTime(2026, 1, 13, 14, 20, 0) },
                new PlayerQuest { PlayerQuestId = 4, PlayerId = 3, QuestId = 5, Status = "Completed", CompletedDate = new DateTime(2026, 2, 16, 22, 0, 0) },
                new PlayerQuest { PlayerQuestId = 5, PlayerId = 5, QuestId = 3, Status = "Completed", CompletedDate = new DateTime(2026, 3, 25, 16, 45, 0) }
            );

            modelBuilder.Entity<PurchaseTransaction>().HasData(
                new PurchaseTransaction { TransactionId = 1, PlayerId = 1, ItemId = 1, ExpSpent = 250, PurchaseDate = new DateTime(2026, 1, 20, 10, 15, 0), Notes = "Steve mua Kiếm kim cương" },
                new PurchaseTransaction { TransactionId = 2, PlayerId = 1, ItemId = 7, ExpSpent = 350, PurchaseDate = new DateTime(2026, 1, 25, 15, 30, 0), Notes = "Steve mua Ngựa chiến bọc thép" },
                new PurchaseTransaction { TransactionId = 3, PlayerId = 2, ItemId = 2, ExpSpent = 180, PurchaseDate = new DateTime(2026, 2, 2, 9, 40, 0), Notes = "Alex mua Cung kim cương" },
                new PurchaseTransaction { TransactionId = 4, PlayerId = 2, ItemId = 8, ExpSpent = 50, PurchaseDate = new DateTime(2026, 2, 10, 11, 20, 0), Notes = "Alex mua Thuyền gỗ sồi" },
                new PurchaseTransaction { TransactionId = 5, PlayerId = 3, ItemId = 4, ExpSpent = 450, PurchaseDate = new DateTime(2026, 2, 18, 16, 50, 0), Notes = "Notch mua Giáp ngực kim cương" },
                new PurchaseTransaction { TransactionId = 6, PlayerId = 3, ItemId = 1, ExpSpent = 250, PurchaseDate = new DateTime(2026, 2, 25, 19, 10, 0), Notes = "Notch mua thêm Kiếm kim cương" },
                new PurchaseTransaction { TransactionId = 7, PlayerId = 5, ItemId = 9, ExpSpent = 120, PurchaseDate = new DateTime(2026, 3, 28, 14, 0, 0), Notes = "MinerPro mua Minecart" }
            );

            modelBuilder.Entity<PlayerInventory>().HasData(
                new PlayerInventory { InventoryId = 1, PlayerId = 1, ItemId = 1, Quantity = 1, AcquiredDate = new DateTime(2026, 1, 20, 10, 15, 0), AcquiredSource = "StorePurchase" },
                new PlayerInventory { InventoryId = 2, PlayerId = 1, ItemId = 7, Quantity = 1, AcquiredDate = new DateTime(2026, 1, 25, 15, 30, 0), AcquiredSource = "StorePurchase" },
                new PlayerInventory { InventoryId = 3, PlayerId = 2, ItemId = 2, Quantity = 1, AcquiredDate = new DateTime(2026, 2, 2, 9, 40, 0), AcquiredSource = "StorePurchase" },
                new PlayerInventory { InventoryId = 4, PlayerId = 2, ItemId = 8, Quantity = 1, AcquiredDate = new DateTime(2026, 2, 10, 11, 20, 0), AcquiredSource = "StorePurchase" },
                new PlayerInventory { InventoryId = 5, PlayerId = 3, ItemId = 4, Quantity = 1, AcquiredDate = new DateTime(2026, 2, 18, 16, 50, 0), AcquiredSource = "StorePurchase" },
                new PlayerInventory { InventoryId = 6, PlayerId = 5, ItemId = 9, Quantity = 1, AcquiredDate = new DateTime(2026, 3, 28, 14, 0, 0), AcquiredSource = "StorePurchase" }
            );
        }
    }
}
