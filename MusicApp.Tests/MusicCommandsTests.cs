using Xunit;
using MusicApp.Core;

namespace MusicApp.Tests
{
    public class MusicCommandsTests
    {
        [Fact]
        public void PlayCommand_ReturnsPlaying()
        {
            var player = new MusicPlayer();
            var command = new PlayCommand(player);
            var result = command.Execute();
            Assert.Equal("Playing the song.", result);
        }

        [Fact]
        public void PauseCommand_ReturnsPausing()
        {
            var player = new MusicPlayer();
            var command = new PauseCommand(player);
            var result = command.Execute();
            Assert.Equal("Pausing the song.", result);
        }

        [Fact]
        public void SkipCommand_ReturnsSkipping()
        {
            var player = new MusicPlayer();
            var command = new SkipCommand(player);
            var result = command.Execute();
            Assert.Equal("Skipping to the next song.", result);
        }

        [Fact]
        public void MusicRemote_InvokesCommand()
        {
            var player = new MusicPlayer();
            var play = new PlayCommand(player);
            var remote = new MusicRemote();
            remote.SetCommand(play);
            var r = remote.PressButton();
            Assert.Equal("Playing the song.", r);
        }
    }
}
