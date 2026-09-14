using System;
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
    
    public static (byte r, byte g, byte b)[] DebugPixels = new (byte r, byte g, byte b)[Width * Height];

    public enum Layer
    {
        Terrain = 0,
        Water = 1,
        Air = 2,
        HeightMap = 3,       
        TemperatureMap = 4,  
        DirtyFlagMap = 5,    
        WaterAmountMap = 6   
    };

    public static void FillFrame(Layer layer)
    {
        if (layer == Layer.Terrain)
        {
            for (int i = 0; i < Terrain.Length; i++)
            {
                TerrainPixels[i].r = (byte)Terrain[i].Temperature;
                TerrainPixels[i].g = (byte)Terrain[i].Hardness;
                TerrainPixels[i].b = (byte)(Terrain[i].Elevation * 16);
            }
        }

        if (layer == Layer.Water)
        {
            for (int i = 0; i < Water.Length; i++)
            {
                WaterPixels[i].r = (byte)Water[i].Temperature;
                WaterPixels[i].g = (byte)Water[i].Salinity;
                WaterPixels[i].b = (byte)(Water[i].Amount);
            }
        }

        if (layer == Layer.Air)
        {
            for (int i = 0; i < Air.Length; i++)
            {
                AirPixels[i].r = (byte)Air[i].Temperature;
                AirPixels[i].g = (byte)Air[i].Moisture;
                AirPixels[i].b = (byte)(Air[i].Amount);
            }
        }
        
        if (layer == Layer.HeightMap)
        {
            for (int i = 0; i < Terrain.Length; i++)
            {
                uint height = Math.Min(255, (Terrain[i].Elevation + Water[i].Amount)/2);
                DebugPixels[i] = ((byte)height, (byte)height, (byte)height);
            }
        }

        if (layer == Layer.TemperatureMap)
        {
            for (int i = 0; i < Terrain.Length; i++)
            {
                byte temp = Water[i].Amount > 0 ? (byte)Water[i].Temperature : (byte)Terrain[i].Temperature;
                DebugPixels[i] = (temp, 0, (byte)(255 - temp));
            }
        }

        if (layer == Layer.DirtyFlagMap)
        {
            for (int i = 0; i < Water.Length; i++)
            {
                byte r = Water[i].DirtyFlag > 0 ? (byte)255 : (byte)0;
                byte g = Water[i].Amount > 0 && Water[i].DirtyFlag == 0 ? (byte)50 : (byte)0;
                DebugPixels[i] = (r, g, 0);
            }
        }

        if (layer == Layer.WaterAmountMap)
        {
            for (int i = 0; i < Water.Length; i++)
            {
                byte depth = (byte)Water[i].Amount;
                DebugPixels[i] = (0, (byte)(depth / 2), depth);
            }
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