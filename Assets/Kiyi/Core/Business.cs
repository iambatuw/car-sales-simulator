using System;
using System.Collections.Generic;
using System.Globalization;

namespace Kiyi
{
    [Serializable]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class Business
    {
        public const int ReportFee = 3500;
        public const int Version = 1;
        public int version = Version;
        public int nextId = 100, day = 1, minutes = 600, reputation, activeShop, sold, purchased, published;
        public long cash = 420000, profit;
        public int firstPurchaseDay;
        int Now => day*1440+minutes;
        public List<Car> cars = new List<Car>(), offers = new List<Car>();
        public List<string> ledger = new List<string>();
        [NonSerialized] public string message;
        public static readonly string[] Days = {"Cuma","Cumartesi","Pazar","Pazartesi","Salı","Çarşamba","Perşembe"};
        public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        public static string Money(long n) => n.ToString("N0", Tr)+" ₺";
        public int Capacity => activeShop==0 ? 5 : activeShop==1 ? 8 : 12;
        public bool MarketOpen => day%7==2;
        public string Weekday => Days[(day-1)%7];
        public string Clock => (minutes/60).ToString("00")+":"+(minutes%60).ToString("00");
        public bool ShowroomOpen => minutes>=480 && minutes<1260;
        public Car Owned(int id) => cars.Find(c=>c.id==id);
        public Car Offer(int id) => offers.Find(c=>c.id==id);
        public int Customers
        {
            get { int n=0; foreach(var c in cars) n+=c.buyers.Count; return n; }
        }

        public static Business New()
        {
            var g = new Business();
            g.RefreshOffers();
            return g;
        }

        public static Business Showcase()
        {
            var g = new Business();
            g.Stock(0,5);
            g.Stock(2,0);
            g.Stock(3,4);
            g.Queue(g.cars[0], Interest.Discount);
            g.Queue(g.cars[0], Interest.Report);
            g.Queue(g.cars[1], Interest.Report);
            g.Queue(g.cars[2], Interest.Immediate);
            g.RefreshOffers();
            return g;
        }

        void Stock(int model,int color)
        {
            var c = Car.Generate(nextId++,model,Source.Stock,133+model);
            c.dirt=0;
            c.color=color;
            c.cost=Catalog.Round(c.Value*.79);
            c.ask=Catalog.Round(c.Value*1.03);
            cars.Add(c);
        }

        void RefreshOffers()
        {
            offers.Clear();
            var r = new Random(day*193);
            const int webCount = 9;
            for(int i=0; i<webCount; i++)
                offers.Add(Car.Generate(nextId++,i==0?0:(i*5+day*3)%Catalog.Models.Length,Source.Web,r.Next()));
            if(purchased==0 && cars.Count==0)
            {
                var starter=offers[0];
                starter.ask=Math.Min(starter.ask,360000);
                starter.floor=Math.Min(starter.floor,Catalog.Round(starter.ask*.94));
            }
            if(MarketOpen)
                for(int i=0;i<6;i++)
                    offers.Add(Car.Generate(nextId++,i==0?0:(i*7+day)%Catalog.Models.Length,Source.Market,r.Next()));
        }

        public void Advance(int delta,System.Predicate<Car> displayed=null)
        {
            if(delta<=0) return;
            while(delta>0)
            {
                int step = Math.Min(delta,20-minutes%20);
                minutes+=step;
                delta-=step;
                if(minutes>=1440)
                {
                    minutes=0;
                    day++;
                    RefreshOffers();
                }
                if(minutes==540 && purchased>0 && day>firstPurchaseDay && !offers.Exists(c=>c.source==Source.Visitor))
                    offers.Add(Car.Generate(nextId++,new Random(day*193).Next(Catalog.Models.Length),Source.Visitor,day*397));
                if(minutes==1260) foreach(var c in cars) c.buyers.Clear();
                if(!ShowroomOpen || minutes%20!=0) continue;
                Car next=null;
                foreach(var c in cars)
                {
                    if(c.id==raceCar || c.buyers.Count>=3 || Now<c.nextBuyerMinute || (displayed!=null&&!displayed(c))) continue;
                    if(c.ask>c.Value*1.20 && minutes%120!=0) continue;
                    if(next==null || c.nextBuyerMinute<next.nextBuyerMinute) next=c;
                }
                if(next!=null) Queue(next,(Interest)((nextId+day)%3));
            }
        }

        void Queue(Car c, Interest interest)
        {
            int id=nextId++;
            var r = new Random(id*163);
            double ratio = interest==Interest.Discount ? .91 : interest==Interest.Report ? 1.01 : 1.04;
            int limit=Catalog.Round(c.Value*(ratio+r.NextDouble()*.07+Math.Min(.035,reputation*.0004)));
            int opening = Catalog.Round(limit*(interest==Interest.Immediate ? 1 : .94));
            int asking = c.ask>0 ? c.ask : c.Value;
            c.buyers.Add(new Buyer { id=id, interest=interest, limit=limit, cash=Math.Min(asking,opening) });
            c.nextBuyerMinute=Now+(c.listed?40:100);
        }

        bool Reject(string reason)
        {
            message=reason;
            return false;
        }

        void Record(string label,long amount)
        {
            cash+=amount;
            message=label+(amount==0 ? "" : "   "+(amount>0?"+":"")+Money(amount));
            ledger.Insert(0, day+". gün   "+Clock+"     "+message);
            if(ledger.Count>40) ledger.RemoveAt(ledger.Count-1);
        }

        public bool Buy(int id,int price)
        {
            var c=Offer(id);
            if(c==null || (c.source==Source.Market&&!MarketOpen)) return Reject("Bu teklif artık geçerli değil.");
            if(cars.Count>=Capacity) return Reject("Galeri dolu. Önce bir araç sat veya daha büyük bir galeriye taşın.");
            if(wager && cars.Count==Capacity-1) return Reject("Son yer yarış ödülü için ayrıldı.");
            if(price<=0 || price>c.ask) return Reject("Satış bedelini kontrol et.");
            if(price<c.floor) return Reject("Satıcı son fiyatını söyledi. En az "+Money(c.floor)+" istiyor.");
            if(price>cash) return Reject("Bakiye yetersiz.");
            offers.Remove(c);
            Accept(c,price);
            if(purchased==0) firstPurchaseDay=day;
            purchased++;
            Record(c.Name+" alındı",-price);
            return true;
        }

        void Accept(Car c,int price)
        {
            c.source=Source.Stock;
            c.cost=price;
            c.ask=Catalog.Round(c.Value*1.04);
            c.floor=0;
            c.nextBuyerMinute=Now+30;
            cars.Add(c);
        }

        public bool Certify(int id)
        {
            var c=Owned(id);
            if(c==null || c.certified) return Reject("Yeni rapor gerekmiyor.");
            if(cash<ReportFee) return Reject("Ekspertiz için bakiye yetersiz.");
            c.certified=true;
            c.cost+=ReportFee;
            Record(c.Name+" ekspertiz belgesi",-ReportFee);
            return true;
        }

        public bool Dismiss(int id,int buyerId)
        {
            var c=Owned(id);
            if(c==null||c.buyers.Count==0||c.buyers[0].id!=buyerId) return false;
            c.buyers.RemoveAt(0);
            message="Müşteri ayrıldı.";
            return true;
        }

        public bool Sell(int id,int buyerId,int price)
        {
            var c=Owned(id);
            if(c==null||c.buyers.Count==0||c.buyers[0].id!=buyerId) return Reject("Bu görüşme sona erdi.");
            if(id==raceCar || (wager && cars.Count<=2)) return Reject("Bu aracı satmak için yarışın bitmesini bekle.");
            var b=c.buyers[0];
            if(b.wantsReport&&!c.certified) return Reject("Müşteri onaylı ekspertiz istiyor.");
            if(price<=0) return Reject("Geçerli bir fiyat seç.");
            if(price>b.limit)
            {
                b.attempts++;
                if(b.attempts>=3)
                {
                    Dismiss(id,buyerId);
                    return Reject("Üçüncü teklif yüksek geldi. Müşteri ayrıldı.");
                }
                b.cash=Math.Min(b.limit,Catalog.Round((b.cash+b.limit)*.5));
                return Reject("Bu bedel bütçemi aşıyor. "+Money(b.cash)+" verebilirim.");
            }
            cars.Remove(c);
            sold++;
            profit+=price-c.cost;
            reputation+=c.certified?3:2;
            Record(c.Name+" satıldı",price);
            return true;
        }

        public bool Publish(int id,int price)
        {
            var c=Owned(id);
            if(c==null||c.photo<=0) return Reject("Önce aracın fotoğrafını çek.");
            if(price<c.Value*.5||price>c.Value*2) return Reject("Fiyat rayicin %50 ile %200'ü arasında olmalı.");
            if(!c.listed)
            {
                published++;
                c.nextBuyerMinute=Math.Min(c.nextBuyerMinute,Now+40);
            }
            c.listed=true;
            c.ask=price;
            message=c.Name+" • İlan yayında.";
            return true;
        }

        public void Unlist(Car c)
        {
            c.listed=false;
            c.ask=Catalog.Round(c.Value*1.04);
            message="İlan yayından kaldırıldı.";
        }
    }
}
