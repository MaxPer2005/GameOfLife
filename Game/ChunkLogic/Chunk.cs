using Game.Models;

namespace Game.ChunkLogic;



public class Chunk
{
    public readonly int ChunkX;
    public readonly int ChunkY;

    public const int Width = 64;
    public const int Area = Width * Width; 
    
    public readonly TerrainCell[] Terrain;
    public readonly WaterCell[] Water;
    public readonly AtmosphereCell[] Atmosphere;

    public bool IsActive;
    public int InactiveTickAccumulator; 

    public Chunk(int x, int y)
    {
        ChunkX = x;
        ChunkY = y;
        
        Terrain = new TerrainCell[Area];
        Water = new WaterCell[Area]; 
        Atmosphere = new AtmosphereCell[Area];
        
        InactiveTickAccumulator = 0;
    }
}