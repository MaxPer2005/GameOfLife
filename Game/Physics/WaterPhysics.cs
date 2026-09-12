using Game.Cells;
using Game.ChunkLogic;
using Game.Models;
using static Game.ChunkLogic.Common;
using static Game.ChunkLogic.Bounds;
using static Game.ChunkLogic.Chunk;

namespace Game.Physics;

public static class WaterPhysics
{
    private const int VolumePerAmount = 1;
    private const int ThroughputPerCell = 24;
    
    private static uint WaterHeight(ref Chunk chunk, int x, int y)
    {
        ref var wCell = ref GetWaterCell(ref chunk, x, y);
        ref var tCell = ref GetTerrainCell(ref chunk, x, y);
        return wCell.Amount * VolumePerAmount + tCell.Elevation;
    }

    private static void MoveWater(ref Chunk chunk, int x1, int y1, int x2, int y2, uint amount)
    {
        ref WaterCell wCell1 = ref GetWaterCell(ref chunk, x1, y1);
        ref WaterCell wCell2 = ref GetWaterCell(ref chunk, x2, y2);

        wCell2.Amount += amount;
        wCell1.Amount -= amount;

        if (amount > 3)
        {
            wCell1.DirtyFlag = 1;
            wCell2.DirtyFlag = 1;
        }
        else
        {
            wCell1.DirtyFlag = 0;
            wCell2.DirtyFlag = 0;
        }
    }

    private static void SpreadWaterCell(ref Chunk chunk, int x, int y)
    {
        ref WaterCell wCell = ref GetWaterCell(ref chunk, x, y);
        
        if (wCell.Amount == 0) return;

        var thisHeight = WaterHeight(ref chunk, x, y);
        
        bool lAvailable = Left(x, y);
        bool rAvailable = Right(x, y);
        bool bAvailable = Bottom(x, y);
        bool tAvailable = Top(x, y);

        uint dLeft = 0, dRight = 0, dBottom = 0, dTop = 0;      //deficit

        // тут надо добавить обработку границ, чтобы перетекало в соседние чанки
        if (lAvailable)
        {
            uint diff = thisHeight - WaterHeight(ref chunk, x + l.x, y + l.y);
            if (diff < 512) dLeft = diff;
        }
        if (rAvailable)
        {
            uint diff = thisHeight - WaterHeight(ref chunk, x + r.x, y + r.y);
            if (diff < 512) dRight = diff;
        }
        if (tAvailable)
        {
            uint diff = thisHeight - WaterHeight(ref chunk, x + t.x, y + t.y);
            if (diff < 512) dTop = diff;
        }
        if (bAvailable)
        {
            uint diff = thisHeight - WaterHeight(ref chunk, x + b.x, y + b.y);
            if (diff < 512) dBottom = diff;
        }

        uint deficit = dLeft + dRight + dTop + dBottom;

        if (deficit == 0)
        {
            wCell.DirtyFlag = 0;
            return;
        }

        uint availableWater = Math.Min(wCell.Amount, ThroughputPerCell);

        if (dLeft > 0)
        {
            uint waterToMove = (dLeft * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dLeft / 2); 
            
            if (waterToMove > 0)
                MoveWater(ref chunk, x, y, x + l.x, y + l.y, waterToMove);
        }
        if (dRight > 0)
        {
            uint waterToMove = (dRight * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dRight / 2);
            
            if (waterToMove > 0)
                MoveWater(ref chunk, x, y, x + r.x, y + r.y, waterToMove);
        }
        if (dTop > 0)
        {
            uint waterToMove = (dTop * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dTop / 2);
            
            if (waterToMove > 0)
                MoveWater(ref chunk, x, y, x + t.x, y + t.y, waterToMove);
        }
        if (dBottom > 0)
        {
            uint waterToMove = (dBottom * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dBottom / 2);
            
            if (waterToMove > 0)
                MoveWater(ref chunk, x, y, x + b.x, y + b.y, waterToMove);
        }
    }
    
    public static void TickWaterInChunk(ref Chunk chunk)
    {
        // черные
        for (int y = 0; y < Width; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (((x + y) & 1) == 0 && GetWaterCell(ref chunk, x, y).DirtyFlag == 1)
                    SpreadWaterCell(ref chunk, x, y);
            }
        }
        
        // белые
        for (int y = 0; y < Width; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (((x + y) & 1) == 1 && GetWaterCell(ref chunk, x, y).DirtyFlag == 1)
                    SpreadWaterCell(ref chunk, x, y);
            }
        }
    }
}