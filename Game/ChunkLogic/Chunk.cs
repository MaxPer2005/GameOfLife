using Game.Models;

namespace Game.ChunkLogic;



public struct Chunk
{
    public readonly int X;
    public readonly int Y;

    public const int Width = 64;
    public const int Area = Width * Width; 
    
    public readonly TerrainCell[] Terrain;
    public readonly WaterCell[] Water;
    public readonly AtmosphereCell[] Atmosphere;

    public int InactiveTickAccumulator; 

    public Chunk(int x, int y)
    {
        X = x;
        Y = y;
        
        Terrain = new TerrainCell[Area];
        Water = new WaterCell[Area]; 
        Atmosphere = new AtmosphereCell[Area];
        
        InactiveTickAccumulator = 0;
    }
}