using Game.ChunkLogic;
using Game.Physics;
using Game.Render;

namespace Game.Game;

public class GameManager
{
    private ChunkManager _chunkManager;
    private Engine _engine;
    
    private int _cameraX = 0;
    private int _cameraY = 0;

    public GameManager()
    {
        _chunkManager = new ChunkManager();
        _engine = new Engine(_chunkManager);
    }

    public void Run()
    {
        SpectreRenderer.StartLoop(Tick); 
    }
    
    private void ProcessInput()
    {
        while (Console.KeyAvailable)
        {
            var key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.W || key == ConsoleKey.UpArrow) _cameraY--;
            if (key == ConsoleKey.S || key == ConsoleKey.DownArrow) _cameraY++;
            if (key == ConsoleKey.A || key == ConsoleKey.LeftArrow) _cameraX--;
            if (key == ConsoleKey.D || key == ConsoleKey.RightArrow) _cameraX++;
        }
    }
    
    private void Tick()
    {
        ProcessInput();
        
        _engine.PhysicsTick();
        Frame.CollectCells(ref _chunkManager, _cameraX, _cameraY);
        Frame.FillFrame();
    }
}