namespace Game.Render;

using Spectre.Console;

public static class SpectreRenderer
{
    private static Canvas _canvas = new Canvas(Frame.Width, Frame.Height);
    public static void StartLoop(Action tick)
    {
        AnsiConsole.Live(_canvas).Start(context =>
        {
            while (true)
            {
                tick.Invoke();
                FrameToCanvas();
                context.Refresh();
                Thread.Sleep(16);
            }
        });
    }

    public static void FrameToCanvas()
    {
        for (int i = 0; i < Frame.Width * Frame.Height; i++)
        {
            int x = i % Frame.Width;
            int y = i / Frame.Width;
            var p = Frame.TerrainPixels[i];
            _canvas.SetPixel(x, y, new Color(p.r, p.g, p.b));
        }
    }
}