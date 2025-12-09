
using Microsoft.Extensions.Caching.Memory;
using GitHubService.Services;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GitHubService.Services
{
    // ההנחה היא ש-PortfolioItemDto הוגדר כ-public
    public class PortfolioCacheDecorator : IPortfolioService
    {
        private readonly IPortfolioService _inner;
        private readonly IMemoryCache _cache;
        private readonly GitHubClient _client;
        private readonly string _username;

        private const string CacheKey = "portfolio_data";
        private const string LastFetchTimeKey = "portfolio_last_fetch_time";

        // מקבל את GitHubClientService כדי לגשת ל-Client ול-Username
        public PortfolioCacheDecorator(IPortfolioService inner,
                                       IMemoryCache cache,
                                       GitHubClientService githubClientService)
        {
            _inner = inner;
            _cache = cache;
            _client = githubClientService.Client;
            _username = githubClientService.Username;
        }

        public async Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync()
        {
            // 1. בדיקת ה-Cache וזמן השליפה האחרון
            if (_cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime))
            {
                // שלב האתגר: בדיקה אם נתונים טריים באמצעות PushedAt

                // א. שליפת כל הרפוזיטורים של המשתמש כדי לבדוק את זמן ה-Push האחרון
                var allRepos = await _client.Repository.GetAllForUser(_username);

                // ב. מציאת הרפוזיטורי עם ה-Push הכי חדש
                var latestPushedRepo = allRepos
                    .OrderByDescending(r => r.PushedAt) // סידור לפי זמן ה-Push האחרון
                    .FirstOrDefault();

                // ג. השוואה: אם יש רפוזיטורי וזמן ה-Push שלו חדש יותר מזמן השליפה האחרון
                if (latestPushedRepo != null && latestPushedRepo.PushedAt.HasValue && latestPushedRepo.PushedAt.Value > lastFetchTime)
                {
                    // הנתונים אינם טריים - נקה את ה-Cache
                    _cache.Remove(CacheKey);
                    // הקריאה תמשיך לשלב 2 כדי לשלוף נתונים חדשים
                }
                else
                {
                    // אם הנתונים ב-Cache וגם לא הייתה פעילות חדשה, החזר מה-Cache
                    if (_cache.TryGetValue(CacheKey, out IEnumerable<PortfolioItemDto> cachedData))
                    {
                        return cachedData;
                    }
                }
            }

            // שלב 2: שליפת נתונים חדשים (אם אין Cache או אם הקאש נוקה)
            var data = await _inner.GetPortfolioAsync();

            // שלב 3: שמירה ב-Cache ועדכון חותמת הזמן
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // שמירה למקסימום שעה

            _cache.Set(CacheKey, data, cacheEntryOptions);
            _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow, cacheEntryOptions);

            return data;
        }

        // חובה ליישם את מתודת החיפוש (הדקורייטור רק מעביר אותה לשירות הפנימי)
        public Task<IEnumerable<PortfolioItemDto>> SearchRepositoriesAsync(
            string repoName = null,
            string language = null,
            string username = null)
        {
            // אין צורך ב-Caching לחיפוש, רק העברה לשירות הליבה
            return _inner.SearchRepositoriesAsync(repoName, language, username);
        }
    }
}





//using Microsoft.Extensions.Caching.Memory;
//using GitHubService.Services;
//using Octokit; // דרוש לשימוש ב-Activity

//namespace GitHubService.Services
//{
//    public class PortfolioCacheDecorator : IPortfolioService
//    {
//        private readonly IPortfolioService _inner;
//        private readonly IMemoryCache _cache;
//        private readonly GitHubClient _client; // נצטרך את ה-Client כדי לבדוק פעילות
//        private readonly string _username; // נצטרך את שם המשתמש

//        private const string CacheKey = "portfolio_data";
//        private const string LastFetchTimeKey = "portfolio_last_fetch_time";

//        // מקבל את ה-GitHubClientService כדי לגשת ל-Client ול-Username
//        public PortfolioCacheDecorator(IPortfolioService inner,
//                                       IMemoryCache cache,
//                                       GitHubClientService githubClientService)
//        {
//            _inner = inner;
//            _cache = cache;
//            _client = githubClientService.Client;
//            _username = githubClientService.Username;
//        }

//        public async Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync() // שימוש ב-DTO
//        {
//            // 1. נסה לשלוף את זמן השליפה האחרון
//            if (_cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime))
//            {
//                // 2. בדוק אם הייתה פעילות מאז השליפה
//                var options = new ApiOptions { PageSize = 1, PageCount = 1 };
//                // שלוף את האירוע האחרון של המשתמש
//                // דורש הרשאות מהטוקן
//                var events = await _client.Activity.Events.GetAllUserPublicEvents(_username, options);
//                var latestActivity = events.FirstOrDefault();

//                // אם יש אירוע פעילות והוא חדש יותר מזמן השליפה האחרון
//                if (latestActivity != null && latestActivity.CreatedAt > lastFetchTime)
//                {
//                    // נקה את הנתונים ב-Cache - הנתונים לא טריים
//                    _cache.Remove(CacheKey);
//                    // נמשיך הלאה כדי לשלוף נתונים חדשים
//                }
//                else
//                {
//                    // אם הנתונים ב-Cache וגם לא הייתה פעילות חדשה, החזר מה-Cache
//                    if (_cache.TryGetValue(CacheKey, out IEnumerable<PortfolioItemDto> cachedData))
//                    {
//                        return cachedData;
//                    }
//                }
//            }

//            // שלוף נתונים חדשים
//            var data = await _inner.GetPortfolioAsync();

//            // שמור את הנתונים החדשים ואת חותמת הזמן
//            var cacheEntryOptions = new MemoryCacheEntryOptions()
//                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // שמור את הנתונים עד שעה

//            _cache.Set(CacheKey, data, cacheEntryOptions);
//            // חשוב: שמור את חותמת הזמן ב-Cache כדי לבדוק אותה בפעם הבאה
//            _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow, cacheEntryOptions);

//            return data;
//        }

//        // בתוך PortfolioCacheDecorator.cs

//        public Task<IEnumerable<PortfolioItemDto>> SearchRepositoriesAsync(
//            string repoName = null,
//            string language = null,
//            string username = null)
//        {
//            // פשוט מעביר את הקריאה למימוש הליבה (אין צורך ב-Caching לחיפוש)
//            return _inner.SearchRepositoriesAsync(repoName, language, username);
//        }
//    }
//}