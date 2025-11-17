// See https://aka.ms/new-console-template for more information

using TestYouTubeAPI;

var videoFolderPath = "../videos";
string[] playlistIds = ["PLvuZegQYHRk6Yz5w2vIyQm3iPuVGCHyCo", // side story
"PLvuZegQYHRk7IWLHsQOc1kSgTEY7_mS3p", // gameplay
"PLvuZegQYHRk4UO7iph6n-1pr74PfsDqwc"]; // main
var playlistId = playlistIds[2];
Console.WriteLine(playlistId);

// string[] extensions = [".mp4", ".mov"];
// var sortedfiles = Directory.GetFiles(videoFolderPath)
//     .Where(file => extensions.Contains(Path.GetExtension(file)))
//     .Order();
// foreach (var file in sortedfiles)
//     Console.WriteLine(Path.GetFileNameWithoutExtension(file));

await YouTubeManager.UploadsAsync(
    youTubeService: await YouTubeManager.GetYouTubeService(),
    videoFolderPath,
    playlistId
);

// await YouTubeManager.AddToPlaylistAsync(
//     await YouTubeManager.GetYouTubeService(),
//     videoId: "wAZRbTsrQgI",
//     playlistId: "PLvuZegQYHRk7IWLHsQOc1kSgTEY7_mS3p"
// );

// await YouTubeManager.UploadAsync(
//     youTubeService: await YouTubeManager.GetYouTubeService(),
//     videoPath: "../videos/Screen Recording 2025-06-24 at 01.22.32.mp4",
//     playlistId: playlistId
// );

// await YouTubeManager.GetYouTubeService();