using System;

namespace Kiyi
{
    public sealed class Model
    {
        public readonly string name, type, engine, fuel, gearbox, traction;
        public readonly int year, cc, hp, nm, price, top;
        public readonly float seconds, consumption;

        public Model(string name, string type, int year, string engine, int cc, int hp, int nm,
            string fuel, string gearbox, string traction, float seconds, int top, float consumption, int price)
        {
            this.name = name;
            this.type = type;
            this.year = year;
            this.engine = engine;
            this.cc = cc;
            this.hp = hp;
            this.nm = nm;
            this.fuel = fuel;
            this.gearbox = gearbox;
            this.traction = traction;
            this.seconds = seconds;
            this.top = top;
            this.consumption = consumption;
            this.price = price;
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Catalog
    {
        public static readonly Model[] Models = {
            new Model("Vera Mito", "Şehir içi", 2019, "1.2 I3 Turbo",1199,110,205,"Benzin","6 ileri manuel","Önden", 9.8f,189,5.3f,590000),
            new Model("Solin Ada", "Sedan", 2020, "1.5 I4 TDi",1498,130,300,"Dizel","7 ileri DCT","Önden", 9.1f,206,4.7f,825000),
            new Model("Astrae GT", "Spor kupé", 2022, "2.0 I4 Turbo",1998,282,390,"Benzin","8 ileri otomatik","Arkadan", 5.7f,250,7.4f,1550000),
            new Model("Terra Kaya", "Arazi 4×4", 2021, "2.8 I4 Dizel",2755,204,500,"Dizel","6 ileri otomatik","4×4", 10.1f,181,9.2f,1680000),
            new Model("Colton V8", "Amerikan", 2018, "5.0 V8",5038,462,569,"Benzin","6 ileri manuel","Arkadan", 4.5f,267,13.2f,2290000),
            new Model("Velden S", "Lüks sedan", 2023, "3.0 I6 Turbo",2999,380,520,"Hibrit","9 ileri otomatik","Dört çeker", 5.1f,250,7.1f,3150000),
            new Model("Miray 76", "Klasik kupé", 1976, "2.4 I6",2393,155,206,"Benzin","5 ileri manuel","Arkadan", 8.8f,195,11.6f,1100000),
            new Model("Colton Mesa", "Pick-up", 2020, "3.5 V6 Turbo",3496,375,637,"Benzin","10 ileri otomatik","4×4", 6.2f,185,12.7f,1730000),
            new Model("Veloce R", "Süper spor", 2024, "4.0 V8 Biturbo",3990,651,760,"Benzin","8 ileri DCT","Arkadan", 3.1f,327,12.5f,5275000),
            new Model("Solin Rota", "Station wagon", 2017, "1.6 I4",1598,122,160,"Benzin","6 ileri manuel","Önden", 10.7f,188,6.8f,680000),
            new Model("Vera RS", "Ralli", 2021, "1.6 I3 Turbo",1618,265,360,"Benzin","6 ileri manuel","Dört çeker", 5.5f,230,8.2f,1420000),
            new Model("Velden X", "Lüks SUV", 2022, "3.0 V6 Dizel",2967,320,680,"Dizel","8 ileri otomatik","Dört çeker", 5.9f,246,8.9f,2730000)
        };

        public static readonly string[] Paints = {
            "Mercan", "Okyanus", "İnci", "Gece", "Mandalina", "Turkuaz", "Grafit", "Menekşe", "Orman", "Güneş"
        };
        public static readonly string[] Colors = {
            "ED374A", "2477E9", "E7EDF3", "21273B", "FF6A24", "00BCA8", "828FA3", "854CCB", "168365", "FFBD24"
        };
        static readonly string[] Men = {"Kerem","Can","Baran","Mert","Ali","Emre","Umut","Aras","Bora","Yağız","Cem","Ozan","Ege","Kaan","Tolga","Onur"};
        static readonly string[] Women = {"İpek","Defne","Ceren","Leyla","Zeynep","Derya","Buse","İrem","Ela","Seda","Aylin","Mina","Gül","Melis","Gamze","Ece"};
        static readonly string[] Surnames = {"Kaya","Aydın","Yalçın","Uçar","Şen","Erol","Ekinci","Yıldız","Demir","Çelik","Güneş","Şahin","Gür","Altın","Kurt","Bayrak","Doğan"};
        public static bool Female(int id) => (id % 7 == 0) != (id % 2 == 0);
        public static string Person(int id) => (Female(id) ? Women : Men)[(id*7%16+16)%16] + " " + Surnames[(id*11%17+17)%17];
        public static int Round(double amount) => (int)Math.Round(amount/100) * 100;
    }
}
