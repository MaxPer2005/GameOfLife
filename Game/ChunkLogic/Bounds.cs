using System.Runtime.CompilerServices;
using Game.Models;

namespace Game.ChunkLogic;

public static class Bounds
{

    // ReSharper disable once InconsistentNaming
    public static readonly (int x, int y) l   = (-1, 0);
    // ReSharper disable once InconsistentNaming
    public static readonly (int x, int y) t    = (0, 1);
    // ReSharper disable once InconsistentNaming
    public static readonly (int x, int y) r  = (1, 0);
    // ReSharper disable once InconsistentNaming
    public static readonly (int x, int y) b = (0, -1);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Left(int x, int y) => x > 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Right(int x, int y) => x < Chunk.Width - 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Top(int x, int y) => y < Chunk.Width - 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Bottom(int x, int y) => y > 0;
}