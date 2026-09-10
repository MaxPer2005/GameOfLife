namespace Game.Models;
using System.Runtime.CompilerServices;

public struct WaterCell
{
    public uint Data;
    
    // Сдвиги (плотная упаковка с 0 бита)
    private const int AmountShift = 0;
    private const int LiveShift = 8;
    private const int SalinityShift = 12;
    private const int PurenessShift = 16;
    private const int TemperatureShift = 20;
    private const int FlagsShift = 28;

    // Маски (в сумме 32 бита)
    private const uint AmountMask = 0b1111_1111;       // 8 бит (0-255)
    private const uint LiveMask = 0b1111;              // 4 бита (0-15)
    private const uint SalinityMask = 0b1111;          // 4 бита (0-15)
    private const uint PurenessMask = 0b1111;          // 4 бита (0-15)
    private const uint TemperatureMask = 0b1111_1111;  // 8 бит (0-255)
    private const uint FlagsMask = 0b1111;             // 4 бита (0-15)
    

    public uint Amount
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> AmountShift) & AmountMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(AmountMask << AmountShift)) | ((value & AmountMask) << AmountShift);
    }

    public uint Live
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> LiveShift) & LiveMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(LiveMask << LiveShift)) | ((value & LiveMask) << LiveShift);
    }

    public uint Salinity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> SalinityShift) & SalinityMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(SalinityMask << SalinityShift)) | ((value & SalinityMask) << SalinityShift);
    }

    public uint Pureness
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> PurenessShift) & PurenessMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(PurenessMask << PurenessShift)) | ((value & PurenessMask) << PurenessShift);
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