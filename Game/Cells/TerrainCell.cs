namespace Game.Models;
using System.Runtime.CompilerServices;

public struct TerrainCell
{
    public uint Data;
    
    private const int ElevationShift = 0;
    private const int MoistureShift = 8;
    private const int HardnessShift = 12;
    private const int TemperatureShift = 20;
    private const int FlagsShift = 28;
    
    private const uint ElevationMask = 0b1111;         
    private const uint MoistureMask = 0b1111;
    private const uint HardnessMask = 0b1111_1111;     
    private const uint TemperatureMask = 0b1111_1111;  
    private const uint FlagsMask = 0b1111;            

    public uint Elevation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> ElevationShift) & ElevationMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(ElevationMask << ElevationShift)) | ((value & ElevationMask) << ElevationShift);
    }

    public uint Moisture
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> MoistureShift) & MoistureMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(MoistureMask << MoistureShift)) | ((value & MoistureMask) << MoistureShift);
    }

    public uint Hardness
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> HardnessShift) & HardnessMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(HardnessMask << HardnessShift)) | ((value & HardnessMask) << HardnessShift);
    }

    public uint Temperature
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> TemperatureShift) & TemperatureMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(TemperatureMask << TemperatureShift)) | ((value & TemperatureMask) << TemperatureShift);
    }

    public uint Flags
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> FlagsShift) & FlagsMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(FlagsMask << FlagsShift)) | ((value & FlagsMask) << FlagsShift);
    }
}