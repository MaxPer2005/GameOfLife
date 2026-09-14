using System;
using System.Runtime.InteropServices;
using Game.ChunkLogic;

namespace Game.Physics;

public class Engine(ChunkManager chunkManager)
{
    public void PhysicsTick()
    {
        WaterTick();
    }

    private void WaterTick()
    {
        var span = CollectionsMarshal.AsSpan(chunkManager.Chunks);

        // 1. Фиксируем состояние бодрствования до начала расчетов.
        // stackalloc выделяет память прямо в стеке процессора за 0 миллисекунд без Garbage Collector.
        Span<bool> isAwake = stackalloc bool[span.Length];
        for (int i = 0; i < span.Length; i++)
        {
            isAwake[i] = span[i].WaterIsDirty;
            span[i].WaterIsDirty = false; // Гасим чанки централизованно
        }

        // 2. Глобальный проход (Pass 0): только черные клетки по всему миру
        for (int i = 0; i < span.Length; i++)
        {
            if (isAwake[i])
            {
                WaterPhysics.TickWaterInChunk(chunkManager, ref span[i], 0);
            }
        }
    
        // 3. Глобальный проход (Pass 1): только белые клетки по всему миру
        for (int i = 0; i < span.Length; i++)
        {
            // Чанк мог спать, но "черный" проход соседа мог перелить в него воду и разбудить
            if (isAwake[i] || span[i].WaterIsDirty)
            {
                WaterPhysics.TickWaterInChunk(chunkManager, ref span[i], 1);
            }
        }
    }
}