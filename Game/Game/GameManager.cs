using Game.ChunkLogic;
using Game.Physics;
using Game.Render;

namespace Game.Game;

public class GameManager
{
    private ChunkManager _chunkManager;
    private Engine _engine;

    public GameManager()
    {
        _chunkManager = new ChunkManager();
        _engine = new Engine(_chunkManager);
    }

    public void Run()
    {
        SpectreRenderer.StartLoop(Tick); 
    }
    
    private void Tick()
    {
        _engine.PhysicsTick();
        Frame.CollectCells(ref _chunkManager, 0, 0);
        Frame.FillFrame();
    }
}