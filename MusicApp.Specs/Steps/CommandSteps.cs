using TechTalk.SpecFlow;
using Xunit;
using MusicApp.Core;

namespace MusicApp.Specs.Steps
{
    [Binding]
    public class CommandSteps
    {
        private MusicPlayer _player;
        private MusicRemote _remote;
        private string _result;

        [Given("a music player")]
        public void GivenAMusicPlayer()
        {
            _player = new MusicPlayer();
            _remote = new MusicRemote();
        }

        [When(@"I set the Play command on the remote and press the button")]
        public void WhenISetThePlayCommandOnTheRemoteAndPressTheButton()
        {
            _remote.SetCommand(new PlayCommand(_player));
            _result = _remote.PressButton();
        }

        [When(@"I set the Pause command on the remote and press the button")]
        public void WhenISetThePauseCommandOnTheRemoteAndPressTheButton()
        {
            _remote.SetCommand(new PauseCommand(_player));
            _result = _remote.PressButton();
        }

        [When(@"I set the Skip command on the remote and press the button")]
        public void WhenISetTheSkipCommandOnTheRemoteAndPressTheButton()
        {
            _remote.SetCommand(new SkipCommand(_player));
            _result = _remote.PressButton();
        }

        [Then(@"the response should be ""(.*)""")]
        public void ThenTheResponseShouldBe(string expected)
        {
            Assert.Equal(expected, _result);
        }
    }
}
