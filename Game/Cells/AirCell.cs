namespace Game.Cells;
using System.Runtime.CompilerServices;

public struct AirCell
{
    public uint Data;
    
    private const int AmountShift = 0;
    private const int VelocityShift = 8;
    private const int DirectionShift = 12;
    private const int MoistureShift = 16;
    private const int TemperatureShift = 20;
    private const int FlagsShift = 28;

    private const uint AmountMask = 0b1111_1111;      
    private const uint VelocityXMask = 0b1111;            
    private const uint VelocityYMask = 0b1111;          
    private const uint MoistureMask = 0b1111;     
    private const uint TemperatureMask = 0b1111_1111;  
    private const uint FlagsMask = 0b1111;             
    

    public uint Amount
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> AmountShift) & AmountMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(AmountMask << AmountShift)) | ((value & AmountMask) << AmountShift);
    }

    public uint VelocityX
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> VelocityShift) & VelocityXMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(VelocityXMask << VelocityShift)) | ((value & VelocityXMask) << VelocityShift);
    }

    public uint VelocityY
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> DirectionShift) & VelocityYMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(VelocityYMask << DirectionShift)) | ((value & VelocityYMask) << DirectionShift);
    }

    public uint Moisture
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> MoistureShift) & MoistureMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(MoistureMask << MoistureShift)) | ((value & MoistureMask) << MoistureShift);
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