namespace Monet5379
{
    public interface IDeveloperGuiPanel
    {
        string Title { get; }

        int Order { get; }

        void Draw(GUIData data);
    }
}
