using ConditionalLog;

namespace Monet5379
{
    [LogTagCatalog]
    public static class GameLogTags
    {
        public static readonly LogTag Addressables = new LogTag("Addressables", "Assets");
        public static readonly LogTag Resource = new LogTag("Resource", "Assets");

        public static readonly LogTag Json = new LogTag("JSON", "Data");
        public static readonly LogTag Scriptable = new LogTag("Scriptable", "Data");

        public static readonly LogTag Scene = new LogTag("Scene", "Flow");

        public static readonly LogTag Global = new LogTag("Global", "Event");
    }
}