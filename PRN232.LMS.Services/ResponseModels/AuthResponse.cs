namespace PRN232.LMS.Services.ResponseModels;

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; } // seconds
    public string Role { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}
