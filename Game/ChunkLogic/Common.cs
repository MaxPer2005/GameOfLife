using System.Runtime.CompilerServices;
using Game.Models;

namespace Game.ChunkLogic;

public static class Common
{
    public readonly record struct NeighborsResult(bool Left, bool Top, bool Right, bool Bottom);
    public delegate uint CalculateForCell(ref Chunk chunk, int x, int y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetIndex(int x, int y)
    {
        return Chunk.Width * y + x;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref Cell GetCell(ref Chunk chunk, int x, int y)
    {
        return ref chunk.Terrain[Chunk.Width * y + x];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref WaterCell GetWaterCell(ref Chunk chunk, int x, int y)
    {
        return ref chunk.Water[Chunk.Width * y + x];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NeighborsResult CheckNeighborsBounds(ref Chunk chunk, int x, int y)
    {
        var right = x < Chunk.Width - 1;
        var left = x > 0;
        var top = y < Chunk.Width - 1;
        var bottom = y > 0;
        return new NeighborsResult(left, top, right, bottom);
    }   //if inside - 1, else - 0
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NeighborsResult CheckNeighborsLess(ref Chunk chunk, int x, int y, CalculateForCell f)
    {
        var right = x < Chunk.Width - 1 && f(ref chunk, x, y) > f(ref chunk, x + 1, y);
        var left = x > 0 && f(ref chunk, x, y) > f(ref chunk, x - 1, y);
        var top = y < Chunk.Width - 1 && f(ref chunk, x, y) > f(ref chunk, x, y + 1);
        var bottom = y > 0 && f(ref chunk, x, y) > f(ref chunk, x, y - 1);
        return new NeighborsResult(left, top, right, bottom);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NeighborsResult CheckNeighborsMore(ref Chunk chunk, int x, int y, CalculateForCell f)
    {
        var right = x < Chunk.Width - 1 && f(ref chunk, x, y) > f(ref chunk, x + 1, y);
        var left = x > 0 && f(ref chunk, x, y) > f(ref chunk, x - 1, y);
        var top = y < Chunk.Width - 1 && f(ref chunk, x, y) > f(ref chunk, x, y + 1);
        var bottom = y > 0 && f(ref chunk, x, y) > f(ref chunk, x, y - 1);
        return new NeighborsResult(left, top, right, bottom);
    }
}