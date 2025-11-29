using System;
using Newtonsoft.Json;

namespace OMNIA.Models
{
    /// <summary>
    /// App version information from Supabase
    /// </summary>
    public class AppVersion
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; } = string.Empty;

        [JsonProperty("download_url")]
        public string DownloadUrl { get; set; } = string.Empty;

        [JsonProperty("release_notes")]
        public string? ReleaseNotes { get; set; }

        [JsonProperty("is_required")]
        public bool IsRequired { get; set; }

        [JsonProperty("released_at")]
        public DateTime ReleasedAt { get; set; }

        /// <summary>
        /// Parse version string to comparable Version object
        /// </summary>
        public System.Version? ParsedVersion => System.Version.TryParse(Version, out var v) ? v : null;
    }

    /// <summary>
    /// Result of checking for updates
    /// </summary>
    public class UpdateCheckResult
    {
        public bool UpdateAvailable { get; set; }
        public bool IsRequired { get; set; }
        public string CurrentVersion { get; set; } = string.Empty;
        public string? LatestVersion { get; set; }
        public string? DownloadUrl { get; set; }
        public string? ReleaseNotes { get; set; }
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// Store product
    /// </summary>
    public class StoreProduct
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty; // theme, subscription, addon

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("preview_url")]
        public string? PreviewUrl { get; set; }

        [JsonProperty("file_url")]
        public string? FileUrl { get; set; }

        [JsonProperty("is_active")]
        public bool IsActive { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        // Display helpers
        public string PriceDisplay => Price == 0 ? "Free" : $"${Price:F2}";
        public bool IsFree => Price == 0;
        public bool IsSubscription => Type == "subscription";
        public bool IsTheme => Type == "theme";
    }

    /// <summary>
    /// User purchase record
    /// </summary>
    public class Purchase
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonProperty("product_id")]
        public int ProductId { get; set; }

        [JsonProperty("stripe_payment_id")]
        public string? StripePaymentId { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("purchased_at")]
        public DateTime PurchasedAt { get; set; }
    }

    /// <summary>
    /// User session for analytics tracking
    /// </summary>
    public class UserSession
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonProperty("started_at")]
        public DateTime StartedAt { get; set; }

        [JsonProperty("ended_at")]
        public DateTime? EndedAt { get; set; }

        [JsonProperty("duration_minutes")]
        public int? DurationMinutes { get; set; }

        [JsonProperty("app_version")]
        public string? AppVersion { get; set; }

        [JsonProperty("platform")]
        public string? Platform { get; set; }

        [JsonProperty("os_info")]
        public string? OsInfo { get; set; }

        [JsonProperty("ip_country")]
        public string? IpCountry { get; set; }
    }

    /// <summary>
    /// Daily statistics for admin dashboard
    /// </summary>
    public class DailyStats
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("daily_active_users")]
        public int DailyActiveUsers { get; set; }

        [JsonProperty("new_signups")]
        public int NewSignups { get; set; }

        [JsonProperty("total_sessions")]
        public int TotalSessions { get; set; }
    }
}
