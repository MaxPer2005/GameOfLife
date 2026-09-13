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

        for (int i = 0; i < span.Length; i++)
        {
            ref Chunk chunk = ref span[i]; 
            if (((chunk.X + chunk.Y) & 1) == 0)
            {
                WaterPhysics.TickWaterInChunk(ref chunk);
            }
        }
    
        for (int i = 0; i < span.Length; i++)
        {
            ref Chunk chunk = ref span[i];
            if (((chunk.X + chunk.Y) & 1) != 0)
            {
                WaterPhysics.TickWaterInChunk(ref chunk);
            }
        }
    }
}