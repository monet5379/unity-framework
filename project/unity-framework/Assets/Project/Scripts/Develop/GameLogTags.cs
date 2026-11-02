using ConditionalLog;

namespace Monet5379
{
    [LogTagCatalog]
    public static class GameLogTags
    {
        public static readonly LogTag Addressables = new LogTag("Addressables", "Assets");
        public static readonly LogTag Resource = new LogTag("Resource", "Assets");
        public static readonly LogTag Font = new LogTag("Font", "Assets");

        public static readonly LogTag Json = new LogTag("JSON", "Data");
        public static readonly LogTag Scriptable = new LogTag("Scriptable", "Data");

        public static readonly LogTag GamePref = new LogTag("GamePref", "Save");

        public static readonly LogTag Scene = new LogTag("Scene", "Flow");

        public static readonly LogTag Global = new LogTag("Global", "Event");

        public static readonly LogTag Setting = new LogTag("Setting", "Setting");
        public static readonly LogTag Video = new LogTag("Video", "Setting");
        public static readonly LogTag Audio = new LogTag("Audio", "Setting");
        public static readonly LogTag Language = new LogTag("Language", "Setting");
    }
}