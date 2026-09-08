namespace Game.Models;

public class Chunk
{
    // Координаты чанка в мире (например, 0,0 или 1,-1)
    public readonly int ChunkX;
    public readonly int ChunkY;

    // Константы размеров (степени двойки)
    public const int Width = 64;
    public const int Area = Width * Width; // 4096
    
    public const int AtmoWidth = 16;
    public const int AtmoArea = AtmoWidth * AtmoWidth; // 256

    // 1. Слой Земли (всегда 4096 элементов)
    public readonly Cell[] Terrain;

    // 2. Слой Воды (Хэш-мапа с открытой адресацией на 4096 элементов)
    public readonly WaterEntry[] WaterHash;
    public int ActiveWaterCount;

    // 3. Слой Атмосферы (всегда 256 элементов)
    public readonly AtmosphereCell[] Atmosphere;

    // Состояние симуляции
    public bool IsActive; // Находится ли рядом с игроком
    public int InactiveTickAccumulator; // Накопитель тиков для режима "засыпания"

    public Chunk(int x, int y)
    {
        ChunkX = x;
        ChunkY = y;
        
        Terrain = new Cell[Area];
        WaterHash = new WaterEntry[Area]; 
        Atmosphere = new AtmosphereCell[AtmoArea];
        
        ActiveWaterCount = 0;
        InactiveTickAccumulator = 0;
    }
}

// Структура для слоя воды внутри чанка
public struct WaterEntry
{
    public uint Key;  // Склеенные локальные X и Y (0 - пусто)
    public WaterCell Data;
}