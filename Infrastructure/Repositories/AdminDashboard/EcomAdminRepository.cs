using Common.Response;
using Core.Entities.AdminDashboard;
using Core.Interfaces.AdminDashboard;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Infrastructure.Repositories.AdminDashboard
    {
        public class DashboardRepository : IDashboardRepository
        {
            private readonly ApplicationDbContext _context;
            private readonly IDistributedCache _cache;

            public DashboardRepository(ApplicationDbContext context, IDistributedCache cache)
            {
                _context = context;
                _cache = cache;
            }

            public async Task<List<DashboardWidget>> GetDashboardLayoutAsync()
            {
                // Define a unique cache key
                string cacheKey = "Dashboard_Layout_V1";

                // 2. Try to get data from Redis first
                var cachedData = await _cache.GetStringAsync(cacheKey);
                if (!string.IsNullOrEmpty(cachedData) && cachedData.Length > 2)//"[]"
                {
                    // Cache Hit: Return data immediately without touching SQL
                    var cachedWidgets = JsonConvert.DeserializeObject<List<DashboardWidget>>(cachedData);
                    return cachedWidgets;


                }

                // 3. Cache Miss: Query the Database
                var today = DateTime.UtcNow;

            var widgets = await _context.DashboardWidgets
                .Where(w =>
                    // Only active widgets
                    w.IsActive == true &&
                    // Start date is null OR in the past
                    (w.ActiveFrom == null || w.ActiveFrom <= today) &&
                    // End date is null OR in the future
                    (w.ActiveTo == null || w.ActiveTo >= today)
                )
                .OrderBy(w => w.SortOrder).ToListAsync();

                // 4. Save to Redis for next time (Cache for 30 minutes)
                var cacheOptions = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                };

                await _cache.SetStringAsync(
                    cacheKey,
                    JsonConvert.SerializeObject(widgets),
                    cacheOptions
                );

               return widgets;
        }
        }
    }


