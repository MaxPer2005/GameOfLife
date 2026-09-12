using Game.ChunkLogic;

namespace Game.WorldGeneration;

public class Terrain
{
    public readonly record struct TerrainOptions(int Seed, float NoiseScale, int WaterLevel);

    void GenerateGrid(ref Chunk chunk, in TerrainOptions options)
    {
        // ДЕНИС!!!!!
    }
}