using Game.ChunkLogic;

namespace Game.WorldGeneration;

public readonly record struct TerrainOptions(int Seed, float NoiseScale, int WaterLevel);

public static class Terrain
{
    public static void GenerateGrid(ref Chunk chunk, in TerrainOptions options)
    {
        // ДЕНИС!!!!!
    }
}