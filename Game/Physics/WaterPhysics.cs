using Game.Cells;
using Game.ChunkLogic;
using Game.Models;
using static Game.ChunkLogic.Common;
using static Game.ChunkLogic.Bounds;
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

   private static void MoveWater(ref Chunk chunk, int x1, int y1, int x2, int y2, uint amount)
{
    ref WaterCell wCell1 = ref GetWaterCell(ref chunk, x1, y1);
    ref WaterCell wCell2 = ref GetWaterCell(ref chunk, x2, y2);
    
    // Формула температуры строго ДО изменения объемов
    wCell2.Temperature = (amount * wCell1.Temperature + wCell2.Amount * wCell2.Temperature) / (amount + wCell2.Amount);        
    
    wCell2.Amount += amount;
    wCell1.Amount -= amount;

    // Включаем флаги для обеих клеток. Никаких return!
    if (amount > 0)
    {
        wCell1.DirtyFlag = 1;
        wCell2.DirtyFlag = 1;
    }
}

private static void SpreadWaterCell(ref Chunk chunk, int x, int y)
{
    ref WaterCell wCell = ref GetWaterCell(ref chunk, x, y);
    
    if (wCell.Amount == 0) return;
    if (wCell.DirtyFlag == 0) return;

    wCell.DirtyFlag = 0;

    var thisHeight = WaterHeight(ref chunk, x, y);
    
    bool lAvailable = Left(x, y);
    bool rAvailable = Right(x, y);
    bool bAvailable = Bottom(x, y);
    bool tAvailable = Top(x, y);

    uint dLeft = 0, dRight = 0, dBottom = 0, dTop = 0;

    if (lAvailable) { uint diff = thisHeight - WaterHeight(ref chunk, x + l.x, y + l.y); 
        if (diff < MaxHeight)
        {
            dLeft = diff;
        }
        else
        {
            GetWaterCell(ref chunk, x + l.x, y + l.y).DirtyFlag = 1;
        }
    }
    if (rAvailable) { uint diff = thisHeight - WaterHeight(ref chunk, x + r.x, y + r.y); 
        if (diff < MaxHeight)
        {
            dRight = diff;
        }
        else
        {
            GetWaterCell(ref chunk, x + r.x, y + r.y).DirtyFlag = 1;
        }
    }
    if (tAvailable) { uint diff = thisHeight - WaterHeight(ref chunk, x + t.x, y + t.y); 
        if (diff < MaxHeight)
        {
            dTop = diff;
        } 
        else
        {
            GetWaterCell(ref chunk, x + t.x, y + t.y).DirtyFlag = 1;
        }
    }
    if (bAvailable) { uint diff = thisHeight - WaterHeight(ref chunk, x + b.x, y + b.y); 
        if (diff < MaxHeight)
        {
            dBottom = diff;
        } 
        else
        {
            GetWaterCell(ref chunk, x + b.x, y + b.y).DirtyFlag = 1;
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
        if (waterToMove > 0) MoveWater(ref chunk, x, y, x + l.x, y + l.y, waterToMove);
    }
    if (dRight != 0)
    {
        uint waterToMove = (dRight * availableWater) / deficit;
        waterToMove = Math.Min(waterToMove, dRight / divisor);
        if (waterToMove > 0) MoveWater(ref chunk, x, y, x + r.x, y + r.y, waterToMove);
    }
    if (dTop != 0)
    {
        uint waterToMove = (dTop * availableWater) / deficit;
        waterToMove = Math.Min(waterToMove, dTop / divisor);
        if (waterToMove > 0) MoveWater(ref chunk, x, y, x + t.x, y + t.y, waterToMove);
    }
    if (dBottom != 0)
    {
        uint waterToMove = (dBottom * availableWater) / deficit;
        waterToMove = Math.Min(waterToMove, dBottom / divisor);
        if (waterToMove > 0) MoveWater(ref chunk, x, y, x + b.x, y + b.y, waterToMove);
    }
}
    
    public static void TickWaterInChunk(ref Chunk chunk)
    {
        bool reverse = (Random.Shared.Next() & 1) == 1;
        if (!reverse)
        {
            // черные
            for (int y = 0; y < Width; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (((x + y) & 1) == 0)
                        SpreadWaterCell(ref chunk, x, y);
                }
            }
        
            // белые
            for (int y = 0; y < Width; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (((x + y) & 1) == 1)
                        SpreadWaterCell(ref chunk, x, y);
                }
            }
        }
        else
        {
            // черные
            for (int y = Width - 1; y >= 0; y--)
            {
                for (int x = Width - 1; x >= 0; x--)
                {
                    if (((x + y) & 1) == 0)
                        SpreadWaterCell(ref chunk, x, y);
                }
            }
        
            // белые
            for (int y = Width - 1; y >= 0; y--)
            {
                for (int x = Width - 1; x >= 0; x--)
                {
                    if (((x + y) & 1) == 1)
                        SpreadWaterCell(ref chunk, x, y);
                }
            }
        }
    }
}