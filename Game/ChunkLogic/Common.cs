using System.Runtime.CompilerServices;
using Game.Cells;
using Game.Models;

namespace Game.ChunkLogic;

public static class Common
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetIndex(int x, int y)
    {
        return Chunk.Width * y + x;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref TerrainCell GetTerrainCell(ref Chunk chunk, int x, int y)
    {
        return ref chunk.Terrain[Chunk.Width * y + x];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref WaterCell GetWaterCell(ref Chunk chunk, int x, int y)
    {
        return ref chunk.Water[Chunk.Width * y + x];
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref AirCell GetAirCell(ref Chunk chunk, int x, int y)
    {
        return ref chunk.Air[Chunk.Width * y + x];
    }
}