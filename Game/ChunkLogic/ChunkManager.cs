using System.Runtime.InteropServices;
using Game.WorldGeneration;
using static Game.ChunkLogic.Bounds;

namespace Game.ChunkLogic;

using static Terrain;

public class ChunkManager           // Управляет чанками
{
    List<Chunk> _chunks = new List<Chunk>();
    Dictionary<long, int> _indexes = new Dictionary<long, int>();

    public ChunkManager()
    {
        //Чанки пока пустые, надо их процедурно заполнить
        CreateChunk(0, 0);
        CreateChunk(0, 1);
        CreateChunk(1, 0);
        CreateChunk(-1, 0);
        CreateChunk(0, -1);
    }
    
    public bool TryGetChunkIndex(int x, int y, out int index)
    {
        long key = GetChunkKey(x, y);
        return _indexes.TryGetValue(key, out index);
    }
    
    public ref Chunk GetChunkByIndex(int index)
    {
        return ref CollectionsMarshal.AsSpan(_chunks)[index];
    }

    public void CreateChunk(int x, int y)
    {
        int newChunkIndex = _chunks.Count; 
        Chunk chunk = new Chunk(x, y);
    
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

        _chunks.Add(chunk);
    
        _indexes.Add(GetChunkKey(x, y), newChunkIndex);
    }
    
    public static long GetChunkKey(int x, int y) 
    {
        return ((long)x << 32) | ((long)y & 0xFFFFFFFFL);
    }
}