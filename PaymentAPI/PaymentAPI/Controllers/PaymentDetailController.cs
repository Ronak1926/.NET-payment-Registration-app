using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentAPI.Models;

namespace PaymentAPI.Controllers
{
    public class MakePaymentRequest
    {
        public string CardNumber { get; set; } = "";
        public decimal Amount { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentDetailController : ControllerBase
    {
        private readonly PaymentDetailContext _context;

        public PaymentDetailController(PaymentDetailContext context)
        {
            _context = context;
        }

        // GET: api/PaymentDetail
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDetail>>> GetPaymentDetails()
        {
          if (_context.PaymentDetails == null)
          {
              return NotFound();
          }
            var userId = GetUserId();
            return await _context.PaymentDetails
                .Where(x => x.UserId == userId && !x.IsDeleted)
                .ToListAsync();
        }

        // GET: api/PaymentDetail/deleted
        [HttpGet("deleted")]
        public async Task<ActionResult<IEnumerable<PaymentDetail>>> GetDeletedPaymentDetails()
        {
            if (_context.PaymentDetails == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            return await _context.PaymentDetails
                .Where(x => x.UserId == userId && x.IsDeleted)
                .OrderByDescending(x => x.DeletedAtUtc)
                .ToListAsync();
        }

        // GET: api/PaymentDetail/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDetail>> GetPaymentDetail(int id)
        {
          if (_context.PaymentDetails == null)
          {
              return NotFound();
          }
            var userId = GetUserId();
            var paymentDetail = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && !x.IsDeleted);

            if (paymentDetail == null)
            {
                return NotFound();
            }

            return paymentDetail;
        }

        // PUT: api/PaymentDetail/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPaymentDetail(int id, PaymentDetail paymentDetail)
        {
            if (id != paymentDetail.PaymentDetailId)
            {
                return BadRequest();
            }

            if (paymentDetail.Balance < 0)
            {
                return BadRequest("Balance cannot be negative.");
            }

            var userId = GetUserId();
            var existing = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && !x.IsDeleted);

            if (existing == null)
            {
                return NotFound();
            }

            existing.CardOwnerName = paymentDetail.CardOwnerName;
            existing.CardNumber = paymentDetail.CardNumber;
            existing.ExpirationDate = paymentDetail.ExpirationDate;
            existing.SecurityCode = paymentDetail.SecurityCode;
            existing.Balance = paymentDetail.Balance;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PaymentDetailExists(id, userId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && !x.IsDeleted).ToListAsync());
        }

        // POST: api/PaymentDetail/5/pay
        [HttpPost("{id}/pay")]
        public async Task<IActionResult> MakePayment(int id, MakePaymentRequest request)
        {
            if (_context.PaymentDetails == null)
            {
                return NotFound();
            }

            if (request.Amount <= 0)
            {
                return BadRequest("Amount must be greater than 0.");
            }

            var userId = GetUserId();
            var paymentDetail = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && !x.IsDeleted);

            if (paymentDetail == null)
            {
                return NotFound();
            }

            if (!string.Equals(paymentDetail.CardNumber?.Trim(), request.CardNumber?.Trim(), StringComparison.Ordinal))
            {
                return BadRequest("Card number does not match.");
            }

            if (paymentDetail.Balance - request.Amount < 0)
            {
                return BadRequest("Insufficient balance.");
            }

            paymentDetail.Balance -= request.Amount;
            await _context.SaveChangesAsync();

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && !x.IsDeleted).ToListAsync());
        }

        // POST: api/PaymentDetail
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PaymentDetail>> PostPaymentDetail(PaymentDetail paymentDetail)
        {
          if (_context.PaymentDetails == null)
          {
              return Problem("Entity set 'PaymentDetailContext.PaymentDetails'  is null.");
          }

            if (paymentDetail.Balance < 0)
            {
                return BadRequest("Balance cannot be negative.");
            }
            var userId = GetUserId();
            paymentDetail.UserId = userId;
            paymentDetail.IsDeleted = false;
            paymentDetail.DeletedAtUtc = null;

            _context.PaymentDetails.Add(paymentDetail);
            await _context.SaveChangesAsync();

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && !x.IsDeleted).ToListAsync());
        }

        // DELETE: api/PaymentDetail/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaymentDetail(int id)
        {
            if (_context.PaymentDetails == null)
            {
                return NotFound();
            }
            var userId = GetUserId();
            var paymentDetail = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && !x.IsDeleted);
            if (paymentDetail == null)
            {
                return NotFound();
            }

            paymentDetail.IsDeleted = true;
            paymentDetail.DeletedAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && !x.IsDeleted).ToListAsync());
        }

        // POST: api/PaymentDetail/5/restore
        [HttpPost("{id}/restore")]
        public async Task<IActionResult> RestorePaymentDetail(int id)
        {
            if (_context.PaymentDetails == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var paymentDetail = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && x.IsDeleted);

            if (paymentDetail == null)
            {
                return NotFound();
            }

            paymentDetail.IsDeleted = false;
            paymentDetail.DeletedAtUtc = null;
            await _context.SaveChangesAsync();

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && x.IsDeleted).ToListAsync());
        }

        // DELETE: api/PaymentDetail/5/hard
        [HttpDelete("{id}/hard")]
        public async Task<IActionResult> HardDeletePaymentDetail(int id)
        {
            if (_context.PaymentDetails == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var paymentDetail = await _context.PaymentDetails
                .FirstOrDefaultAsync(x => x.PaymentDetailId == id && x.UserId == userId && x.IsDeleted);

            if (paymentDetail == null)
            {
                return NotFound();
            }

            _context.PaymentDetails.Remove(paymentDetail);
            await _context.SaveChangesAsync();

            return Ok(await _context.PaymentDetails.Where(x => x.UserId == userId && x.IsDeleted).ToListAsync());
        }

        private int GetUserId()
        {
            var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idValue, out var userId))
            {
                throw new InvalidOperationException("Invalid user id in token.");
            }
            return userId;
        }

        private bool PaymentDetailExists(int id, int userId)
        {
            return (_context.PaymentDetails?.Any(e => e.PaymentDetailId == id && e.UserId == userId && !e.IsDeleted)).GetValueOrDefault();
        }
    }
}
