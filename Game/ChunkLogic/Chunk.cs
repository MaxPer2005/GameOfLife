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

public struct Chunk(int x, int y)
{
    public readonly int X = x;
    public readonly int Y = y;

    public int Top = -1;
    public int Bottom = -1;
    public int Left = -1;
    public int Right = -1;

    public const int Width = 64;
    public const int Area = Width * Width; 
    
    public TerrainBuffer Terrain;
    public WaterBuffer Water; 
    public AtmosphereBuffer Atmosphere;
}