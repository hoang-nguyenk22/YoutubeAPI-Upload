using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Util.Store;

namespace TestYouTubeAPI;
public class YouTubeAuth
{
    public static string GetCodeUrl(string clientId, string[] scopes, string redirect_uri)
    {
        return "https://accounts.google.com/o/oauth2/v2/auth?" +
            "response_type=code&" +
            "access_type=offline&" +
            $"scope={string.Join("%20",scopes)}&" +
            $"redirect_uri={redirect_uri}&" +
            $"client_id={clientId}"
        ;
    }
    public static string GetUserAuthorizationCode()
    {
        Console.WriteLine("Enter this url in browser to get authorization code:");
        Console.WriteLine(GetCodeUrl(Env.ClientId, Env.Scopes, Env.RedirectUri));
        Console.Write("Enter authorization code: ");
        return Console.ReadLine() ?? throw new InvalidOperationException("Code Is Null. PLease Try Again");
    }

    public static async Task<UserCredential> GetCredential()
    {
        var clientSecrets = new ClientSecrets
        {
            ClientId = Env.ClientId,
            ClientSecret = Env.ClientSecret
        };
        var flow = new GoogleAuthorizationCodeFlow(initializer: new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = clientSecrets,
            Scopes = Env.Scopes,
            DataStore = new FileDataStore("YT_AUTH")
        });
        TokenResponse tokenResponse;
        try
        {
            // if refresh token already available (from last login)
            var refresh_token = await Env.GetTokenAsync();
            tokenResponse = new TokenResponse
            {
                RefreshToken = refresh_token
            };
        }
        catch (FileNotFoundException e) // refresh token not available
        {
            // if (e.FileName != $"{Directory.GetCurrentDirectory()}/{Env.TokenFile}") throw;
            if (Path.GetFileName(e.FileName) != Env.TokenFile) throw; // if file name is different from token file name
            tokenResponse = await flow.ExchangeCodeForTokenAsync(
                userId: "user",
                code: GetUserAuthorizationCode(), // login for refresh token
                redirectUri: Env.RedirectUri,
                CancellationToken.None
            );
            await File.WriteAllTextAsync(Env.TokenFile, tokenResponse.RefreshToken);
        }
        return new UserCredential(flow, "user", token: tokenResponse);
    }
}