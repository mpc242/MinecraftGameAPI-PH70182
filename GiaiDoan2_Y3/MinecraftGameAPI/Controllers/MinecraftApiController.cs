using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinecraftGameAPI.Data;
using MinecraftGameAPI.DTO;
using MinecraftGameAPI.Models;

namespace MinecraftGameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MinecraftApiController : ControllerBase
    {
        private readonly MinecraftDbContext _db;
        private readonly ApiResponse _response;

        public MinecraftApiController(MinecraftDbContext db)
        {
            _db = db;
            _response = new ApiResponse();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        // Y3.1: Lấy thông tin tất cả các loại tài nguyên trong game
        [HttpGet("GetAllResources")]
        public async Task<IActionResult> GetAllResources()
        {
            try
            {
                var resources = await _db.Resources.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy danh sách tài nguyên thành công";
                _response.Data = resources;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.2: Lấy thông tin tất cả người chơi theo từng chế độ chơi (ví dụ: 'Sinh tồn')
        [HttpGet("GetPlayersByGameMode/{modeName}")]
        public async Task<IActionResult> GetPlayersByGameMode(string modeName)
        {
            try
            {
                var normalizedMode = modeName.Trim().ToLower();
                var players = await (from p in _db.Players
                                     join pw in _db.PlayerWorlds on p.PlayerId equals pw.PlayerId
                                     join w in _db.Worlds on pw.WorldId equals w.WorldId
                                     join gm in _db.GameModes on w.GameModeId equals gm.GameModeId
                                     where gm.ModeName.ToLower() == normalizedMode
                                     select new
                                     {
                                         p.PlayerId,
                                         p.PlayerName,
                                         p.Email,
                                         p.Health,
                                         p.Hunger,
                                         p.ExpPoints,
                                         p.Status,
                                         ModeName = gm.ModeName
                                     })
                                     .Distinct()
                                     .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = $"Lấy danh sách người chơi theo chế độ '{modeName}' thành công";
                _response.Data = players;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.3: Lấy tất cả các vũ khí có giá trị trên 100 điểm kinh nghiệm
        [HttpGet("GetWeaponsOver100Exp")]
        public async Task<IActionResult> GetWeaponsOver100Exp()
        {
            try
            {
                var weapons = await _db.Items
                    .Include(i => i.ItemType)
                    .Where(i => i.ItemType != null && i.ItemType.TypeName == "Vũ khí" && i.ExpCost > 100)
                    .Select(i => new
                    {
                        i.ItemId,
                        i.ItemName,
                        TypeName = i.ItemType!.TypeName,
                        i.Version,
                        i.ImageUrl,
                        i.ExpCost,
                        i.Description,
                        i.IsAvailable
                    })
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy danh sách vũ khí có giá trị trên 100 exp thành công";
                _response.Data = weapons;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.4: Lấy thông tin các item mà người chơi có thể mua với số điểm kinh nghiệm tích lũy hiện tại của họ
        [HttpGet("GetAffordableItems/{playerId}")]
        public async Task<IActionResult> GetAffordableItems(int playerId)
        {
            try
            {
                var player = await _db.Players.FirstOrDefaultAsync(p => p.PlayerId == playerId);
                if (player == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người chơi";
                    _response.Data = null;
                    return NotFound(_response);
                }

                var items = await _db.Items
                    .Include(i => i.ItemType)
                    .Where(i => i.IsAvailable && i.ExpCost <= player.ExpPoints)
                    .OrderBy(i => i.ExpCost)
                    .Select(i => new
                    {
                        i.ItemId,
                        i.ItemName,
                        TypeName = i.ItemType != null ? i.ItemType.TypeName : "",
                        i.Version,
                        i.ImageUrl,
                        i.ExpCost,
                        i.Description
                    })
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = $"Người chơi {player.PlayerName} hiện có {player.ExpPoints} exp";
                _response.Data = new
                {
                    player.PlayerId,
                    player.PlayerName,
                    PlayerCurrentExp = player.ExpPoints,
                    AffordableItems = items
                };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.5: Lấy thông tin các item có tên chứa từ 'kim cương' và có giá trị dưới 500 điểm kinh nghiệm
        [HttpGet("GetDiamondItemsUnder500Exp")]
        public async Task<IActionResult> GetDiamondItemsUnder500Exp()
        {
            try
            {
                var items = await _db.Items
                    .Include(i => i.ItemType)
                    .Where(i => i.ItemName.ToLower().Contains("kim cương") && i.ExpCost < 500)
                    .Select(i => new
                    {
                        i.ItemId,
                        i.ItemName,
                        TypeName = i.ItemType != null ? i.ItemType.TypeName : "",
                        i.Version,
                        i.ImageUrl,
                        i.ExpCost,
                        i.Description
                    })
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy danh sách item chứa từ 'kim cương' dưới 500 exp thành công";
                _response.Data = items;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.6: Lấy thông tin tất cả các giao dịch mua item và phương tiện của một người chơi cụ thể, sắp xếp theo thời gian
        // Hỗ trợ truyền PlayerId (số), Email, hoặc PlayerName
        [HttpGet("GetPlayerTransactions/{playerQuery}")]
        public async Task<IActionResult> GetPlayerTransactions(string playerQuery)
        {
            try
            {
                Player? player = null;
                if (int.TryParse(playerQuery, out int playerId))
                {
                    player = await _db.Players.FirstOrDefaultAsync(p => p.PlayerId == playerId);
                }
                else
                {
                    var normalized = playerQuery.Trim().ToLower();
                    player = await _db.Players.FirstOrDefaultAsync(p =>
                        p.Email.ToLower() == normalized || p.PlayerName.ToLower() == normalized);
                }

                if (player == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người chơi";
                    _response.Data = null;
                    return NotFound(_response);
                }

                var transactions = await _db.PurchaseTransactions
                    .Include(t => t.Item)
                    .ThenInclude(i => i!.ItemType)
                    .Where(t => t.PlayerId == player.PlayerId)
                    .OrderBy(t => t.PurchaseDate)
                    .Select(t => new
                    {
                        t.TransactionId,
                        player.PlayerId,
                        player.PlayerName,
                        t.ItemId,
                        ItemName = t.Item != null ? t.Item.ItemName : "",
                        ItemType = t.Item != null && t.Item.ItemType != null ? t.Item.ItemType.TypeName : "",
                        t.ExpSpent,
                        t.PurchaseDate,
                        t.Notes
                    })
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = $"Lấy lịch sử giao dịch của người chơi {player.PlayerName} thành công";
                _response.Data = transactions;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.7: Thêm thông tin của một item mới
        [HttpPost("AddItem")]
        public async Task<IActionResult> AddItem([FromBody] AddItemDTO dto)
        {
            try
            {
                var itemTypeExists = await _db.ItemTypes.AnyAsync(t => t.ItemTypeId == dto.ItemTypeId);
                if (!itemTypeExists)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "ItemTypeId không tồn tại";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                var newItem = new Item
                {
                    ItemName = dto.ItemName,
                    ItemTypeId = dto.ItemTypeId,
                    Version = string.IsNullOrWhiteSpace(dto.Version) ? "v1.0" : dto.Version,
                    ImageUrl = dto.ImageUrl,
                    ExpCost = dto.ExpCost,
                    Description = dto.Description,
                    IsAvailable = dto.IsAvailable
                };

                await _db.Items.AddAsync(newItem);
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Thêm item mới thành công";
                _response.Data = newItem;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.8: Cập nhật mật khẩu của người chơi
        [HttpPut("UpdatePlayerPassword")]
        public async Task<IActionResult> UpdatePlayerPassword([FromBody] UpdatePasswordDTO dto)
        {
            try
            {
                Player? player = null;
                if (dto.PlayerId.HasValue && dto.PlayerId.Value > 0)
                {
                    player = await _db.Players.FirstOrDefaultAsync(p => p.PlayerId == dto.PlayerId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(dto.Email))
                {
                    var normalizedEmail = dto.Email.Trim().ToLower();
                    player = await _db.Players.FirstOrDefaultAsync(p => p.Email.ToLower() == normalizedEmail);
                }

                if (player == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người chơi";
                    _response.Data = null;
                    return NotFound(_response);
                }

                player.PasswordHash = HashPassword(dto.NewPassword);
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Cập nhật mật khẩu thành công";
                _response.Data = new
                {
                    player.PlayerId,
                    player.PlayerName,
                    player.Email
                };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.9: Lấy danh sách các item được mua nhiều nhất
        [HttpGet("GetMostPurchasedItems")]
        public async Task<IActionResult> GetMostPurchasedItems()
        {
            try
            {
                var topItems = await _db.PurchaseTransactions
                    .Include(t => t.Item)
                    .ThenInclude(i => i!.ItemType)
                    .GroupBy(t => new
                    {
                        t.ItemId,
                        ItemName = t.Item != null ? t.Item.ItemName : "",
                        TypeName = t.Item != null && t.Item.ItemType != null ? t.Item.ItemType.TypeName : "",
                        ExpCost = t.Item != null ? t.Item.ExpCost : 0
                    })
                    .Select(g => new
                    {
                        g.Key.ItemId,
                        g.Key.ItemName,
                        g.Key.TypeName,
                        g.Key.ExpCost,
                        TotalPurchaseCount = g.Count(),
                        TotalExpRevenue = g.Sum(x => x.ExpSpent)
                    })
                    .OrderByDescending(x => x.TotalPurchaseCount)
                    .ThenByDescending(x => x.TotalExpRevenue)
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy danh sách các item được mua nhiều nhất thành công";
                _response.Data = topItems;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Y3.10: Lấy danh sách tất cả người chơi và số lần họ đã mua hàng
        [HttpGet("GetPlayersPurchaseCounts")]
        public async Task<IActionResult> GetPlayersPurchaseCounts()
        {
            try
            {
                var playerStats = await _db.Players
                    .Select(p => new
                    {
                        p.PlayerId,
                        p.PlayerName,
                        p.Email,
                        p.ExpPoints,
                        TotalPurchases = p.PurchaseTransactions.Count()
                    })
                    .OrderByDescending(x => x.TotalPurchases)
                    .ThenBy(x => x.PlayerId)
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy danh sách người chơi và số lần mua hàng thành công";
                _response.Data = playerStats;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // Bonus: Mua 1 item hoặc phương tiện (trừ điểm Exp tích lũy, ghi giao dịch và thêm vào kho đồ)
        [HttpPost("PurchaseItem")]
        public async Task<IActionResult> PurchaseItem([FromBody] PurchaseItemDTO dto)
        {
            try
            {
                var player = await _db.Players.FirstOrDefaultAsync(p => p.PlayerId == dto.PlayerId);
                if (player == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người chơi";
                    return NotFound(_response);
                }

                var item = await _db.Items.FirstOrDefaultAsync(i => i.ItemId == dto.ItemId && i.IsAvailable);
                if (item == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy item hoặc item ngừng bán";
                    return NotFound(_response);
                }

                if (player.ExpPoints < item.ExpCost)
                {
                    _response.IsSuccess = false;
                    _response.Notification = $"Không đủ điểm kinh nghiệm (Cần {item.ExpCost} exp, hiện có {player.ExpPoints} exp)";
                    return BadRequest(_response);
                }

                player.ExpPoints -= item.ExpCost;

                var transaction = new PurchaseTransaction
                {
                    PlayerId = player.PlayerId,
                    ItemId = item.ItemId,
                    ExpSpent = item.ExpCost,
                    PurchaseDate = DateTime.Now,
                    Notes = dto.Notes ?? $"{player.PlayerName} mua {item.ItemName}"
                };

                var inventory = new PlayerInventory
                {
                    PlayerId = player.PlayerId,
                    ItemId = item.ItemId,
                    Quantity = 1,
                    AcquiredDate = DateTime.Now,
                    AcquiredSource = "StorePurchase"
                };

                await _db.PurchaseTransactions.AddAsync(transaction);
                await _db.PlayerInventories.AddAsync(inventory);
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Mua item thành công";
                _response.Data = new
                {
                    transaction.TransactionId,
                    player.PlayerId,
                    player.PlayerName,
                    RemainingExp = player.ExpPoints,
                    PurchasedItem = item.ItemName,
                    ExpSpent = item.ExpCost
                };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }
    }
}
