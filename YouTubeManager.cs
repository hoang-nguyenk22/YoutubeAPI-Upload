// using System.Net.Sockets;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;

namespace TestYouTubeAPI;

public class YouTubeManager
{
    public static async Task ListChannels(YouTubeService youTubeService)
    {
        var channel_req = youTubeService.Channels.List("snippet");
        channel_req.Mine = true;
        var channelListResponse = await channel_req.ExecuteAsync();
        foreach (var channel in channelListResponse.Items)
        {
            Console.WriteLine("Channel " + channel.Snippet.Title);
        }
    }

    public static async Task<YouTubeService> GetYouTubeService()
    {
        return new YouTubeService(new Google.Apis.Services.BaseClientService.Initializer
        {
            HttpClientInitializer = await YouTubeAuth.GetCredential(),
            ApplicationName = "YouTube Uploader"
        });
    }
    public static async Task UploadsAsync(YouTubeService youTubeService, string videoFolderPath, string playlistId)
    {
        string[] extensions = [".mp4", ".mov"];
        var videoPaths = Directory.GetFiles(videoFolderPath)
            .Where(file => extensions.Contains(Path.GetExtension(file)))
            .Order();
        foreach (var videoPath in videoPaths)
        {
            await UploadAsync(youTubeService, videoPath, playlistId);
        }
    }
    public static async Task UploadAsync(YouTubeService youTubeService, string videoPath, string? playlistId)
    {
        var title = Path.GetFileNameWithoutExtension(videoPath);
        Console.WriteLine(title);
        // return;
        var video = new Video
        {
            Snippet = new VideoSnippet
            {
                Title = title
            },
            Status = new VideoStatus
            {
                PrivacyStatus = "private"
            }
        };
        var video_req = youTubeService.Videos.Insert(
            video, "snippet,status",
            stream: new FileStream(videoPath, FileMode.Open),
            contentType: "video/*"
        );
        video_req.ProgressChanged += async progress =>
        {
            // Console.WriteLine($"{progress.Status}: {progress.BytesSent} byte sent");
            if (progress.Status == Google.Apis.Upload.UploadStatus.Failed)
            {
                Console.WriteLine($"Upload failed: {progress.Exception}");
                Console.WriteLine("Attempt to try again");
                video_req.ContentStream.Position = 0;
                await video_req.UploadAsync();
                // if (
                //     progress.Exception is HttpRequestException &&
                //     progress.Exception.InnerException is SocketException socketException &&
                //     socketException.ErrorCode == 11 // Resource temporary unavailable
                // ) { Console.WriteLine("Correct Exception"); } // retry
            }
            else if (progress.Status == Google.Apis.Upload.UploadStatus.Completed)
            {
                Console.WriteLine($"Upload Completed! Sent {progress.BytesSent} Byte");
                video_req.ContentStream.Close();
            }
        }
            ;
        if (playlistId != null) video_req.ResponseReceived += async vid => await AddToPlaylistAsync(youTubeService, vid.Id, playlistId);
        await video_req.UploadAsync();
    }
    public static async Task AddToPlaylistAsync(YouTubeService youTubeService, string videoId, string playlistId)
    {
        var playlistItem = new PlaylistItem
        {
            Snippet = new PlaylistItemSnippet
            {
                PlaylistId = playlistId,
                ResourceId = new ResourceId
                {
                    Kind = "youtube#video",
                    VideoId = videoId
                }
            }
        };
        var playlist_req = youTubeService.PlaylistItems.Insert(playlistItem, "snippet");
        await playlist_req.ExecuteAsync();
    }
}