using Game.ChunkLogic;
using Game.Cells;
using Game.Models;

namespace Game.Render;

public static class Frame
{
    public const int Width = 128;
    public const int Height = 96;
    public const int ChunkSize = 64; 
    
    public static TerrainCell[] Terrain = new TerrainCell[Width * Height];
    public static WaterCell[] Water = new WaterCell[Width * Height];
    public static AirCell[] Air = new AirCell[Width * Height];

    public static (byte r, byte g, byte b)[] TerrainPixels = new (byte r, byte g, byte b)[Width * Height];
    public static (byte r, byte g, byte b)[] WaterPixels = new (byte r, byte g, byte b)[Width * Height];
    public static (byte r, byte g, byte b)[] AirPixels = new (byte r, byte g, byte b)[Width * Height];
    
    public static void FillFrame()
    {
        for (int i = 0; i < Terrain.Length; i++)
        {
            TerrainPixels[i].r = (byte)Terrain[i].Temperature;
            TerrainPixels[i].g = (byte)Terrain[i].Hardness;
            TerrainPixels[i].b = (byte)(Terrain[i].Elevation * 16);
            
            // Water + air...
        }
    }
    
    public static void CollectCells(ref ChunkManager mng, int cameraX, int cameraY)
    {
        int minChunkX = cameraX >> 6;
        int minChunkY = cameraY >> 6;
        int maxChunkX = (cameraX + Width - 1) >> 6;
        int maxChunkY = (cameraY + Height - 1) >> 6;

        for (int cy = minChunkY; cy <= maxChunkY; cy++)
        {
            for (int cx = minChunkX; cx <= maxChunkX; cx++)
            {
                if (mng.TryGetChunkIndex(cx, cy, out int index))
                {
                    ref Chunk chunk = ref mng.GetChunkByIndex(index);
                    CopyChunkIntersection(ref chunk, cx, cy, cameraX, cameraY);
                }
            }
        }
    }

    private static void CopyChunkIntersection(ref Chunk chunk, int chunkX, int chunkY, int cameraX, int cameraY)
    {
        int chunkWorldStartX = chunkX << 6;
        int chunkWorldStartY = chunkY << 6;

        int startX = Math.Max(cameraX, chunkWorldStartX);
        int startY = Math.Max(cameraY, chunkWorldStartY);
        int endX = Math.Min(cameraX + Width, chunkWorldStartX + ChunkSize);
        int endY = Math.Min(cameraY + Height, chunkWorldStartY + ChunkSize);

        for (int y = startY; y < endY; y++)
        {
            for (int x = startX; x < endX; x++)
            {
                int localX = x - chunkWorldStartX;
                int localY = y - chunkWorldStartY;
                
                int screenX = x - cameraX;
                int screenY = y - cameraY;

                int chunkCellIndex = localY * ChunkSize + localX;
                int screenPixelIndex = screenY * Width + screenX;
                
                Terrain[screenPixelIndex] = chunk.Terrain[chunkCellIndex]; 
                Water[screenPixelIndex] = chunk.Water[chunkCellIndex]; 
                Air[screenPixelIndex] = chunk.Air[chunkCellIndex];
            }
        }
    }
}