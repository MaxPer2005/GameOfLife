using System.Runtime.CompilerServices;

namespace Game.Cells;

public struct WaterCell
{
    public uint Data;
    
    private const int AmountShift = 0;
    private const int VelocityXShift = 8;
    private const int VelocityYShift = 12;
    private const int PurityShift = 16;
    private const int SalinityShift = 18;
    private const int TemperatureShift = 20;
    private const int DirtyFlagShift = 28;
    private const int FlagsShift = 29;

    private const uint AmountMask = 0b1111_1111;      
    private const uint VelocityXMask = 0b1111;            
    private const uint VelocityYMask = 0b1111;          
    private const uint PurityMask = 0b11;     
    private const uint SalinityMask = 0b11;         
    private const uint TemperatureMask = 0b1111_1111;
    private const uint DirtyFlagMask = 0b1;
    private const uint FlagsMask = 0b111;             
    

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
        get => (Data >> VelocityXShift) & VelocityXMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(VelocityXMask << VelocityXShift)) | ((value & VelocityXMask) << VelocityXShift);
    }

    public uint VelocityY
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> VelocityYShift) & VelocityYMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(VelocityYMask << VelocityYShift)) | ((value & VelocityYMask) << VelocityYShift);
    }

    public uint Purity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> PurityShift) & PurityMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(PurityMask << PurityShift)) | ((value & PurityMask) << PurityShift);
    }
    
    public uint Salinity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> SalinityShift) & SalinityMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(SalinityMask << SalinityShift)) | ((value & SalinityMask) << SalinityShift);
    }

    public uint Temperature
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> TemperatureShift) & TemperatureMask;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(TemperatureMask << TemperatureShift)) | ((value & TemperatureMask) << TemperatureShift);
    }

    public uint DirtyFlag
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> DirtyFlagShift) & DirtyFlagMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(DirtyFlagMask << DirtyFlagShift)) | ((value & DirtyFlagMask) << DirtyFlagShift);
    }

    public uint Flags
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (Data >> FlagsShift) & FlagsMask;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Data = (Data & ~(FlagsMask << FlagsShift)) | ((value & FlagsMask) << FlagsShift);
    }
}