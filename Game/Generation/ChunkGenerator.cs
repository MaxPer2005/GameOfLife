using Game.Models;
using static Game.ChunkLogic.Common;

namespace Game.Generation;

public class ChunkGenerator
{
    private readonly PerlinNoise _elevationNoise;
    private readonly PerlinNoise _moistureNoise;
    private readonly PerlinNoise _temperatureNoise;
    private readonly PerlinNoise _hardnessNoise;
    private readonly PerlinNoise _cloudNoise;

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
        _cloudNoise       = new PerlinNoise(seed + 4000);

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
        ref var cell = ref GetCell(ref chunk, x, y);

        // elevation
        double elevRaw = _elevationNoise.FractalNoise(
            gx * _elevationScale, gy * _elevationScale,
            octaves: 5, lacunarity: 2.0, persistence: 0.5);

        double elevNorm = (elevRaw + 1.0) / 2.0;
        elevNorm = Math.Pow(elevNorm, 1.3);
        cell.Elevation = (uint)Math.Clamp((int)(elevNorm * 15), 0, 15);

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
            cell.Live = 1;
            cell.Dryness = 14;
        }
        else if (isHot && isWet)
        {
            cell.Live = 14;
            cell.Dryness = 2;
        }
        else if (isCold && isDry)
        {
            cell.Live = 3;
            cell.Dryness = 8;
        }
        else if (isCold && isWet)
        {
            cell.Live = 10;
            cell.Dryness = 4;
        }
        else
        {
            cell.Live = (uint)(moistNorm * 12);
            cell.Dryness = (uint)((1.0 - moistNorm) * 10);
        }

        // hardness
        double hardRaw = _hardnessNoise.FractalNoise(
            gx * _elevationScale * 1.5, gy * _elevationScale * 1.5,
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
        ref var tCell = ref GetCell(ref chunk, x, y);

        double elevNorm = tCell.Elevation / 15.0;

        if (elevNorm < _seaLevel)
        {
            double depth = _seaLevel - elevNorm;
            double depthNorm = depth / _seaLevel;

            wCell.Amount = (uint)Math.Clamp((int)(depthNorm * 200 + 55), 1, 255);
            wCell.Salinity = depthNorm > 0.4 ? (uint)12 : (uint)2;
            wCell.Pureness = depthNorm > 0.4 ? (uint)10 : (uint)6;
            wCell.Temperature = (uint)Math.Clamp(
                tCell.Temperature + (depthNorm > 0.3 ? -20 : 0), 0, 255);
            wCell.Live = depthNorm < 0.5 ? (uint)8 : (uint)3;
        }
        else
        {
            wCell.Amount = 0;
            wCell.Salinity = 0;
            wCell.Pureness = 0;
            wCell.Temperature = 0;
            wCell.Live = 0;
        }

        wCell.Flags = 0;
    }

    private void GenerateAtmosphere(ref Chunk chunk, int x, int y, double gx, double gy)
    {
        ref var aCell = ref chunk.Atmosphere[GetIndex(x, y)];
        ref var tCell = ref GetCell(ref chunk, x, y);
        ref var wCell = ref GetWaterCell(ref chunk, x, y);

        aCell.Temperature = tCell.Temperature;

        if (wCell.Amount > 50)
            aCell.Moisture = (uint)Math.Clamp(180 + wCell.Amount / 4, 0, 255);
        else if (tCell.Dryness > 10)
            aCell.Moisture = (uint)Math.Clamp(40 - tCell.Dryness * 2, 0, 255);
        else
            aCell.Moisture = (uint)(100 + tCell.Live * 5);

        double pressureBase = 200.0;
        double heightDrop = tCell.Elevation * 8.0;
        aCell.Pressure = (uint)Math.Clamp((int)(pressureBase - heightDrop), 50, 255);

        double cloudChance = (aCell.Moisture / 255.0) * (1.0 - aCell.Pressure / 255.0);
        double cloudRaw = _cloudNoise.FractalNoise(
            gx * 0.03, gy * 0.03, octaves: 3);
        double cloudNorm = (cloudRaw + 1.0) / 2.0;

        if (cloudNorm < cloudChance)
            aCell.CloudDensity = (uint)(cloudChance * 15);
        else
            aCell.CloudDensity = 0;

        if (aCell.CloudDensity > 12 && aCell.Moisture > 220)
            aCell.Flags = 1;
        else
            aCell.Flags = 0;
    }
}