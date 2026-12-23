using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            static readonly string[] Shops =
            {
                "MERCAN BALIK", "SANDAL KAFE", "LİMAN MUTFAK", "GÜNEŞ OTEL", "DEFNE PİDE",
                "SAHİL FIRINI", "MAVİ YELKEN", "İSKELE ÇAY", "ÇAPA BÜFE", "YAKAMOZ",
                "SÜMBÜL ÇİÇEK", "KÖŞE KİTAP", "NAR LOKANTA", "SELİN ECZANE", "ADA OPTİK",
                "KUMSAL KAFE", "KAYIKÇI", "ÇAM TERZİ", "İNCİ TATLI", "KARDELEN",
                "FENER SAAT", "TURUNÇ", "KAVUN MANAV", "YAYLA SÜT", "ÇINAR KAHVE",
                "BULUT PASTANE", "ŞAFAK BAKKAL", "YAZ DONDURMA", "KOYU MAVİ", "HAN BÖREK",
                "ARGAÇ DOKUMA", "LEYLEK TUR", "MİNİK OYUN", "ÇİZGİ SANAT", "KUPA ÇAY",
                "TUZ BİBER", "ZARİF TERZİ", "SERA ÇİÇEK", "BEREKET MANAV", "ÇATI EV",
                "GÖLGE KAFE", "PALMİYE OTEL", "GÜNEY KIRTASİYE", "GÜL LOKUM", "SAZ MÜZİK",
                "KUMRU FIRIN", "RENK BOYA", "UÇURTMA", "MARTI LOKANTA", "DİBEK KAHVE",
                "MUTLU EV", "AY IŞIĞI", "DALGA SPOR", "KİRAZ TATLI", "ÖZEN ÇİÇEK",
                "SİNCAP KURUYEMİŞ", "HANDE TAKI", "BAHAR KİTAP", "DURU TEKSTİL", "TEPE KASAP"
            };
            static readonly int[] Canopies = { 0xD34D40, 0x278B84, 0x297594, 0xDF8E38, 0x338269, 0xBF5659, 0x2273A2 };

            void Shop(float width, float z, int index)
            {
                string label = Shops[index % Shops.Length];
                int stripe = label.Contains("ECZANE") ? 0xC53836 : Pick(Canopies);
                int panel = Mix(stripe, Ink, Chance(45) ? 35 : 66);
                int post = Chance(50) ? Mix(panel, Cloud, 19) : Iron;
                float span = width - .64f;
                b.Box(0, 3.43f, z - .16f, span, .98f, .37f, panel, Mix(panel, Ink, 32));
                b.Box(0, 3.93f, z - .18f, span + .09f, .087f, .46f, Cream);
                d.Wall(0, 3.012f, z - .36f, span - .26f, .045f, Sun);
                d.Wall(0, 3.836f, z - .36f, span - .26f, .026f, Gold);
                for (int k = -1; k <= 1; k += 2)
                {
                    float end = k * (span * .5f - .17f);
                    d.Wall(end, 3.424f, z - .36f, .032f, .82f, Gold);
                    d.Box(end - k * .72f, 3.84f, z - .528f, .058f, .064f, .423f, Iron);
                    d.Post(end - k * .72f, 3.68f, z - .724f, .16f, .146f, .056f, Iron, 8);
                    e.Wall(end - k * .72f, 3.655f, z - .725f, .189f, .042f, Sun);
                }
                Lettering(e, label, 0, 3.42f, z - .365f, .55f, span - 1.05f, Cloud);

                const int bays = 5;
                int door = Chance(50) ? 2 : Chance(50) ? 1 : 3;
                float pitch = span / bays;
                b.Wall(0, 1.51f, z - .081f, span, 2.89f, post);
                for (int i = 0; i < bays; i++)
                {
                    bool entry = door == i;
                    float x = (i - 2) * pitch;
                    float h = entry ? 2.68f : 2.33f, y = entry ? 1.46f : 1.63f;
                    int glazing = Mix(Sky, panel, entry ? 22 : 43);
                    (i == door || i % 2 == 0 ? e : b).Wall(x, y, z - .121f, pitch - .13f, h, glazing, Ink);
                    d.Wall(x, 2.37f, z - .164f, pitch - .1f, .08f, post);
                    d.Box(x - pitch / 2, 1.49f, z - .102f, .105f, 2.915f, .19f, post);
                    float left = x - pitch * .4f;
                    if (entry)
                    {
                        d.Box(x, .095f, z - .247f, pitch, .124f, .51f, Limestone, Iron);
                        d.Wall(x, .28f, z - .17f, pitch - .12f, .24f, post, Ink);
                        d.Wall(x, 1.25f, z - .178f, .099f, 2.32f, post);
                        for (int j = -1; j <= 1; j += 2)
                            d.Box(x + j * .152f, 1.08f, z - .229f, .052f, .66f, .086f, Gold);
                    }
                    else
                    {
                        d.Wall(x, .245f, z - .154f, pitch - .14f, .32f, panel, Ink);
                        d.Wall(x, .254f, z - .17f, pitch - .35f, .147f, Mix(panel, Cloud, 16), panel);
                        d.Box(x, .45f, z - .13f, pitch - .057f, .125f, .35f, Cream, Limestone);
                        // Pendant lights and displays under the reflected sky.
                        float lamp = x - pitch * .236f;
                        d.Wall(lamp, 2.156f, z - .152f, .026f, .38f, Ink);
                        d.Quad(V(lamp - .21f, 1.82f, z - .16f), V(lamp - .061f, 1.99f, z - .16f),
                            V(lamp + .061f, 1.99f, z - .16f), V(lamp + .21f, 1.82f, z - .16f), Copper, Ink);
                        e.Wall(lamp, 1.793f, z - .159f, .366f, .059f, Sun);
                        if ((index + i) % 3 != 0)
                        {
                            float shelf = .73f + .072f * i;
                            d.Wall(x, shelf, z - .161f, pitch - .26f, .082f, Timber, Iron);
                            for (int item = 0; item < 7; item++)
                            {
                                float px = x + pitch * (item - 3) * .108f;
                                float size = .17f + ((index + item * 3 + i) % 5) * .054f;
                                int tint = item % 3 == 0 ? Sun : item % 3 == 1 ? stripe : Limestone;
                                d.Wall(px, shelf + .041f + size / 2, z - .157f, pitch * .088f, size,
                                    Mix(tint, glazing, 38), Mix(tint, Ink, 58));
                                d.Wall(px, shelf + size * .49f, z - .169f, pitch * .067f, .047f, Cream);
                            }
                        }
                        // A band of sky reflected across the top of each display window.
                        d.Quad(V(left, 1.52f, z - .147f), V(left + .54f, 2.29f, z - .147f),
                            V(left + .83f, 2.29f, z - .147f), V(left + .29f, 1.52f, z - .147f), Mix(Sky, glazing, 40), Mix(glazing, Ink, 45));
                        if ((index + i) % 3 == 0)
                        {
                            d.Wall(x + .3f, 1.41f, z - .178f, .71f, 1.04f, Cream);
                            d.Wall(x + .3f, 1.52f, z - .193f, .62f, .66f, stripe, panel);
                            d.Wall(x + .3f, 1.083f, z - .193f, .53f, .066f, panel);
                            d.Wall(x + .23f, .977f, z - .193f, .39f, .041f, panel);
                        }
                    }
                }

                RetailDisplay(label, span, z, door, stripe);

                // The angle and valance are visible from across the street and from underneath.
                int stripes = Chance(65) ? 25 : 1;
                float piece = span / stripes;
                for (int i = 0; i < stripes; i++)
                {
                    float x = -span / 2 + piece * i;
                    int cloth = (i & 1) == 0 ? stripe : Cloud;
                    float front = z - 1.64f;
                    var a = V(x, 2.59f, front);
                    var q = V(x + piece, 2.59f, front);
                    var c = V(x + piece, 2.982f, z - .163f);
                    var f = V(x, 2.982f, z - .163f);
                    b.Quad(a, f, c, q, Mix(cloth, Iron, 22), cloth);
                    d.Quad(q, c, f, a, Mix(cloth, Iron, 15), cloth);
                    b.Wall(x + piece / 2, 2.49f, front, piece, .205f, cloth, Mix(cloth, Iron, 18));
                    if (stripes > 1)
                    {
                        int hem = Mix(cloth, Iron, 18);
                        d.Quad(V(x + piece * .21f, 2.323f, front), V(x, 2.3875f, front),
                            V(x + piece, 2.3875f, front), V(x + piece * .79f, 2.323f, front), hem, cloth);
                        d.Tri(V(x + piece * .21f, 2.323f, front), V(x + piece * .79f, 2.323f, front),
                            V(x + piece * .5f, 2.297f, front), cloth);
                    }
                    if (i == 0) d.Tri(a, V(x, 2.59f, f.z), f, cloth);
                    if (i == stripes - 1) d.Tri(q, c, V(q.x, 2.59f, c.z), cloth);
                }

                if (stripes == 1)
                    e.Wall(0, 2.432f, z - 1.65f, span - .04f, .056f, Cream);
                for (int k = -1; k <= 1; k += 2)
                {
                    float px = k * (span / 2 - .23f);
                    d.Rod(V(px, 2.11f, z - .21f), V(px, 2.56f, z - 1.59f), .03f, .03f, post);
                    d.Post(px, .04f, z - .77f, .67f, .24f, .34f, Tile);
                    Crown(V(px, .945f, z - .77f), .435f, .56f, .422f, Leaf, d);
                }
            }

            // Bespoke monoline shop letters. The paths share the window mesh, including dotted vowels.
            // Each pair is one (x,y) point in a 6 x 8 em with the origin at the baseline.
            static string Glyph(char c)
            {
                switch (c)
                {
                    case 'A': return "00284860 1353";
                    case 'B': return "00084867554404 4453614000";
                    case 'C': return "6758180701105061";
                    case 'Ç': return "6758180701105061 303a2b";
                    case 'D': return "00083866623000";
                    case 'E': return "68080060 0454";
                    case 'F': return "680800 0454";
                    case 'G': return "67581807011050616434";
                    case 'Ğ': return "67581807011050616434 193959";
                    case 'H': return "0008 0464 6068";
                    case 'I': return "3038";
                    case 'İ': return "3038 3939";
                    case 'J': return "0210406268";
                    case 'K': return "0008 0368 2460";
                    case 'L': return "080060";
                    case 'M': return "0008336860";
                    case 'N': return "00086068";
                    case 'O': return "20100107185867615020";
                    case 'Ö': return "20100107185867615020 1919 5959";
                    case 'P': return "00084867654404";
                    case 'R': return "00084867654404 3460";
                    case 'S': return "675818070514546361501001";
                    case 'Ş': return "675818070514546361501001 303a2b";
                    case 'T': return "0868 3830";
                    case 'U': return "080110506168";
                    case 'Ü': return "080110506168 1919 5959";
                    case 'V': return "083068";
                    case 'Y': return "083468 3430";
                    case 'Z': return "08680060";
                    default: return "";
                }
            }

            static float Advance(char c) => c == ' ' ? 4.65f : (c == 'I' || c == 'İ') ? 3.98f : 8.96f;

            static void Lettering(Batch batch, string label, float x, float y, float z, float height, float width, int color)
            {
                float length = 0;
                foreach (char ch in label) length += Advance(ch);
                float unit = Mathf.Min(height / 9f, width / length);
                float origin = x - length * unit / 2;
                foreach (char ch in label)
                {
                    float advance = Advance(ch) * unit;
                    var pos = V(origin + advance / 2, y, z);
                    string glyph = Glyph(ch);
                    Vector3 prev = pos;
                    bool pen = false;
                    for (int i = 0; i < glyph.Length; )
                    {
                        if (glyph[i] == ' ') { i++; pen = false; continue; }
                        int dx = glyph[i++] - '0';
                        char code = glyph[i++];
                        float dy = code == 'a' ? -.85f : code == 'b' ? -1.33f : code == '9' ? 10.05f : code - '0';
                        var next = pos + V((dx - 3) * unit, (dy - 4) * unit, 0);
                        if (pen)
                        {
                            var axis = (next - prev).normalized;
                            if (axis.sqrMagnitude < .01f)
                                batch.Wall(next.x, next.y, z, 1.49f * unit, 1.49f * unit, color);
                            else
                            {
                                var cross = V(-axis.y, axis.x, 0) * (.659f * unit);
                                var cap = axis * (.453f * unit);
                                batch.Quad(prev - cross - cap, prev + cross - cap, next + cross + cap, next - cross + cap, color);
                            }
                        }
                        prev = next;
                        pen = true;
                    }
                    origin += advance;
                }
            }
        }
    }
}
