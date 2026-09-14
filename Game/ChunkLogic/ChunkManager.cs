using System.Runtime.InteropServices;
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

        for (int i = -10; i < 10; i++)
        {
            for (int j = -5; j < 5; j++)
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

        //_generator.Generate(ref chunk, x, y);           //Генерация
        _generator.GenerateFlatWithWater(ref chunk, x, y);
    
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
}