namespace Game.Models;
using System.Runtime.CompilerServices;

public struct AtmosphereCell
{
    public uint Data;

    // Сдвиги (плотная упаковка с 0 бита)
    private const int MoistureShift = 0;
    private const int PressureShift = 8;
    private const int TemperatureShift = 16;
    private const int CloudDensityShift = 24;
    private const int FlagsShift = 28;

    // Маски (в сумме 32 бита)
    private const uint MoistureMask = 0b1111_1111;     // 8 бит (0-255)
    private const uint PressureMask = 0b1111_1111;     // 8 бит (0-255)
    private const uint TemperatureMask = 0b1111_1111;  // 8 бит (0-255)
    private const uint CloudDensityMask = 0b1111;      // 4 бита (0-15)
    private const uint FlagsMask = 0b1111;             // 4 бита (например, шторм, молния)

    public uint Moisture
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> MoistureShift) & MoistureMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(MoistureMask << MoistureShift)) | ((value & MoistureMask) << MoistureShift);
    }

    public uint Pressure
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> PressureShift) & PressureMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(PressureMask << PressureShift)) | ((value & PressureMask) << PressureShift);
    }

    public uint Temperature
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> TemperatureShift) & TemperatureMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(TemperatureMask << TemperatureShift)) | ((value & TemperatureMask) << TemperatureShift);
    }

    public uint CloudDensity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> CloudDensityShift) & CloudDensityMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(CloudDensityMask << CloudDensityShift)) | ((value & CloudDensityMask) << CloudDensityShift);
    }

    public uint Flags
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> FlagsShift) & FlagsMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(FlagsMask << FlagsShift)) | ((value & FlagsMask) << FlagsShift);
    }
}