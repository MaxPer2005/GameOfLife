using System.Diagnostics;
using Spectre.Console;

namespace Game.Render;

public static class SpectreRenderer
{
    private static Canvas _canvas = new Canvas(Frame.Width, Frame.Height);
    
    public static void StartLoop(Action tick)
    {
        AnsiConsole.Live(_canvas).Start(context =>
        {
            var sw = new Stopwatch();
            
            var currentLayer = Frame.Layer.Water; 
            
            while (true)
            {
                sw.Restart();
                tick.Invoke();
                sw.Stop();
                
                Frame.FillFrame(currentLayer);

                double ms = sw.Elapsed.TotalMilliseconds;
                double fps = ms > 0 ? 1000.0 / ms : 999;
                Console.Title = $"DOD Engine | FPS: {fps:F0} | Chunks: 400";                
                
                FrameToCanvas(currentLayer);
                context.Refresh();
                
                //Thread.Sleep(16);
            }
        });
    }

    public static void FrameToCanvas(Frame.Layer layer)
    {
        for (int i = 0; i < Frame.Width * Frame.Height; i++)
        {
            int x = i % Frame.Width;
            int y = i / Frame.Width;

            (byte r, byte g, byte b) p;
            
            if (layer == Frame.Layer.Terrain)
            {
                p = Frame.TerrainPixels[i];
            }
            else if (layer == Frame.Layer.Water)
            {
                p = Frame.WaterPixels[i];
            }
            else if (layer == Frame.Layer.Air)
            {
                p = Frame.AirPixels[i];
            }
            else
            {
                p = Frame.DebugPixels[i];
            }
            
            _canvas.SetPixel(x, y, new Color(p.r, p.g, p.b));
        }
    }
}