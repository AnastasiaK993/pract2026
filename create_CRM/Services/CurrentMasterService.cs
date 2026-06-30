using create_CRM.Data;
using create_CRM.Models;
using Microsoft.EntityFrameworkCore;

namespace create_CRM.Services
{
    public class CurrentMasterService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentMasterService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetCurrentMasterId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return 0;
            }

            var master = _context.Masters.FirstOrDefault(m => m.IdentityUserId == userId);
            return master?.Id ?? 0;
        }

        public async Task<Master?> GetCurrentMasterAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return await _context.Masters.FirstOrDefaultAsync(m => m.IdentityUserId == userId);
        }
    }
}