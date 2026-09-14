using System;
using Game.Cells;
using Game.ChunkLogic;
using static Game.ChunkLogic.Common;
using static Game.ChunkLogic.Chunk;

namespace Game.Physics;

public static class WaterPhysics
{
    private const int ThroughputPerCell = 24;
    private const int MaxHeight = 256 + 256;
    
    private static uint WaterHeight(ref Chunk chunk, int x, int y)
    {
        ref var wCell = ref GetWaterCell(ref chunk, x, y);
        ref var tCell = ref GetTerrainCell(ref chunk, x, y);
        return wCell.Amount + tCell.Elevation;
    }

    private static void MoveWater(ChunkManager manager, ref Chunk chunk, int x, int y, int nx, int ny, int targetChunkIndex, uint amount)
    {
        ref Chunk targetChunk = ref (targetChunkIndex == -1 ? ref chunk : ref manager.GetChunkByIndex(targetChunkIndex));

        ref WaterCell wCell1 = ref GetWaterCell(ref chunk, x, y);
        ref WaterCell wCell2 = ref GetWaterCell(ref targetChunk, nx, ny);
        
        wCell2.Temperature = (amount * wCell1.Temperature + wCell2.Amount * wCell2.Temperature) / (amount + wCell2.Amount);        
        wCell2.Amount += amount;
        wCell1.Amount -= amount;

        if (amount > 0)
        {
            wCell1.DirtyFlag = 1;
            wCell2.DirtyFlag = 1;
            chunk.WaterIsDirty = true;
            targetChunk.WaterIsDirty = true; 
        }
    }

    private static void SpreadWaterCell(ChunkManager manager, ref Chunk chunk, int x, int y)
    {
        ref WaterCell wCell = ref GetWaterCell(ref chunk, x, y);
        
        if (wCell.Amount == 0) return;
        if (wCell.DirtyFlag == 0) return;

        wCell.DirtyFlag = 0;

        if (wCell.Amount <= 2)
        {
            wCell.Amount = 0;
            return;
        }

        var thisHeight = WaterHeight(ref chunk, x, y);
        uint dLeft = 0, dRight = 0, dBottom = 0, dTop = 0;

        bool hasL = manager.TryGetLeft(ref chunk, x, y, out int lx, out int ly, out int lIdx);
        bool hasR = manager.TryGetRight(ref chunk, x, y, out int rx, out int ry, out int rIdx);
        bool hasT = manager.TryGetTop(ref chunk, x, y, out int tx, out int ty, out int tIdx);
        bool hasB = manager.TryGetBottom(ref chunk, x, y, out int bx, out int by, out int bIdx);

        if (hasL) 
        { 
            ref Chunk lChunk = ref (lIdx == -1 ? ref chunk : ref manager.GetChunkByIndex(lIdx));
            uint diff = thisHeight - WaterHeight(ref lChunk, lx, ly); 
            if (diff < MaxHeight) dLeft = diff;
            else
            {
                GetWaterCell(ref lChunk, lx, ly).DirtyFlag = 1;
                lChunk.WaterIsDirty = true;
                chunk.WaterIsDirty = true;
            }
        }
        if (hasR) 
        { 
            ref Chunk rChunk = ref (rIdx == -1 ? ref chunk : ref manager.GetChunkByIndex(rIdx));
            uint diff = thisHeight - WaterHeight(ref rChunk, rx, ry); 
            if (diff < MaxHeight) dRight = diff;
            else
            {
                GetWaterCell(ref rChunk, rx, ry).DirtyFlag = 1;
                rChunk.WaterIsDirty = true;
                chunk.WaterIsDirty = true;
            }
        }
        if (hasT) 
        { 
            ref Chunk tChunk = ref (tIdx == -1 ? ref chunk : ref manager.GetChunkByIndex(tIdx));
            uint diff = thisHeight - WaterHeight(ref tChunk, tx, ty); 
            if (diff < MaxHeight) dTop = diff;
            else
            {
                GetWaterCell(ref tChunk, tx, ty).DirtyFlag = 1;
                tChunk.WaterIsDirty = true;
                chunk.WaterIsDirty = true;
            }
        }
        if (hasB) 
        { 
            ref Chunk bChunk = ref (bIdx == -1 ? ref chunk : ref manager.GetChunkByIndex(bIdx));
            uint diff = thisHeight - WaterHeight(ref bChunk, bx, by); 
            if (diff < MaxHeight) dBottom = diff;
            else
            {
                GetWaterCell(ref bChunk, bx, by).DirtyFlag = 1;
                bChunk.WaterIsDirty = true;
                chunk.WaterIsDirty = true;
            }
        }

        uint deficit = dLeft + dRight + dTop + dBottom;
        if (deficit == 0) return;

        uint divisor = 1;
        if (dLeft > 0) divisor++;
        if (dRight > 0) divisor++;
        if (dTop > 0) divisor++;
        if (dBottom > 0) divisor++;

        uint availableWater = Math.Min(wCell.Amount, ThroughputPerCell);

        if (dLeft != 0)
        {
            uint waterToMove = (dLeft * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dLeft / divisor); 
            if (waterToMove > 0) MoveWater(manager, ref chunk, x, y, lx, ly, lIdx, waterToMove);
        }
        if (dRight != 0)
        {
            uint waterToMove = (dRight * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dRight / divisor);
            if (waterToMove > 0) MoveWater(manager, ref chunk, x, y, rx, ry, rIdx, waterToMove);
        }
        if (dTop != 0)
        {
            uint waterToMove = (dTop * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dTop / divisor);
            if (waterToMove > 0) MoveWater(manager, ref chunk, x, y, tx, ty, tIdx, waterToMove);
        }
        if (dBottom != 0)
        {
            uint waterToMove = (dBottom * availableWater) / deficit;
            waterToMove = Math.Min(waterToMove, dBottom / divisor);
            if (waterToMove > 0) MoveWater(manager, ref chunk, x, y, bx, by, bIdx, waterToMove);
        }
    }
    
    public static void TickWaterInChunk(ChunkManager manager, ref Chunk chunk, int passParity)
    {
        bool reverse = (Random.Shared.Next() & 1) == 1;
        
        if (!reverse)
        {
            for (int y = 0; y < Width; y++)
            for (int x = 0; x < Width; x++)
                if (((x + y) & 1) == passParity) SpreadWaterCell(manager, ref chunk, x, y);
        }
        else
        {
            for (int y = Width - 1; y >= 0; y--)
            for (int x = Width - 1; x >= 0; x--)
                if (((x + y) & 1) == passParity) SpreadWaterCell(manager, ref chunk, x, y);
        }
    }
}