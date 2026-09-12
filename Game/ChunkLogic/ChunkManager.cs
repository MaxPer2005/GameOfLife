using Game.Physics;

namespace Game.ChunkLogic;

public class ChunkManager           // Управляет чанками, через координаты сопоставляются движки физики и сами чанки
{
    private const int WorldWidth = 16;
    Chunk[] _chunks = new Chunk[WorldWidth * WorldWidth];
    WaterPhysics[] _waterPhysics = new WaterPhysics[WorldWidth * WorldWidth];

    public ChunkManager()
    {
        for (int x = 0; x < WorldWidth; x++)
        {
            for (int y = 0; y < WorldWidth; y++)
            {
                _chunks[y * WorldWidth + x] = new Chunk(x, y);
                _waterPhysics[y * WorldWidth + x] = new WaterPhysics(x, y);
            }
        }
    }
}