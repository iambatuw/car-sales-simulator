using UnityEngine;

namespace Kiyi
{
    // The coastal palette is repeated in denim, knitwear, trim and warm leather.
    // Colors stored on the mesh are sRGB. The shared KiyiColor shader linearizes them.
    internal sealed class CitizenStyle
    {
        internal enum Outfit { Polo, Blazer, Varsity, Breton, Worker, Crew }
        internal const int Cream = 0xFFEAC8, Jade = 0x308D71, Ink = 0x102236,
            Petrol = 0x245374, Slate = 0x414E61, Melon = 0xFF8359, Mint = 0x47E4CE;
        internal static readonly Color32 Gold = Dye(0xF8BA65), Ivory = Dye(0xFFF5E4),
            Denim = Dye(0x385475), Night = Dye(0x191B29), Coffee = Dye(0x522E28),
            Pearl = Dye(0xF9ECDA), LipShadow = Dye(0x582429), Rose = Dye(0xD76259);

        static readonly int[] Complexion =
        {
            0xFFD1AE, 0xF6B88D, 0xECA579, 0xD68B5D, 0xB76542, 0x914A35
        };
        static readonly int[] Hair =
        {
            0x302126, 0x3E2E30, 0x542F26, 0x704233, 0x974626, 0xB37539, 0xDCA456
        };
        static readonly int[] Iris =
        {
            0x73432A, 0x613C2F, 0x755537, 0x3F7767, 0x417799
        };
        static readonly int[] Tops =
        {
            Jade, Petrol, Melon, 0x4D86AB, 0xD79A46, 0xC2594E, 0x8B5579,
            0x6C8256, 0x2A9493, 0xA5CCCF, 0xD9B5A1, 0x3B546C, 0x7C88AE, 0x9C3F4E
        };
        static readonly int[] Tailoring = { 0x354863, 0x43566A, 0x556359, 0xA5644C, 0x825363, 0xC39A74 };
        static readonly int[] Bottoms = { 0x273A52, 0x3F5870, 0x466C8C, 0x354456, 0x514645, 0xC29A72, Slate, 0x384848 };
        static readonly int[] Leathers = { 0x83462D, 0x522C24, 0x2D2934, 0xA65931 };
        static readonly int[] Accents = { Mint, Melon, Cream, 0xF6B65A };

        internal readonly Color32 skin, hair, brow, eye, top, pants, shirt, leather, accent;
        internal readonly float shoulder, hip, shape, scale, faceWidth, arm, tempo, start, manner;
        internal readonly float chin, nose, smile, browAngle, fullness;
        internal readonly bool female, glasses, earrings, watch, necklace, silver, striped;
        internal readonly int hairdo, beard, part;
        internal readonly Outfit outfit;

        internal CitizenStyle(int seed, bool female)
        {
            this.female = female;
            // Avoid the correlations of adjacent seeds and leave UnityEngine.Random untouched.
            uint state = unchecked((uint)seed * 0x9E3779B9u + 0xB5297A4Du) | 1u;
            float Unit()
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return (state >> 8) * (1f / 16777216f);
            }
            int Roll(int count) => (int)(count * Unit());
            Color32 Pick(int[] swatches) => Dye(swatches[Roll(swatches.Length)]);

            outfit = (Outfit)Roll(6);
            shape = Unit();
            hip = (female ? 89 : 85) + 8 * shape;
            shoulder = (female ? 171 : 188) + 20 * shape;
            arm = (female ? .85f : .96f) + .14f * shape;
            faceWidth = (female ? .93f : .98f) + .055f * shape + .045f * Unit();
            hairdo = Roll(6);
            scale = Mathf.Lerp(female ? 1.682f : 1.715f, female ? 1.805f : 1.875f, Unit()) /
                (female && hairdo == 2 ? 1.807f : 1.774f);
            silver = Roll(7) == 0;
            earrings = female && Roll(4) != 0;
            watch = Roll(3) != 0;
            necklace = female && Roll(2) == 0;
            striped = outfit == Outfit.Breton || outfit == Outfit.Crew && Roll(2) == 0;
            part = Roll(2) == 0 ? -1 : 1;
            beard = female ? 0 : Roll(5);
            glasses = Roll(4) == 0;

            int tone = Roll(9);
            if (tone > 5) tone -= 5;
            skin = Dye(Complexion[tone]);
            hair = silver ? Dye(Roll(2) == 0 ? 0x908989 : 0xC1B6A8) : Dye(Hair[Roll(tone >= 3 ? 4 : 7)]);
            brow = silver ? Dye(0x64565A) : Mix(hair, Night, .33f);
            eye = Pick(Iris);
            top = Pick(outfit == Outfit.Blazer ? Tailoring : Tops);
            pants = Pick(Bottoms);
            shirt = Roll(3) == 0 ? Dye(0xB4D6DB) : Ivory;
            leather = Pick(Leathers);
            accent = Pick(Accents);
            tempo = .87f + .24f * Unit();
            start = Unit() * 31f;
            manner = .6f + .4f * Unit();
            chin = .88f + .20f * Unit();
            nose = .85f + .33f * Unit();
            smile = .90f + .2f * Unit();
            browAngle = 5 * Unit() - 2.5f;
            fullness = shape * shape * (silver ? 1.3f : 1);
        }

        internal static Color32 Dye(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
        internal static Color32 Mix(Color32 a, Color32 b, float t) => Color32.Lerp(a, b, t);
        internal static Color32 Shade(Color32 a, float amount) => new Color32(
            (byte)Mathf.Min(255, a.r * amount), (byte)Mathf.Min(255, a.g * amount), (byte)Mathf.Min(255, a.b * amount), 255);
    }
}
