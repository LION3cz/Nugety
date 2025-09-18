using YoutubeExplode;
using YoutubeExplode.Converter;



var youtube = new YoutubeClient();

var videoUrl = "https://www.youtube.com/watch?v=Eny5FhZjZxo";
await youtube.Videos.DownloadAsync(videoUrl, "video.mp4");