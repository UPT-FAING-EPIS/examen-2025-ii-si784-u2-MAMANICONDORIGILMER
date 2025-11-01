using MusicApp.Core;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.MapGet("/api/play", () =>
{
    var player = new MusicPlayer();
    var cmd = new PlayCommand(player);
    var remote = new MusicRemote();
    remote.SetCommand(cmd);
    return Results.Ok(remote.PressButton());
});

app.MapGet("/api/pause", () =>
{
    var player = new MusicPlayer();
    var cmd = new PauseCommand(player);
    var remote = new MusicRemote();
    remote.SetCommand(cmd);
    return Results.Ok(remote.PressButton());
});

app.MapGet("/api/skip", () =>
{
    var player = new MusicPlayer();
    var cmd = new SkipCommand(player);
    var remote = new MusicRemote();
    remote.SetCommand(cmd);
    return Results.Ok(remote.PressButton());
});

app.Run();
