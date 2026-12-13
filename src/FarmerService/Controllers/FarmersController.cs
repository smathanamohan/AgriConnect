using FarmerService.Data;
using FarmerService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]   // every call needs the JWT issued by the Admin service
    public class FarmersController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public FarmersController(FarmerDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFarmers()
        {
            var farmers = await _context.Farmers
    .Select(f => new
    {
        f.FarmerId,
        f.FullName,
        f.Email,
        f.PhoneNumber,
        f.Address,
        f.CreatedAt
    })
    .ToListAsync();

            return Ok(farmers);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> AddFarmer(Farmer farmer)
        {
            var emailExists = await _context.Farmers
    .AnyAsync(f => f.Email == farmer.Email);

            if (emailExists)
            {
                return BadRequest("This email is already registered.");
            }


            var passwordHasher = new PasswordHasher<Farmer>();

            farmer.PasswordHash = passwordHasher.HashPassword(
                farmer,
                farmer.PasswordHash
            );

            _context.Farmers.Add(farmer);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                farmer.FarmerId,
                farmer.FullName,
                farmer.Email,
                farmer.PhoneNumber,
                farmer.Address,
                farmer.CreatedAt
            });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(FarmerLogin login)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Email == login.Email);

            if (farmer == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var passwordHasher = new PasswordHasher<Farmer>();

            var result = passwordHasher.VerifyHashedPassword(
                farmer,
                farmer.PasswordHash,
                login.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password.");
            }

            return Ok(new
            {
                farmer.FarmerId,
                farmer.FullName,
                farmer.Email,
                farmer.PhoneNumber,
                farmer.Address
            });
        }

        [HttpPost("requests")]
        public async Task<IActionResult> AddRequest(FarmerRequest request)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == request.FarmerId);

            if (!farmerExists)
            {
                return BadRequest("Farmer not found.");
            }

            if (request.Quantity <= 0 ||
                string.IsNullOrWhiteSpace(request.ItemName) ||
                string.IsNullOrWhiteSpace(request.Unit) ||
                string.IsNullOrWhiteSpace(request.DeliveryLocation))
            {
                return BadRequest("Please provide valid request details.");
            }

            request.Status = "Pending";

            _context.FarmerRequests.Add(request);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                request.RequestId,
                request.FarmerId,
                request.ItemName,
                request.Quantity,
                request.Unit,
                request.DeliveryLocation,
                request.PreferredDate,
                request.Status
            });
        }

        [HttpGet("requests/{farmerId}")]
        public async Task<IActionResult> GetFarmerRequests(int farmerId)
        {
            var requests = await _context.FarmerRequests
                .Where(r => r.FarmerId == farmerId)
                .ToListAsync();

            return Ok(requests);
        }


        [HttpPut("requests/{requestId}")]
        public async Task<IActionResult> UpdateRequest(int requestId, FarmerRequest updatedRequest)
        {
            var request = await _context.FarmerRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == requestId &&
                    r.FarmerId == updatedRequest.FarmerId);

            if (request == null)
            {
                return NotFound("Farmer request not found.");
            }

            if (request.Status != "Pending")
            {
                return BadRequest("Only pending requests can be updated.");
            }

            if (updatedRequest.Quantity <= 0 ||
                string.IsNullOrWhiteSpace(updatedRequest.ItemName) ||
                string.IsNullOrWhiteSpace(updatedRequest.Unit) ||
                string.IsNullOrWhiteSpace(updatedRequest.DeliveryLocation))
            {
                return BadRequest("Please provide valid request details.");
            }

            request.ItemName = updatedRequest.ItemName;
            request.Quantity = updatedRequest.Quantity;
            request.Unit = updatedRequest.Unit;
            request.DeliveryLocation = updatedRequest.DeliveryLocation;
            request.PreferredDate = updatedRequest.PreferredDate;

            await _context.SaveChangesAsync();

            return Ok("Supply request updated successfully.");
        }


        [HttpDelete("requests/{requestId}")]
        public async Task<IActionResult> DeleteRequest(int requestId, [FromQuery] int farmerId)
        {
            var request = await _context.FarmerRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == requestId &&
                    r.FarmerId == farmerId);

            if (request == null)
            {
                return NotFound("Farmer request not found.");
            }

            if (request.Status != "Pending")
            {
                return BadRequest("Only pending requests can be deleted.");
            }

            _context.FarmerRequests.Remove(request);

            await _context.SaveChangesAsync();

            return Ok("Supply request deleted successfully.");
        }


        [HttpPost("crops")]
        public async Task<IActionResult> AddCropListing(CropListing crop)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == crop.FarmerId);

            if (!farmerExists)
            {
                return BadRequest("Farmer not found.");
            }

            if (crop.Quantity <= 0 ||
                string.IsNullOrWhiteSpace(crop.CropName) ||
                string.IsNullOrWhiteSpace(crop.Unit) ||
                string.IsNullOrWhiteSpace(crop.Location))
            {
                return BadRequest("Please provide valid crop details.");
            }


            crop.ListedDate = DateTime.Now;

            _context.CropListings.Add(crop);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                crop.CropListingId,
                crop.FarmerId,
                crop.CropName,
                crop.Quantity,
                crop.Unit,
                crop.PricePerUnit,
                crop.Location,
                crop.Description,
                crop.ListedDate,
            });
        }

        [HttpGet("crops/{farmerId}")]
        public async Task<IActionResult> GetFarmerCrops(int farmerId)

        {
            var crops = await _context.CropListings
                .Where(c => c.FarmerId == farmerId)
                .ToListAsync();

            return Ok(crops);
        }


        [HttpPut("crops/{cropListingId}")]
        public async Task<IActionResult> UpdateCrop(int cropListingId, CropListing updatedCrop)
        {
            var crop = await _context.CropListings
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == cropListingId &&
                    c.FarmerId == updatedCrop.FarmerId);

            if (crop == null)
            {
                return NotFound("Crop listing not found.");
            }

            if (updatedCrop.Quantity <= 0 ||
                updatedCrop.PricePerUnit < 0 ||
                string.IsNullOrWhiteSpace(updatedCrop.CropName) ||
                string.IsNullOrWhiteSpace(updatedCrop.Unit) ||
                string.IsNullOrWhiteSpace(updatedCrop.Location))
            {
                return BadRequest("Please provide valid crop details.");
            }

            crop.CropName = updatedCrop.CropName;
            crop.Quantity = updatedCrop.Quantity;
            crop.Unit = updatedCrop.Unit;
            crop.PricePerUnit = updatedCrop.PricePerUnit;
            crop.Location = updatedCrop.Location;
            crop.Description = updatedCrop.Description;

            await _context.SaveChangesAsync();

            return Ok("Crop listing updated successfully.");
        }


        [HttpDelete("crops/{cropListingId}")]
        public async Task<IActionResult> DeleteCrop(int cropListingId, [FromQuery] int farmerId)
        {
            var crop = await _context.CropListings
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == cropListingId &&
                    c.FarmerId == farmerId);

            if (crop == null)
            {
                return NotFound("Crop listing not found.");
            }

            _context.CropListings.Remove(crop);

            await _context.SaveChangesAsync();

            return Ok("Crop listing deleted successfully.");
        }


        [HttpPost("orders")]
        public async Task<IActionResult> ConfirmOrder(Order order)
        {
            var request = await _context.FarmerRequests
                .FirstOrDefaultAsync(r =>
                    r.RequestId == order.RequestId &&
                    r.FarmerId == order.FarmerId);

            if (request == null)
            {
                return BadRequest("Farmer request not found.");
            }

            if (order.TotalAmount < 0 ||
                string.IsNullOrWhiteSpace(order.DeliveryAddress))
            {
                return BadRequest("Please provide valid order details.");
            }
            var orderExists = await _context.Orders.AnyAsync(o => o.RequestId == order.RequestId);

            if (orderExists)
            {
                return BadRequest("An order already exists for this request.");
            }

            order.OrderDate = DateTime.Now;
            order.OrderStatus = "Confirmed";

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                order.OrderId,
                order.FarmerId,
                order.RequestId,
                order.OrderDate,
                order.TotalAmount,
                order.OrderStatus,
                order.DeliveryAddress
            });
        }


        [HttpGet("orders/{farmerId}")]
        public async Task<IActionResult> GetFarmerOrders(int farmerId)
        {
            var orders = await _context.Orders
                .Where(o => o.FarmerId == farmerId)
                .ToListAsync();

            return Ok(orders);
        }

    }
}