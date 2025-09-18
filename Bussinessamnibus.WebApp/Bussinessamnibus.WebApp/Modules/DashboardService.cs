using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules
{
    public interface IDashboardService
    {
        Task<int> GetUnreadMessagesCountAsync();
        Task<List<Message>> GetUnreadMessagesAsync(int take = 5);
        Task<int> GetUpcomingEventsCountAsync();
        Task<List<CalendarEvent>> GetUpcomingEventsAsync(int take = 5);
        Task<int> GetRecentDocumentsCountAsync();
        Task<List<Document>> GetRecentDocumentsAsync(int take = 5);
    }

    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Document>> GetRecentDocumentsAsync(int take = 5)
        {
            return await _context.Documents.Where(x => x.ModifiedAt > DateTime.UtcNow.AddDays(-7)).Take(take).ToListAsync();
        }

        public async Task<int> GetRecentDocumentsCountAsync()
        {
            return await _context.Documents.CountAsync(x => x.ModifiedAt > DateTime.UtcNow.AddDays(-7));
        }

        public async Task<List<Message>> GetUnreadMessagesAsync(int take = 5)
        {
            return await _context.Messages.Where(x => !x.IsRead).Take(take).ToListAsync();
        }

        public async Task<int> GetUnreadMessagesCountAsync()
        {
            return await _context.Messages.CountAsync(x => !x.IsRead);
        }

        public async Task<List<CalendarEvent>> GetUpcomingEventsAsync(int take = 5)
        {
            return await _context.CalendarEvents.Where(x => x.Start > DateTime.UtcNow).Take(take).ToListAsync();
        }

        public async Task<int> GetUpcomingEventsCountAsync()
        {
            return await _context.CalendarEvents.CountAsync(x => x.Start > DateTime.UtcNow);
        }
    }
}
