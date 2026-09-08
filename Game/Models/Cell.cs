namespace Game.Models;
using System.Runtime.CompilerServices;

public struct Cell
{
    public uint Data;

    // Сдвиги (плотная упаковка с 0 бита)
    private const int ElevationShift = 0;
    private const int LiveShift = 4;
    private const int DrynessShift = 8;
    private const int HardnessShift = 12;
    private const int TemperatureShift = 20;
    private const int FlagsShift = 28;

    // Маски (в сумме 32 бита)
    private const uint ElevationMask = 0b1111;         // 4 бита (0-15)
    private const uint LiveMask = 0b1111;               // 4 бита (0-15)
    private const uint DrynessMask = 0b1111;           // 4 бита (0-15)
    private const uint HardnessMask = 0b1111_1111;     // 8 бит (0-255)
    private const uint TemperatureMask = 0b1111_1111;  // 8 бит (0-255)
    private const uint FlagsMask = 0b1111;            // 4 бит 

    public uint Elevation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> ElevationShift) & ElevationMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(ElevationMask << ElevationShift)) | ((value & ElevationMask) << ElevationShift);
    }

    public uint Live
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> LiveShift) & LiveMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(LiveMask << LiveShift)) | ((value & LiveMask) << LiveShift);
    }

    public uint Dryness
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> DrynessShift) & DrynessMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(DrynessMask << DrynessShift)) | ((value & DrynessMask) << DrynessShift);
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