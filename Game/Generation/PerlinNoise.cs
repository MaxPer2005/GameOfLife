namespace Game.Generation;

public class PerlinNoise
{
    private readonly int[] _permutation;

    public PerlinNoise(int seed)
    {
        var rng = new Random(seed);
        _permutation = new int[512];

        var p = new int[256];
        for (int i = 0; i < 256; i++) p[i] = i;

        // перемешиваем массив
        for (int i = 255; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (p[i], p[j]) = (p[j], p[i]);
        }

        for (int i = 0; i < 512; i++)
            _permutation[i] = p[i & 255];
    }

    // функция затухания
    private static double Fade(double t) => t * t * t * (t * (t * 6 - 15) + 10);

    // линейная интерполяция
    private static double Lerp(double a, double b, double t) => a + t * (b - a);

    // градиент
    private static double Grad(int hash, double x, double y)
    {
        int h = hash & 3;
        return h switch
        {
            0 =>  x + y,
            1 => -x + y,
            2 =>  x - y,
            3 => -x - y,
            _ => 0
        };
    }

    public double Noise(double x, double y)
    {
        int xi = (int)Math.Floor(x) & 255;
        int yi = (int)Math.Floor(y) & 255;

        double xf = x - Math.Floor(x);
        double yf = y - Math.Floor(y);

        double u = Fade(xf);
        double v = Fade(yf);

        int aa = _permutation[_permutation[xi]     + yi];
        int ab = _permutation[_permutation[xi]     + yi + 1];
        int ba = _permutation[_permutation[xi + 1] + yi];
        int bb = _permutation[_permutation[xi + 1] + yi + 1];

        double x1 = Lerp(Grad(aa, xf, yf),     Grad(ba, xf - 1, yf),     u);
        double x2 = Lerp(Grad(ab, xf, yf - 1), Grad(bb, xf - 1, yf - 1), u);

        return Lerp(x1, x2, v);
    }

    public double FractalNoise(double x, double y,
        int octaves = 4, double lacunarity = 2.0, double persistence = 0.5)
    {
        double total = 0;
        double amplitude = 1.0;
        double frequency = 1.0;
        double maxAmplitude = 0;

        for (int i = 0; i < octaves; i++)
        {
            total += Noise(x * frequency, y * frequency) * amplitude;
            maxAmplitude += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxAmplitude;
    }
}