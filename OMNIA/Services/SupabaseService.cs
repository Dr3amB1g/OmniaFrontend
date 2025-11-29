using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    /// <summary>
    /// Core service for communicating with Supabase backend
    /// </summary>
    public class SupabaseService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private AuthSession? _currentSession;
        private UserProfile? _currentProfile;
        private int? _currentSessionId;
        private DateTime? _sessionStartTime;
        private bool _isDisposed;

        public event EventHandler<AuthSession?>? SessionChanged;
        public event EventHandler<UserProfile?>? ProfileChanged;

        public bool IsAuthenticated => _currentSession != null && !_currentSession.IsExpired;
        public AuthSession? CurrentSession => _currentSession;
        public UserProfile? CurrentProfile => _currentProfile;
        public AuthUser? CurrentUser => _currentSession?.User;

        // Constants for timeouts
        private const int HttpTimeoutSeconds = 30;
        private const int OAuthTimeoutMinutes = 5;
        private const int OAuthRedirectTimeoutSeconds = 30;

        public SupabaseService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(HttpTimeoutSeconds);
            _httpClient.DefaultRequestHeaders.Add("apikey", SupabaseConfig.AnonKey);
            LoadSessionFromStorage();
        }

        #region Authentication

        /// <summary>
        /// Sign up a new user with email and password
        /// </summary>
        public async Task<AuthResponse> SignUpAsync(string email, string password)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { email, password }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    $"{SupabaseConfig.AuthUrl}/signup",
                    content);

                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var session = JsonConvert.DeserializeObject<AuthSession>(json);
                    if (session?.AccessToken != null)
                    {
                        await SetSessionAsync(session);
                        return new AuthResponse { Success = true, Session = session, User = session.User };
                    }
                    // Email confirmation required
                    return new AuthResponse
                    {
                        Success = true,
                        ErrorMessage = "Please check your email to confirm your account."
                    };
                }
                else
                {
                    var error = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
                    var message = error?.ContainsKey("msg") == true ? error["msg"]?.ToString() :
                                  error?.ContainsKey("error_description") == true ? error["error_description"]?.ToString() :
                                  "Sign up failed";
                    return new AuthResponse { Success = false, ErrorMessage = message };
                }
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Sign in with email and password
        /// </summary>
        public async Task<AuthResponse> SignInAsync(string email, string password)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { email, password }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    $"{SupabaseConfig.AuthUrl}/token?grant_type=password",
                    content);

                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var session = JsonConvert.DeserializeObject<AuthSession>(json);
                    if (session != null)
                    {
                        await SetSessionAsync(session);
                        return new AuthResponse { Success = true, Session = session, User = session.User };
                    }
                    return new AuthResponse { Success = false, ErrorMessage = "Invalid response from server" };
                }
                else
                {
                    var error = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
                    var message = error?.ContainsKey("error_description") == true
                        ? error["error_description"]?.ToString()
                        : "Invalid email or password";
                    return new AuthResponse { Success = false, ErrorMessage = message };
                }
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Sign out the current user
        /// </summary>
        public async Task SignOutAsync()
        {
            try
            {
                if (_currentSession != null)
                {
                    using var request = new HttpRequestMessage(HttpMethod.Post, $"{SupabaseConfig.AuthUrl}/logout");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _currentSession.AccessToken);
                    await _httpClient.SendAsync(request);
                }
            }
            catch { }
            finally
            {
                await SetSessionAsync(null);
            }
        }

        /// <summary>
        /// Send password reset email
        /// </summary>
        public async Task<AuthResponse> ResetPasswordAsync(string email)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { email }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    $"{SupabaseConfig.AuthUrl}/recover",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    return new AuthResponse
                    {
                        Success = true,
                        ErrorMessage = "Password reset email sent. Check your inbox."
                    };
                }
                return new AuthResponse { Success = false, ErrorMessage = "Failed to send reset email" };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Sign in with Google OAuth - opens browser for authentication
        /// </summary>
        public Task<AuthResponse> SignInWithGoogleAsync() => SignInWithOAuthAsync("google");

        /// <summary>
        /// Sign in with any OAuth provider (google, discord, github, etc.)
        /// </summary>
        public async Task<AuthResponse> SignInWithOAuthAsync(string provider)
        {
            try
            {
                // Use a fixed port for OAuth callback - must match Google Cloud Console authorized redirect URI
                const int port = 8642;
                var listener = new HttpListener();
                var redirectUri = $"http://localhost:{port}/callback";

                listener.Prefixes.Add($"http://localhost:{port}/");
                listener.Start();

                // Build the OAuth URL
                var authUrl = $"{SupabaseConfig.AuthUrl}/authorize?" +
                    $"provider={provider}&" +
                    $"redirect_to={Uri.EscapeDataString(redirectUri)}";

                // Open browser for Google authentication
                Process.Start(new ProcessStartInfo
                {
                    FileName = authUrl,
                    UseShellExecute = true
                });

                // Wait for the callback (with timeout)
                var contextTask = listener.GetContextAsync();
                var timeoutTask = Task.Delay(TimeSpan.FromMinutes(OAuthTimeoutMinutes));

                var completedTask = await Task.WhenAny(contextTask, timeoutTask);

                if (completedTask == timeoutTask)
                {
                    listener.Stop();
                    return new AuthResponse { Success = false, ErrorMessage = "Google sign-in timed out" };
                }

                var context = await contextTask;
                var request = context.Request;
                var response = context.Response;

                // IMPORTANT: Extract all data from request BEFORE closing response/listener
                var rawUrl = request.RawUrl ?? "";
                var requestUrl = request.Url;
                var code = request.QueryString["code"];
                var error = request.QueryString["error"] ?? request.QueryString["error_description"];

                // Check if this is the initial callback (might have fragment) or the token POST
                var hasTokensInQuery = rawUrl.Contains("access_token=");
                System.Diagnostics.Debug.WriteLine($"OAuth: Initial request - rawUrl: {rawUrl}, hasTokens: {hasTokensInQuery}, code: {code}, error: {error}");

                // If no tokens yet, serve a page that extracts the hash fragment and redirects
                if (!hasTokensInQuery && string.IsNullOrEmpty(code) && string.IsNullOrEmpty(error))
                {
                    var extractorHtml = @"
                    <html>
                    <head>
                        <style>
                            body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                                   display: flex; justify-content: center; align-items: center; height: 100vh;
                                   margin: 0; background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%); color: white; }
                            .container { text-align: center; }
                            h1 { color: #FF6B35; margin-bottom: 16px; }
                            p { color: #a0a0a0; }
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <h1>Completing authentication...</h1>
                            <p>Please wait...</p>
                        </div>
                        <script>
                            // Extract hash fragment and redirect with it as query params
                            if (window.location.hash) {
                                var hash = window.location.hash.substring(1);
                                window.location.href = window.location.pathname + '?' + hash;
                            } else if (!window.location.search) {
                                document.querySelector('h1').textContent = 'Authentication Failed';
                                document.querySelector('p').textContent = 'No authentication data received. Please try again.';
                            }
                        </script>
                    </body>
                    </html>";

                    var extractorBuffer = System.Text.Encoding.UTF8.GetBytes(extractorHtml);
                    response.ContentLength64 = extractorBuffer.Length;
                    response.ContentType = "text/html";
                    await response.OutputStream.WriteAsync(extractorBuffer, 0, extractorBuffer.Length);
                    response.Close();

                    System.Diagnostics.Debug.WriteLine("OAuth: Waiting for second request with tokens...");

                    // Wait for the second request with tokens in query string (with timeout)
                    var secondContextTask = listener.GetContextAsync();
                    var secondTimeoutTask = Task.Delay(TimeSpan.FromSeconds(OAuthRedirectTimeoutSeconds));
                    var secondCompleted = await Task.WhenAny(secondContextTask, secondTimeoutTask);

                    if (secondCompleted == secondTimeoutTask)
                    {
                        listener.Stop();
                        return new AuthResponse { Success = false, ErrorMessage = "Authentication timed out - browser did not redirect" };
                    }

                    var secondContext = await secondContextTask;
                    var secondRequest = secondContext.Request;
                    var secondResponse = secondContext.Response;

                    // Extract data from second request
                    rawUrl = secondRequest.RawUrl ?? "";
                    requestUrl = secondRequest.Url;
                    code = secondRequest.QueryString["code"];
                    error = secondRequest.QueryString["error"] ?? secondRequest.QueryString["error_description"];
                    System.Diagnostics.Debug.WriteLine($"OAuth: Second request - rawUrl: {rawUrl}");

                    request = secondRequest;
                    response = secondResponse;
                }

                // Send success response to the browser
                var responseHtml = @"
                    <html>
                    <head>
                        <style>
                            body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
                                   display: flex; justify-content: center; align-items: center; height: 100vh;
                                   margin: 0; background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%); color: white; }
                            .container { text-align: center; }
                            h1 { color: #FF6B35; margin-bottom: 16px; }
                            p { color: #a0a0a0; }
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <h1>Authentication Successful!</h1>
                            <p>You can close this window and return to OMNIA.</p>
                        </div>
                    </body>
                    </html>";

                var buffer = System.Text.Encoding.UTF8.GetBytes(responseHtml);
                response.ContentLength64 = buffer.Length;
                response.ContentType = "text/html";
                await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                response.Close();
                listener.Stop();

                // Now process the extracted data (after listener is closed)

                // Check if we have the tokens in the URL (implicit flow)
                if (rawUrl.Contains("access_token=") || requestUrl?.Fragment?.Contains("access_token=") == true)
                {
                    // Extract the query string properly - use the Uri.Query property which correctly parses it
                    string queryString;
                    if (requestUrl?.Query?.Length > 1)
                    {
                        // Query property includes the '?' so trim it
                        queryString = requestUrl.Query.TrimStart('?');
                    }
                    else if (rawUrl.Contains("?"))
                    {
                        // Extract everything after the '?'
                        queryString = rawUrl.Substring(rawUrl.IndexOf('?') + 1);
                    }
                    else if (rawUrl.Contains("#"))
                    {
                        // Fragment case (shouldn't happen but handle it)
                        queryString = rawUrl.Substring(rawUrl.IndexOf('#') + 1);
                    }
                    else
                    {
                        queryString = "";
                    }

                    System.Diagnostics.Debug.WriteLine($"OAuth: Parsing query string: {queryString}");
                    var parameters = ParseQueryString(queryString);

                    if (parameters.TryGetValue("access_token", out var accessToken))
                    {
                        var session = new AuthSession
                        {
                            AccessToken = accessToken,
                            RefreshToken = parameters.GetValueOrDefault("refresh_token"),
                            ExpiresIn = int.TryParse(parameters.GetValueOrDefault("expires_in"), out var exp) ? exp : 3600,
                            TokenType = parameters.GetValueOrDefault("token_type", "bearer")
                        };

                        await SetSessionAsync(session);
                        await GetUserInfoAsync();

                        return new AuthResponse { Success = true, Session = _currentSession, User = _currentSession?.User };
                    }
                }

                // If we got a code, exchange it for tokens (authorization code flow)
                if (!string.IsNullOrEmpty(code))
                {
                    return await ExchangeCodeForSessionAsync(code, redirectUri);
                }

                // Check for error
                if (!string.IsNullOrEmpty(error))
                {
                    return new AuthResponse { Success = false, ErrorMessage = error };
                }

                return new AuthResponse { Success = false, ErrorMessage = "No authentication data received" };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, ErrorMessage = $"Google sign-in failed: {ex.Message}" };
            }
        }

        private async Task<AuthResponse> ExchangeCodeForSessionAsync(string code, string redirectUri)
        {
            try
            {
                // Use form-encoded content for authorization_code grant
                var formContent = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "authorization_code"),
                    new KeyValuePair<string, string>("code", code),
                    new KeyValuePair<string, string>("redirect_uri", redirectUri)
                });

                var response = await _httpClient.PostAsync(
                    $"{SupabaseConfig.AuthUrl}/token",
                    formContent);

                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var session = JsonConvert.DeserializeObject<AuthSession>(json);
                    if (session != null)
                    {
                        await SetSessionAsync(session);
                        return new AuthResponse { Success = true, Session = session, User = session.User };
                    }
                }

                // Log error for debugging
                System.Diagnostics.Debug.WriteLine($"Token exchange failed: {json}");
                return new AuthResponse { Success = false, ErrorMessage = $"Failed to exchange code: {json}" };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, ErrorMessage = ex.Message };
            }
        }

        private async Task GetUserInfoAsync()
        {
            if (_currentSession?.AccessToken == null) return;

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, $"{SupabaseConfig.AuthUrl}/user");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _currentSession.AccessToken);

                var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var user = JsonConvert.DeserializeObject<AuthUser>(json);
                    if (user != null && _currentSession != null)
                    {
                        _currentSession.User = user;
                        SaveSessionToStorage();
                    }
                }
            }
            catch { }
        }

        private static int FindAvailablePort()
        {
            var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }

        private static Dictionary<string, string> ParseQueryString(string query)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(query)) return result;

            foreach (var part in query.Split('&'))
            {
                var keyValue = part.Split('=');
                if (keyValue.Length == 2)
                {
                    result[Uri.UnescapeDataString(keyValue[0])] = Uri.UnescapeDataString(keyValue[1]);
                }
            }
            return result;
        }

        /// <summary>
        /// Refresh the current session
        /// </summary>
        public async Task<bool> RefreshSessionAsync()
        {
            if (_currentSession?.RefreshToken == null) return false;

            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { refresh_token = _currentSession.RefreshToken }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    $"{SupabaseConfig.AuthUrl}/token?grant_type=refresh_token",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var session = JsonConvert.DeserializeObject<AuthSession>(json);
                    if (session != null)
                    {
                        await SetSessionAsync(session);
                        return true;
                    }
                }
            }
            catch { }

            await SetSessionAsync(null);
            return false;
        }

        private async Task SetSessionAsync(AuthSession? session)
        {
            // End previous session if signing out
            if (session == null && _currentSessionId != null)
            {
                await EndSessionAsync();
            }

            _currentSession = session;
            SaveSessionToStorage();

            if (session != null)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", session.AccessToken);
                await LoadProfileAsync();

                // Start tracking new session
                await StartSessionAsync();
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
                _currentProfile = null;
                ProfileChanged?.Invoke(this, null);
            }

            SessionChanged?.Invoke(this, session);
        }

        #endregion

        #region Profile

        /// <summary>
        /// Load the current user's profile
        /// </summary>
        public async Task<UserProfile?> LoadProfileAsync()
        {
            if (_currentSession?.User?.Id == null) return null;

            try
            {
                var response = await _httpClient.GetAsync(
                    $"{SupabaseConfig.RestUrl}/profiles?id=eq.{_currentSession.User.Id}&select=*");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var profiles = JsonConvert.DeserializeObject<List<UserProfile>>(json);
                    _currentProfile = profiles?.Count > 0 ? profiles[0] : null;
                    ProfileChanged?.Invoke(this, _currentProfile);
                    return _currentProfile;
                }
            }
            catch { }

            return null;
        }

        /// <summary>
        /// Update the current user's profile
        /// </summary>
        public async Task<bool> UpdateProfileAsync(string? username = null, string? displayName = null)
        {
            if (_currentSession?.User?.Id == null) return false;

            try
            {
                var updates = new Dictionary<string, object>
                {
                    ["updated_at"] = DateTime.UtcNow.ToString("o")
                };

                if (username != null) updates["username"] = username;
                if (displayName != null) updates["display_name"] = displayName;

                var content = new StringContent(
                    JsonConvert.SerializeObject(updates),
                    Encoding.UTF8,
                    "application/json");

                using var request = new HttpRequestMessage(
                    HttpMethod.Patch,
                    $"{SupabaseConfig.RestUrl}/profiles?id=eq.{_currentSession.User.Id}");
                request.Content = content;
                request.Headers.Add("Prefer", "return=representation");

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    await LoadProfileAsync();
                    return true;
                }
            }
            catch { }

            return false;
        }

        #endregion

        #region Session Tracking

        /// <summary>
        /// Start a new user session (call on app startup when authenticated)
        /// </summary>
        public async Task<bool> StartSessionAsync()
        {
            if (_currentSession?.User?.Id == null) return false;

            try
            {
                _sessionStartTime = DateTime.UtcNow;

                var sessionData = new Dictionary<string, object>
                {
                    ["user_id"] = _currentSession.User.Id,
                    ["app_version"] = SupabaseConfig.CurrentAppVersion,
                    ["platform"] = "desktop",
                    ["os_info"] = Environment.OSVersion.ToString()
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(sessionData),
                    Encoding.UTF8,
                    "application/json");

                using var request = new HttpRequestMessage(HttpMethod.Post, $"{SupabaseConfig.RestUrl}/user_sessions");
                request.Content = content;
                request.Headers.Add("Prefer", "return=representation");

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var sessions = JsonConvert.DeserializeObject<List<UserSession>>(json);
                    if (sessions?.Count > 0)
                    {
                        _currentSessionId = sessions[0].Id;
                    }

                    // Update last_active_at and increment total_sessions
                    await UpdateLastActiveAsync(incrementSessions: true);
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"StartSession error: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// End the current session (call on app close or sign out)
        /// </summary>
        public async Task EndSessionAsync()
        {
            if (_currentSessionId == null || _sessionStartTime == null) return;

            try
            {
                var duration = (int)(DateTime.UtcNow - _sessionStartTime.Value).TotalMinutes;

                var updateData = new Dictionary<string, object>
                {
                    ["ended_at"] = DateTime.UtcNow.ToString("o"),
                    ["duration_minutes"] = duration
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(updateData),
                    Encoding.UTF8,
                    "application/json");

                using var request = new HttpRequestMessage(
                    HttpMethod.Patch,
                    $"{SupabaseConfig.RestUrl}/user_sessions?id=eq.{_currentSessionId}");
                request.Content = content;

                await _httpClient.SendAsync(request);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EndSession error: {ex.Message}");
            }
            finally
            {
                _currentSessionId = null;
                _sessionStartTime = null;
            }
        }

        /// <summary>
        /// Update last_active_at timestamp (call periodically or on activity)
        /// </summary>
        public async Task UpdateLastActiveAsync(bool incrementSessions = false)
        {
            if (_currentSession?.User?.Id == null) return;

            try
            {
                var updates = new Dictionary<string, object>
                {
                    ["last_active_at"] = DateTime.UtcNow.ToString("o"),
                    ["updated_at"] = DateTime.UtcNow.ToString("o")
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(updates),
                    Encoding.UTF8,
                    "application/json");

                using var request = new HttpRequestMessage(
                    HttpMethod.Patch,
                    $"{SupabaseConfig.RestUrl}/profiles?id=eq.{_currentSession.User.Id}");
                request.Content = content;

                await _httpClient.SendAsync(request);

                // Increment total_sessions separately using RPC or a second call
                if (incrementSessions)
                {
                    await IncrementTotalSessionsAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateLastActive error: {ex.Message}");
            }
        }

        /// <summary>
        /// Increment total_sessions counter using atomic server-side function
        /// </summary>
        private async Task IncrementTotalSessionsAsync()
        {
            if (_currentSession?.User?.Id == null) return;

            try
            {
                // Use atomic RPC call to prevent race conditions
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{SupabaseConfig.RestUrl}/rpc/increment_total_sessions");
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                await _httpClient.SendAsync(request);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"IncrementTotalSessions error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get user's session history
        /// </summary>
        public async Task<List<UserSession>> GetUserSessionsAsync(int limit = 10)
        {
            if (_currentSession?.User?.Id == null) return new List<UserSession>();

            try
            {
                var response = await _httpClient.GetAsync(
                    $"{SupabaseConfig.RestUrl}/user_sessions?user_id=eq.{_currentSession.User.Id}&order=started_at.desc&limit={limit}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UserSession>>(json) ?? new List<UserSession>();
                }
            }
            catch { }

            return new List<UserSession>();
        }

        #endregion

        #region Data Queries

        /// <summary>
        /// Get the latest app version
        /// </summary>
        public async Task<AppVersion?> GetLatestVersionAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"{SupabaseConfig.RestUrl}/app_versions?order=released_at.desc&limit=1");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var versions = JsonConvert.DeserializeObject<List<AppVersion>>(json);
                    return versions?.Count > 0 ? versions[0] : null;
                }
            }
            catch { }

            return null;
        }

        /// <summary>
        /// Get all available products
        /// </summary>
        public async Task<List<StoreProduct>> GetProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"{SupabaseConfig.RestUrl}/products?is_active=eq.true&order=created_at.desc");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<StoreProduct>>(json) ?? new List<StoreProduct>();
                }
            }
            catch { }

            return new List<StoreProduct>();
        }

        /// <summary>
        /// Get user's purchases
        /// </summary>
        public async Task<List<Purchase>> GetUserPurchasesAsync()
        {
            if (_currentSession?.User?.Id == null) return new List<Purchase>();

            try
            {
                var response = await _httpClient.GetAsync(
                    $"{SupabaseConfig.RestUrl}/purchases?user_id=eq.{_currentSession.User.Id}&order=purchased_at.desc");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Purchase>>(json) ?? new List<Purchase>();
                }
            }
            catch { }

            return new List<Purchase>();
        }

        #endregion

        #region Session Storage

        private const string SessionFileName = "session.json";

        private string GetSessionFilePath()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var omniaFolder = System.IO.Path.Combine(appData, "OMNIA");
            System.IO.Directory.CreateDirectory(omniaFolder);
            return System.IO.Path.Combine(omniaFolder, SessionFileName);
        }

        private void SaveSessionToStorage()
        {
            try
            {
                var path = GetSessionFilePath();
                if (_currentSession != null)
                {
                    var json = JsonConvert.SerializeObject(_currentSession);
                    // Encrypt with Windows DPAPI (user-specific encryption)
                    var plainBytes = Encoding.UTF8.GetBytes(json);
                    var encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
                    System.IO.File.WriteAllBytes(path, encryptedBytes);
                }
                else if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveSession error: {ex.Message}");
            }
        }

        private void LoadSessionFromStorage()
        {
            try
            {
                var path = GetSessionFilePath();
                if (System.IO.File.Exists(path))
                {
                    // Decrypt with Windows DPAPI
                    var encryptedBytes = System.IO.File.ReadAllBytes(path);
                    var plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                    var json = Encoding.UTF8.GetString(plainBytes);

                    var session = JsonConvert.DeserializeObject<AuthSession>(json);
                    if (session != null && !session.IsExpired)
                    {
                        _currentSession = session;
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", session.AccessToken);
                        // Load profile in background
                        _ = LoadProfileAsync();
                    }
                    else if (session != null)
                    {
                        // Try to refresh expired session
                        _currentSession = session;
                        _ = RefreshSessionAsync();
                    }
                }
            }
            catch (CryptographicException)
            {
                // Session file corrupted or from different user, delete it
                try
                {
                    var path = GetSessionFilePath();
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }
                catch { }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadSession error: {ex.Message}");
            }
        }

        #endregion

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            _httpClient.Dispose();
        }
    }
}
