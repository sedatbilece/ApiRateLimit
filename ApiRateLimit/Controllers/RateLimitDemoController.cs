using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ApiRateLimit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RateLimitDemoController : ControllerBase
    {
        /// <summary>
        /// Fixed Window Rate Limiting - 1 dakikada max 10 istek
        /// </summary>
        [HttpGet("fixed")]
        [EnableRateLimiting("fixed")]
        public IActionResult FixedWindowEndpoint()
        {
            return Ok(new
            {
                Policy = "Fixed Window",
                Description = "1 dakikada maksimum 10 istek",
                Timestamp = DateTime.Now,
                Message = "Bu endpoint fixed window rate limiting kullanıyor."
            });
        }

        /// <summary>
        /// Sliding Window Rate Limiting - 1 dakikada max 20 istek (daha yumuşak geçiş)
        /// </summary>
        [HttpGet("sliding")]
        [EnableRateLimiting("sliding")]
        public IActionResult SlidingWindowEndpoint()
        {
            return Ok(new
            {
                Policy = "Sliding Window",
                Description = "1 dakikada maksimum 20 istek (4 segment)",
                Timestamp = DateTime.Now,
                Message = "Bu endpoint sliding window rate limiting kullanıyor."
            });
        }

        /// <summary>
        /// Token Bucket Rate Limiting - Burst trafiğe izin verir
        /// </summary>
        [HttpGet("token")]
        [EnableRateLimiting("token")]
        public IActionResult TokenBucketEndpoint()
        {
            return Ok(new
            {
                Policy = "Token Bucket",
                Description = "100 token limiti, 10 saniyede 10 token yenilenir",
                Timestamp = DateTime.Now,
                Message = "Bu endpoint token bucket rate limiting kullanıyor."
            });
        }

        /// <summary>
        /// Concurrency Rate Limiting - Maksimum 5 eşzamanlı istek
        /// </summary>
        [HttpGet("concurrent")]
        [EnableRateLimiting("concurrent")]
        public async Task<IActionResult> ConcurrencyEndpoint()
        {
            // Yavaş işlem simülasyonu - eşzamanlılık testini görmek için
            await Task.Delay(2000);

            return Ok(new
            {
                Policy = "Concurrency",
                Description = "Maksimum 5 eşzamanlı istek",
                Timestamp = DateTime.Now,
                Message = "Bu endpoint concurrency rate limiting kullanıyor (2 sn delay)."
            });
        }

        /// <summary>
        /// Rate Limiting olmayan endpoint
        /// </summary>
        [HttpGet("unlimited")]
        [DisableRateLimiting]
        public IActionResult UnlimitedEndpoint()
        {
            return Ok(new
            {
                Policy = "Yok",
                Description = "Rate limiting uygulanmıyor",
                Timestamp = DateTime.Now,
                Message = "Bu endpoint rate limit dışında bırakılmış."
            });
        }

        /// <summary>
        /// Health check endpoint - Rate limiting yok
        /// </summary>
        [HttpGet("health")]
        [DisableRateLimiting]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.Now
            });
        }

        /// <summary>
        /// Rate limit test - Hızlıca çağırarak limiti test edin
        /// </summary>
        [HttpGet("test/{count:int}")]
        [EnableRateLimiting("fixed")]
        public IActionResult TestRateLimit(int count)
        {
            return Ok(new
            {
                RequestNumber = count,
                Policy = "Fixed Window (10 req/min)",
                Timestamp = DateTime.Now,
                Message = $"İstek #{count} başarılı! 10'dan fazla istek atarsanız 429 hatası alırsınız."
            });
        }
    }
}
