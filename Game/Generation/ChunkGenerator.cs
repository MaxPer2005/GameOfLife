using Game.ChunkLogic;
using Game.Models;
using static Game.ChunkLogic.Common;

namespace Game.Generation;

public class ChunkGenerator
{
    private readonly PerlinNoise _elevationNoise;
    private readonly PerlinNoise _moistureNoise;
    private readonly PerlinNoise _temperatureNoise;
    private readonly PerlinNoise _hardnessNoise;

    private readonly double _elevationScale;
    private readonly double _moistureScale;
    private readonly double _temperatureScale;
    private readonly double _seaLevel;

    public ChunkGenerator(int seed,
        double elevationScale = 0.02,
        double moistureScale = 0.015,
        double temperatureScale = 0.01,
        double seaLevel = 0.45)
    {
        _elevationNoise   = new PerlinNoise(seed);
        _moistureNoise    = new PerlinNoise(seed + 1000);
        _temperatureNoise = new PerlinNoise(seed + 2000);
        _hardnessNoise    = new PerlinNoise(seed + 3000);

        _elevationScale   = elevationScale;
        _moistureScale    = moistureScale;
        _temperatureScale = temperatureScale;
        _seaLevel         = seaLevel;
    }

    public void Generate(ref Chunk chunk, int worldX, int worldY)
    {
        int offsetX = worldX * Chunk.Width;
        int offsetY = worldY * Chunk.Width;

        for (int y = 0; y < Chunk.Width; y++)
        {
            for (int x = 0; x < Chunk.Width; x++)
            {
                double gx = offsetX + x;
                double gy = offsetY + y;

                GenerateTerrain(ref chunk, x, y, gx, gy);
                GenerateWater(ref chunk, x, y, gx, gy);
                GenerateAtmosphere(ref chunk, x, y, gx, gy);
            }
        }
    }

    private void GenerateTerrain(ref Chunk chunk, int x, int y, double gx, double gy)
    {
        ref var cell = ref GetTerrainCell(ref chunk, x, y);

        // elevation
        double elevRaw = _elevationNoise.FractalNoise(
            gx * _elevationScale, gy * _elevationScale,
            octaves: 5, lacunarity: 2.0, persistence: 0.5);

        double elevNorm = (elevRaw + 1.0) / 2.0;
        elevNorm = Math.Pow(elevNorm, 1.3);
        cell.Elevation = (uint)Math.Clamp((int)(elevNorm * 150), 1, 255);

        // темпа
        double tempRaw = _temperatureNoise.FractalNoise(
            gx * _temperatureScale, gy * _temperatureScale,
            octaves: 3);
        double tempNorm = (tempRaw + 1.0) / 2.0;

        double heightPenalty = cell.Elevation / 15.0 * 0.3;
        tempNorm = Math.Clamp(tempNorm - heightPenalty, 0, 1);
        cell.Temperature = (uint)(tempNorm * 255);

        double moistRaw = _moistureNoise.FractalNoise(
            gx * _moistureScale, gy * _moistureScale,
            octaves: 4);
        double moistNorm = (moistRaw + 1.0) / 2.0;

        bool isHot  = tempNorm > 0.6;
        bool isCold = tempNorm < 0.3;
        bool isWet  = moistNorm > 0.55;
        bool isDry  = moistNorm < 0.35;

        if (isHot && isDry)
        {
            cell.Moisture = 2;
            cell.Temperature = 128 + 35;
        }
        else if (isHot && isWet)
        {
            cell.Temperature = 128 + 35;
            cell.Moisture = 12;
        }
        else if (isCold && isDry)
        {
            cell.Temperature = 128 - 15;
            cell.Moisture = 2;
        }
        else if (isCold && isWet)
        {
            cell.Temperature = 128 - 15;
            cell.Moisture = 12;
        }
        else
        {
            cell.Moisture = (uint)(moistNorm * 12); 
        }

        // hardness
        double hardRaw = _hardnessNoise.FractalNoise(
            gx * _elevationScale * 1.5,
            gy * _elevationScale * 1.5,
            octaves: 3);
        double hardNorm = (hardRaw + 1.0) / 2.0;

        double heightBonus = cell.Elevation / 15.0 * 0.4;
        hardNorm = Math.Clamp(hardNorm + heightBonus, 0, 1);

        cell.Hardness = (uint)(hardNorm * 255);
        cell.Flags = 0;
    }

    private void GenerateWater(ref Chunk chunk, int x, int y, double gx, double gy)
    {
        ref var wCell = ref GetWaterCell(ref chunk, x, y);
        ref var tCell = ref GetTerrainCell(ref chunk, x, y);

        double elevNorm = tCell.Elevation / 15.0;

        if (elevNorm < _seaLevel)
        {
            double depth = _seaLevel - elevNorm;
            double depthNorm = depth / _seaLevel;

            wCell.Amount = (uint)Math.Clamp((int)(depthNorm * 200 + 55), 1, 255);
            wCell.Salinity = depthNorm > 0.4 ? (uint)12 : (uint)2;
            wCell.Purity = depthNorm > 0.4 ? (uint)10 : (uint)6;
            wCell.Temperature = (uint)Math.Clamp(tCell.Temperature + (depthNorm > 0.3 ? -20 : 0), 0, 255);
            wCell.DirtyFlag = 1;
        }
        else
        {
            wCell.Amount = 0;
            wCell.Salinity = 0;
            wCell.Purity = 0;
            wCell.Temperature = 0;
            wCell.DirtyFlag = 1;
        }

        wCell.Flags = 0;
    }

    private void GenerateAtmosphere(ref Chunk chunk, int x, int y, double gx, double gy)
    {
        ref var aCell = ref chunk.Air[GetIndex(x, y)];
        ref var tCell = ref GetTerrainCell(ref chunk, x, y);
        ref var wCell = ref GetWaterCell(ref chunk, x, y);

        aCell.Temperature = tCell.Temperature;

        if (wCell.Amount > 50)
            aCell.Moisture = (uint)Math.Clamp(180 + wCell.Amount / 4, 0, 255);
        else if (tCell.Moisture > 10)
            aCell.Moisture = (uint)Math.Clamp(40 + tCell.Moisture * 2, 0, 255);
    }
    
    public void GenerateFlatWithWater(ref Chunk chunk, int worldX, int worldY)
    {
        for (int y = 0; y < Chunk.Width; y++)
        {
            for (int x = 0; x < Chunk.Width; x++)
            {
                ref var tCell = ref GetTerrainCell(ref chunk, x, y);
                tCell.Elevation = 0;   
                tCell.Hardness = 0;  
                tCell.Temperature = 0; 
                tCell.Moisture = 0;
                tCell.Flags = 0;

                ref var wCell = ref GetWaterCell(ref chunk, x, y);
                wCell.Amount = 0;
                wCell.Salinity = 0;
                wCell.Purity = 0;
                wCell.Temperature = 0;
                wCell.Flags = 0;
                wCell.DirtyFlag = 1;

                ref var aCell = ref chunk.Air[GetIndex(x, y)];
                aCell.Temperature = 128;
                aCell.Moisture = 0;

                if (worldX == 0 && worldY == 0)
                {
                    int center = Chunk.Width / 2;
                
                    if (Math.Abs(x - center) <= 15 && Math.Abs(y - center) <= 15)
                    {
                        wCell.Amount = 255; 
                    }
                }
            }
        }
    }
}