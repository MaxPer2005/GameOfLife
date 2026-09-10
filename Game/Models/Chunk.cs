namespace Game.Models;

public class Chunk
{
    public readonly int ChunkX;
    public readonly int ChunkY;

    public const int Width = 64;
    public const int Area = Width * Width; // 4096
    
    public readonly Cell[] Terrain;
    public readonly WaterCell[] Water;
    public readonly AtmosphereCell[] Atmosphere;

    // Состояние симуляции
    public bool IsActive; // Находится ли рядом с игроком
    public int InactiveTickAccumulator; // Накопитель тиков для режима "засыпания"

    public Chunk(int x, int y)
    {
        ChunkX = x;
        ChunkY = y;
        
        Terrain = new Cell[Area];
        Water = new WaterCell[Area]; 
        Atmosphere = new AtmosphereCell[Area];
        
        InactiveTickAccumulator = 0;
    }
}