using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Cells;
using Game.Generation; 
using static Game.ChunkLogic.Bounds;

namespace Game.ChunkLogic;

public class ChunkManager           // Управляет чанками
{
    public List<Chunk> Chunks = new List<Chunk>();
    Dictionary<long, int> _indexes = new Dictionary<long, int>();

    private readonly ChunkGenerator _generator;

    public ChunkManager()
    {
        _generator = new ChunkGenerator(1337);

        for (int i = -5; i < 5; i++)
        {
            for (int j = -10; j < 10; j++)
            {
                CreateChunk(i, j);
            }
        }
    }
    
    public bool TryGetChunkIndex(int x, int y, out int index)
    {
        long key = GetChunkKey(x, y);
        return _indexes.TryGetValue(key, out index);
    }
    
    public ref Chunk GetChunkByIndex(int index)
    {
        return ref CollectionsMarshal.AsSpan(Chunks)[index];
    }

    public void CreateChunk(int x, int y)
    {
        int newChunkIndex = Chunks.Count; 
        Chunk chunk = new Chunk(x, y);

        _generator.Generate(ref chunk, x, y);           //Генерация
        //_generator.GenerateFlatWithWater(ref chunk, x, y);
    
        int neighborIndex; 

        if (TryGetChunkIndex(x + l.x, y + l.y, out neighborIndex))
        {
            GetChunkByIndex(neighborIndex).Right = newChunkIndex; 
            chunk.Left = neighborIndex;                           
        }
        if (TryGetChunkIndex(x + r.x, y + r.y, out neighborIndex))
        {
            GetChunkByIndex(neighborIndex).Left = newChunkIndex;
            chunk.Right = neighborIndex;
        }
        if (TryGetChunkIndex(x + t.x, y + t.y, out neighborIndex))
        {
            GetChunkByIndex(neighborIndex).Bottom = newChunkIndex;
            chunk.Top = neighborIndex;
        }
        if (TryGetChunkIndex(x + b.x, y + b.y, out neighborIndex))
        {
            GetChunkByIndex(neighborIndex).Top = newChunkIndex;
            chunk.Bottom = neighborIndex;
        }

        Chunks.Add(chunk);
    
        _indexes.Add(GetChunkKey(x, y), newChunkIndex);
    }
    
    public static long GetChunkKey(int x, int y) 
    {
        return ((long)x << 32) | ((long)y & 0xFFFFFFFFL);
    }
    
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetLeft(ref Chunk chunk, int x, int y, out int nx, out int ny, out int neighborIndex)
    {
        if (x > 0) { nx = x - 1; ny = y; neighborIndex = -1; return true; }
        if (chunk.Left != -1) { nx = Chunk.Width - 1; ny = y; neighborIndex = chunk.Left; return true; }
        nx = 0; ny = 0; neighborIndex = -1; return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetRight(ref Chunk chunk, int x, int y, out int nx, out int ny, out int neighborIndex)
    {
        if (x < Chunk.Width - 1) { nx = x + 1; ny = y; neighborIndex = -1; return true; }
        if (chunk.Right != -1) { nx = 0; ny = y; neighborIndex = chunk.Right; return true; }
        nx = 0; ny = 0; neighborIndex = -1; return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetTop(ref Chunk chunk, int x, int y, out int nx, out int ny, out int neighborIndex)
    {
        if (y < Chunk.Width - 1) { nx = x; ny = y + 1; neighborIndex = -1; return true; }
    
        if (chunk.Top != -1) { nx = x; ny = 0; neighborIndex = chunk.Top; return true; }
        nx = 0; ny = 0; neighborIndex = -1; return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetBottom(ref Chunk chunk, int x, int y, out int nx, out int ny, out int neighborIndex)
    {
        if (y > 0) { nx = x; ny = y - 1; neighborIndex = -1; return true; }
    
        if (chunk.Bottom != -1) { nx = x; ny = Chunk.Width - 1; neighborIndex = chunk.Bottom; return true; }
        nx = 0; ny = 0; neighborIndex = -1; return false;
    }
}