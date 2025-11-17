using Google.Apis.YouTube.v3;

namespace TestYouTubeAPI;
class Env
{
    public static string ClientId => Environment.GetEnvironmentVariable("GOOGLE_OAUTH_CLIENT_ID")
    ?? throw new InvalidOperationException("GOOGLE CLIENT ID NOT FOUND");
    public static string ClientSecret => Environment.GetEnvironmentVariable("GOOGLE_OAUTH_CLIENT_SECRET")
    ?? throw new InvalidOperationException("GOOGLE CLIENT SECRET NOT FOUND");
    public static string[] Scopes => [
        YouTubeService.Scope.YoutubeUpload,
        YouTubeService.ScopeConstants.YoutubepartnerChannelAudit,
        YouTubeService.Scope.YoutubeForceSsl
    ];
    public static string RedirectUri => "http://localhost";
    public static string TokenFile => "refresh_token.txt";
    public static async Task<string> GetTokenAsync()
    {
        try { return await File.ReadAllTextAsync(TokenFile); }
        catch (OperationCanceledException)
        {
            if (!File.Exists(TokenFile)) throw new FileNotFoundException("Token File Not Found", fileName: TokenFile);
            throw;
        }
    }
}