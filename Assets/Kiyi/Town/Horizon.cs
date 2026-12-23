using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            void Horizon()
            {
                StartBlock("Toroslar");
                // The skyline reaches (213, 293), radius 363 m. Even the chords
                // connecting adjacent foothills stay beyond 385 m at the corners.
                for (int layer = 0; layer < 3; layer++)
                {
                    float radius = 426 + 65 * layer;
                    float span = layer == 0 ? 2.19f : layer == 1 ? 2.45f : 2.7f;
                    int low = layer == 0 ? 0x517E72 : layer == 1 ? 0x53798C : 0x647FA0;
                    int high = layer == 0 ? 0x699378 : layer == 1 ? 0x7695A2 : 0xADC2D0;
                    var a = Vector3.zero;
                    var f = Vector3.zero;
                    var g = Vector3.zero;
                    for (int i = 0; i <= 105; i++)
                    {
                        float t = (float)i / 105;
                        float angle = (t * 2 - 1) * span;
                        float crest = Mathf.Sin(11 * angle + layer) * .21f + Mathf.Cos(23 * angle - layer * 1.3f) * .103f;
                        float envelope = Mathf.Clamp01((.497f - Mathf.Abs(t - .5f)) * 16f);
                        float height = (45 + layer * 48) * (1 + crest + Range(-.127f, .153f)) * envelope;
                        var u = V(Mathf.Sin(angle), 0, Mathf.Cos(angle));
                        var top = u * (radius + Range(8, 22)) + Up * height;
                        var mid = u * (radius - Range(2, 14)) + Up * (height * Range(.21f, .78f));
                        var foot = u * (radius - Range(22, 40)) - Up * 4;
                        if (i > 0)
                        {
                            b.Quad(a, f, mid, foot, Mix(low, high, rng.Next(6,42)), low);
                            b.Tri(f, g, mid, Mix(high, low, rng.Next(12, 39)));
                            b.Tri(g, top, mid, Mix(high, Cream, rng.Next(1, 11)));
                        }
                        a = foot;
                        f = mid;
                        g = top;
                    }
                }
                // One continuous shelf below the city closes the diagonal gaps
                // between the three suburbs and meets the sea along the south.
                b.Box(0, -1, 102, 840, 1.94f, 636, Grass, Pine);
                for (int sign = -1; sign <= 1; sign += 2)
                for (int i = 0; i < 26; i++)
                {
                    float x = sign * Range(230, 258), z = Range(230, 258);
                    grove.Place(block.transform,i%4==0?Plant.Cypress:Plant.Olive,V(x,0,z),Range(.88f,1.29f));
                }
                FinishBlock(true);

                for (int side = 0; side < 4; side++)
                {
                    if (side == 2) continue;
                    StartBlock("Yamaç mahalleleri");
                    Frame(0, 0, side);
                    // Side walks extend to the quay. The north walk spans both corners.
                    float south = side == 1 ? 1 : -1;
                    b.Box(side == 0 ? 0 : south * 1.75f, -.734f, 218.25f,
                        side == 0 ? 441 : 435.5f, 1.532f, 4.5f, Limestone);
                    float center = side == 0 ? 0 : -south * .25f;
                    float length = side == 0 ? 441 : 439.5f;
                    b.Box(center, .45f, 220.25f, length, .9f, .5f, Limestone, Mix(Asphalt, Limestone, 48));
                    b.Box(center, .975f, 220.25f, length, .15f, .5f, Cloud);
                    Solid(center, .525f, 220.25f, length, 1.05f, .5f);
                    for (int j = -18; j <= 18; j++)
                    {
                        float x = j * 11.51f, z = Range(225f, 227f);
                        var species=j%4==0?Plant.Cypress:j%5==0?Plant.Judas:Plant.Olive;
                        grove.Place(block.transform,species,b.Point(V(x,0,z)),Range(.86f,1.33f));
                        if(j%2==0)
                            grove.Place(block.transform,Plant.Judas,b.Point(V(x+5.47f,0,z+3)),.82f);
                    }
                    // Coping, masonry joints and reflectors make the road edge legible at night.
                    for(int k=-18;k<=18;k++)
                    {
                        float x=k*11.7f;
                        b.Box(x,.53f,220.06f,.54f,1.06f,.36f,Limestone);
                        b.Box(x,1.09f,220.1f,.72f,.12f,.58f,Cloud);
                        b.Box(x,.7f,219.86f,.32f,.21f,.05f,Iron);
                        e.Box(x,.7f,219.82f,.2f,.135f,.045f,Gold);
                    }
                    for (int row = 0; row <= 2; row++)
                    for (int j = -11; j <= 11; j++)
                    {
                        // Keep a gap between roofs even at opposite jitter extremes.
                        float x = j * 18.52f + Range(-.8f, .8f);
                        float z = 243.31f + row * 19.98f + Range(-1.5f, 1.5f);
                        float w = Range(12.6f, 15.5f), depth = Range(9.55f, 14.655f);
                        bool tall = row > 0 && Chance(side == 0 ? 44 : 21);
                        float h = (tall ? Range(23, 52) : Range(6.15f, 16.896f)) + row * 4.1f;
                        int tint = tall && Chance(64) ? Pick(Glass) : Pick(Plaster);
                        int trim = Mix(tint, Cream, 57);
                        int glass = Mix(Blue, Sky, rng.Next(8, 61));
                        b.Box(x, h / 2 - .096f, z, w, h, depth, tint, Mix(tint, Iron, 31));
                        b.Box(x, h, z, w + .725f, .564f, depth + .713f, tall ? trim : Pick(Roofs));
                        b.Box(x - 1.75f, h + 1.24f, z + .611f, w * .618f, 2.68f, depth * .57f, Mix(tint, Iron, 21));
                        float face = z - depth / 2 - .24f;
                        if (row==0)
                        {
                            b.Box(x,.55f,face,w,1.16f,.45f,trim);
                            b.Box(x,h-.48f,face,w+.35f,.16f,.62f,Cream);
                            b.Box(x,1.53f,face-.28f,2.7f,3.15f,.27f,Iron);
                            b.Box(x,1.48f,face-.45f,2.12f,2.96f,.15f,Timber);
                            b.Box(x,3.19f,face-.68f,3.5f,.2f,1.56f,trim);
                            for(int sidePost=-1;sidePost<=1;sidePost+=2)
                                b.Box(x+sidePost*(w*.5f-.24f),h*.49f,face,.49f,h*.98f,.54f,trim);
                        }
                        for (float y = h - 2.21f; y > 1.51f; y -= 3.35f)
                        {
                            if (tall)
                            {
                                b.Wall(x, y, face, w - .548f, 2.184f, glass, Blue);
                                if (Chance(33)) e.Wall(x + Range(-3, 3), y, face - .177f, 2.046f, 1.845f, Sky, Blue);
                            }
                            else
                            {
                                for (int jx = -1; jx <= 1; jx++)
                                {
                                    float wx=x+jx*w*.304f;
                                    if(row==0)
                                    {
                                        if(jx==0 && y<4.3f) continue;
                                        b.Box(wx,y,face+.09f,w*.201f,2.18f,.12f,Cream);
                                        b.Box(wx,y-.99f,face-.13f,w*.218f,.15f,.48f,trim);
                                        b.Box(wx,y,face-.035f,.085f,1.9f,.1f,Iron);
                                        if(jx==0 && y>4)
                                        {
                                            b.Box(wx,y-1,face-.54f,4.45f,.2f,1.36f,Cream);
                                            b.Box(wx,y-.5f,face-1.18f,4.4f,.92f,.13f,Iron);
                                            b.Box(wx,y,face-1.18f,4.5f,.12f,.19f,Timber);
                                        }
                                    }
                                    (Chance(24)?e:b).Wall(wx,y,face,w*.178f,1.854f,glass,Blue);
                                }
                            }
                        }
                    }
                    FinishBlock(true);
                }
            }
        }
    }
}
