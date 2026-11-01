namespace Monet5379
{
    public class GameSetting : Singleton<GameSetting>
    {
        public GameAudio Audio = new GameAudio();
        public GameLanguage Language = new GameLanguage();
        public GameVideo Video = new GameVideo();

        public void Initialize()
        {
            Audio.Load();
            Language.Load();
            Video.Load();
        }
    }
}