using System;

namespace Kiyi
{
    public enum Job { Wash, Repair, Tune, Paint }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Property
    {
        public readonly string name, area;
        public readonly int price, size, slots;
        public Property(string name,string area,int price,int size,int slots)
        {
            this.name=name; this.area=area; this.price=price; this.size=size; this.slots=slots;
        }
        public bool Home => slots==0;
        public static readonly Property[] All = {
            new Property("Merkez Galeri","Çarşı",0,420,5),
            new Property("Bulvar Galeri","Çınarlı",1650000,640,8),
            new Property("Panorama Galeri","Kuzeypark",3580000,880,12),
            new Property("Palmiye Villa","Günbatımı",2290000,310,0),
            new Property("Yalı Konak","Koyburnu",5150000,560,0)
        };
    }

    [Serializable]
    public sealed class Decor
    {
        public int wall, floor, pattern;
        public Decor(int wall=0,int floor=0,int pattern=0)
        {
            this.wall=wall; this.floor=floor; this.pattern=pattern;
        }
    }

    public sealed partial class Business
    {
        public int ownedSites=1, raceCar, won, lost, lastWorkDay, lastPrizeDay, lastWagerWin;
        public Decor[] styles = {new Decor(),new Decor(1,1,1),new Decor(2,2,2)};
        public Car rival;
        public bool wager;
        public bool Owns(int site) => site>=0 && site<Property.All.Length && (ownedSites & (1<<site))!=0;
        public bool Acquire(int site)
        {
            if(site<0 || site>=Property.All.Length || raceCar!=0) return Reject("Şu an taşınamazsın.");
            var p=Property.All[site];
            if(Owns(site) && (p.Home || activeShop==site)) return Reject("Bu mülk zaten senin.");
            if(!p.Home && p.slots<cars.Count) return Reject("Tüm stok buraya sığmıyor.");
            int amount=Owns(site)?0:p.price;
            if(amount>cash) return Reject("Bakiye yetersiz.");
            ownedSites|=1<<site;
            if(!p.Home) activeShop=site;
            Record(p.name+(p.Home?" satın alındı":" • Galeri taşındı"),-amount);
            return true;
        }

        public bool Decorate(int wall,int floor,int pattern)
        {
            if(wall<0||wall>5||floor<0||floor>5||pattern<0||pattern>2) return false;
            var old=styles[activeShop];
            if(wall==old.wall && floor==old.floor && pattern==old.pattern) return Reject("Zaten bu tasarım kullanılıyor.");
            if(cash<6000) return Reject("Bakiye yetersiz.");
            styles[activeShop]=new Decor(wall,floor,pattern);
            Record("Galeri yenilendi",-6000);
            return true;
        }

        public int Quote(Car c,Job job)
        {
            switch(job)
            {
                case Job.Wash: return c.dirt>0 ? 900 : 0;
                case Job.Paint: return 14500;
                case Job.Repair: return c.Condition>=100 ? 0 : Catalog.Round((100-c.Condition)*c.Spec.price*.0022);
                case Job.Tune: return c.tune>=3 ? 0 : Catalog.Round(c.Spec.price*(.03+.006*c.tune));
                default: return 0;
            }
        }

        public bool Service(int id,Job job,int color=0)
        {
            var c=Owned(id);
            if(c==null||raceCar!=0) return Reject("Araca erişilemiyor.");
            int fee=Quote(c,job);
            if(fee<=0) return Reject("Bu işlem gerekmiyor.");
            if(fee>cash) return Reject("Bakiye yetersiz.");
            string detail;
            switch(job)
            {
                case Job.Wash:
                    c.dirt=0; detail="Yıkama tamamlandı";
                    break;
                case Job.Repair:
                    c.motor=c.body=c.tires=100;
                    detail="Motor, kaporta ve lastikler yenilendi";
                    break;
                case Job.Tune:
                    c.tune++;
                    c.certified=false;
                    detail="Performans kiti • Aşama "+c.tune;
                    break;
                case Job.Paint:
                    if(color<0||color>=Catalog.Paints.Length||c.color==color) return Reject("Farklı bir renk seç.");
                    c.color=color; c.dirt=0;
                    detail=Catalog.Paints[color]+" kaplama uygulandı";
                    break;
                default: return false;
            }
            if(job==Job.Tune||job==Job.Paint)
            {
                c.photo=0;
                Unlist(c);
            }
            c.cost+=fee;
            Record(detail,-fee);
            return true;
        }

        public bool Work(System.Predicate<Car> displayed=null)
        {
            if(lastWorkDay==day) return Reject("Bugünkü aracılık işi bitti.");
            lastWorkDay=day;
            Record("Araç teslim komisyonu",65000);
            Advance(180,displayed);
            return true;
        }

        public Car RivalFor(Car player)
        {
            int model = (player.model+day)%Catalog.Models.Length;
            for(int i=0;i<Catalog.Models.Length;i++)
            {
                var m=Catalog.Models[model];
                if(model!=player.model && m.price<=player.Spec.price*1.45 && m.price>=player.Spec.price*.6) break;
                model=(model+1)%Catalog.Models.Length;
            }
            return Car.Generate(nextId,model,Source.Rival,day*421+player.id);
        }

        public bool StartRace(int id,bool stake)
        {
            var c=Owned(id);
            if(c==null||raceCar!=0) return Reject("Yarış başlatılamadı.");
            if(stake&&cars.Count<2) return Reject("Son aracını riske atamazsın.");
            if(stake&&cars.Count>=Capacity) return Reject("Ödül için galeride bir boş yer gerekli.");
            if(stake&&lastWagerWin==day) return Reject("Bugün bir araç kazandın. Yeni rakip yarın gelecek.");
            raceCar=id;
            wager=stake;
            rival=RivalFor(c);
            nextId++;
            c.buyers.Clear();
            return true;
        }

        public bool EndRace(bool success)
        {
            var c=Owned(raceCar);
            if(c==null||rival==null||raceCar==0) return Reject("Etkin yarış yok.");
            raceCar=0;
            if(success)
            {
                won++;
                reputation+=wager?4:1;
                if(wager)
                {
                    lastWagerWin=day;
                    Accept(rival,0);
                    Record("Yeni araç kazandın • "+rival.Name,0);
                }
                else
                {
                    Record("Antrenman zaferi",lastPrizeDay==day ? 0 : 45000);
                    lastPrizeDay=day;
                }
            }
            else
            {
                lost++;
                if(wager) cars.Remove(c);
                Record(wager ? "Rakibin "+c.Name+" aracını aldı" : "Antrenmanı rakibin kazandı",0);
            }
            rival=null;
            wager=false;
            return true;
        }
    }
}
