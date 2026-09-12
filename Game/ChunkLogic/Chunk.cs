using System.Runtime.CompilerServices;
using Game.Cells;
using Game.Models;

namespace Game.ChunkLogic;

[InlineArray(4096)]
public struct TerrainBuffer
{
    private TerrainCell _element0;
}

[InlineArray(4096)]
public struct WaterBuffer
{
    private WaterCell _element0;
}

[InlineArray(4096)]
public struct AtmosphereBuffer
{
    private AtmosphereCell _element0;
}

public struct Chunk
{
    public readonly int X;
    public readonly int Y;

    public const int Width = 64;
    public const int Area = Width * Width; 
    
    public TerrainBuffer Terrain;
    public WaterBuffer Water; 
    public AtmosphereBuffer Atmosphere;

    public int InactiveTickAccumulator; 

    public Chunk(int x, int y)
    {
        X = x;
        Y = y;
        InactiveTickAccumulator = 0;
    }
}