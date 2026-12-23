using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            Texture2D grain;

            void Streets()
            {
                // One tiling stochastic field supplies aggregate, paint wear and the small water ripples.
                const int size = 256;
                grain = owner.Keep(new Texture2D(size, size, TextureFormat.R8, true, true)
                {
                    name = "Kıyı tanecikleri", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear
                });
                var samples = new byte[size * size];
                new System.Random(977).NextBytes(samples);
                grain.SetPixelData(samples, 0);
                grain.Apply(true, true);
                var street = Material("KiyiStreets", "Taş döşeme ve asfalt");
                street.SetTexture("_Grain", grain);

                StartBlock("Sokaklar");
                b.Floor(0, 0, 0, 432, 432, Asphalt);
                for (int x = -180; x <= 180; x += 60)
                for (int z = -180; z <= 180; z += 60)
                    b.Box(x, .013f, z, 48, .024f, 48, 0xC9C9C0);
                b.Draw(owner, block.transform, street, false);

                for (int u = -210; u <= 210; u += 60)
                for (int v = -180; v <= 180; v += 60)
                for (int j = 0; j < 2; j++)
                {
                    if (j == 0) Frame(u, v);
                    else Frame(v, u, 1);
                    int sign = u == -210 ? 1 : u == 210 ? -1 : Chance(50) ? 1 : -1;
                    float mx = sign * 4.54f;
                    float mz = Range(-9, 9);
                    b.Post(mx, .003f, mz, .004f, .418f, .418f, Iron, 12);
                    b.Post(mx, .007f, mz, .002f, .342f, .342f, 0x536273, 12);
                    for (int i = -2; i <= 2; i++)
                        b.Floor(mx, .011f, mz + i * .095f, .45f - .061f * Mathf.Abs(i), .032f, Iron);
                    b.Floor(sign * 5.76f, .006f, 15.5f, .349f, .78f, Iron);
                    for (int i = -3; i <= 3; i++)
                        b.Floor(sign * 5.76f, .012f, 15.5f + i * .102f, .307f, .045f, Asphalt);
                }
                FinishBlock(true);
            }
        }
    }
}
