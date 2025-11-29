using System;
using Newtonsoft.Json;

namespace OMNIA.Models
{
    /// <summary>
    /// User profile data from Supabase
    /// </summary>
    public class UserProfile
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("display_name")]
        public string? DisplayName { get; set; }

        [JsonProperty("avatar_url")]
        public string? AvatarUrl { get; set; }

        [JsonProperty("subscription_tier")]
        public string SubscriptionTier { get; set; } = "free";

        [JsonProperty("subscription_expires_at")]
        public DateTime? SubscriptionExpiresAt { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("last_active_at")]
        public DateTime? LastActiveAt { get; set; }

        [JsonProperty("total_sessions")]
        public int TotalSessions { get; set; }

        // Computed properties
        public bool IsPro => SubscriptionTier == "pro" || SubscriptionTier == "premium";
        public bool IsPremium => SubscriptionTier == "premium";

        public bool IsSubscriptionActive =>
            IsPro && SubscriptionExpiresAt.HasValue && SubscriptionExpiresAt.Value > DateTime.UtcNow;

        public string DisplayNameOrUsername =>
            !string.IsNullOrEmpty(DisplayName) ? DisplayName :
            !string.IsNullOrEmpty(Username) ? Username : "User";
    }

    /// <summary>
    /// Authentication session data
    /// </summary>
    public class AuthSession
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("expires_at")]
        public long? ExpiresAt { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; } = "bearer";

        [JsonProperty("user")]
        public AuthUser? User { get; set; }

        public bool IsExpired => ExpiresAt.HasValue &&
            DateTimeOffset.FromUnixTimeSeconds(ExpiresAt.Value) < DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Supabase auth user data
    /// </summary>
    public class AuthUser
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [JsonProperty("email_confirmed_at")]
        public DateTime? EmailConfirmedAt { get; set; }

        public bool IsEmailConfirmed => EmailConfirmedAt.HasValue;
    }

    /// <summary>
    /// Auth response wrapper
    /// </summary>
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public AuthSession? Session { get; set; }
        public AuthUser? User { get; set; }
    }
}
