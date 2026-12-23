using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Business;
using static Kiyi.TypeFace;
using static UnityEngine.TextAnchor;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        bool marketBrowse;

        void OpenOffice(Page page,bool remote=false)
        {
            atComputer=!remote;
            marketBrowse=remote && page==Page.Office;
            browse=0;
            Show(page);
        }

        void Computer(RectTransform content)
        {
            bool stock=ScreenMode==Page.Stock;
            bool market=marketBrowse && ScreenMode==Page.Office && Game.MarketOpen;
            if(!atComputer && !stock && !market) { Show(Page.Walk);return; }

            var p=Modal(content,market?"Oto pazarı":atComputer?TownMap.Places[Game.activeShop]:"Araçlarım",
                market?"CUMARTESİ":atComputer?"KIYI  /  MASAÜSTÜ":"HIZLI ERİŞİM");
            if(atComputer)
            {
                ui.Btn(p,"Masaüstü",911,22,177,44,Back,Graphite,White,Symbol.Monitor,18);
                ui.Fill(p,32,96,1120,50,"0A1C2B");
                void Tab(Page page,string label,int x,int width)
                {
                    bool chosen=ScreenMode==page;
                    var tab=ui.Fill(p,x,96,width,50,chosen?"244358":"132D40");
                    var tabButton=ui.Click(tab,()=>{if(!chosen) OpenOffice(page);},label);
                    if(chosen)preferredFocus=tabButton;
                    if(chosen)ui.Fill(tab.transform,0,46,width,4,Gold);
                    ui.Txt(tab.transform,label,5,0,width-10,46,20,chosen?Gold:White,Bold,MiddleCenter);
                }
                Tab(Page.Office,"Bireysel ilanlar",32,242);
                Tab(Page.Stock,"Stok ve ilanlar",276,240);
                Tab(Page.Shop,"Mülkler",518,208);
                Tab(Page.Ledger,"Hesaplar",728,210);
                Tab(Page.Day,"Takvim",940,212);
            }
            else
            {
                ui.Fill(p,32,98,1120,48,Graphite,.85f,7);
                ui.Icon(p,market?Symbol.Store:Symbol.Garage,48,109,26,Aqua);
                ui.Txt(p,market?"Bir araç seç ve satıcıya teklif ver.":"Sürüş veya fotoğraf için bir araç seç. İlanları ofisten yönetebilirsin.",
                    86,98,798,48,18,White,Bold);
                ui.Txt(p,Game.Weekday+"    "+Game.Clock,890,98,244,48,18,Aqua,Bold,MiddleRight);
            }

            var body=ui.Group(p,32,162,1120,512);
            switch(ScreenMode)
            {
                case Page.Shop: OfficeProperties(body);break;
                case Page.Ledger: OfficeLedger(body);break;
                case Page.Day: OfficeDay(body);break;
                default: OfficeCars(body,stock,market);break;
            }
        }

        void OfficePager(RectTransform p,int x,int y,int pages)
        {
            void MovePage(int delta)
            {
                browse=Mathf.Clamp(browse+delta,0,pages-1);
                Draw();
            }
            ui.Mini(p,Symbol.Back,x,y,42,browse>0?()=>MovePage(-1):null);
            ui.Txt(p,(browse+1)+"  /  "+pages,x+46,y,91,42,18,White,Bold,MiddleCenter);
            ui.Mini(p,Symbol.Arrow,x+141,y,42,browse+1<pages?()=>MovePage(1):null);
        }

        void OfficeCars(RectTransform p,bool stock,bool market)
        {
            var source=market?Source.Market:Source.Web;
            var cars=stock?Game.cars:Game.offers.FindAll(c=>c.source==source);
            int pages=Mathf.Max(1,(cars.Count+5)/6);
            browse=Mathf.Clamp(browse,0,pages-1);
            int start=browse*6;
            for(int j=0;j<6 && start+j<cars.Count;j++)
            {
                var c=cars[start+j];
                int column=j/3,row=j%3;
                var face=ui.Fill(p,column*568,row*154,552,146,"F5EFDE");
                var button=ui.Click(face,()=>Inspect(c,ScreenMode,atComputer),c.Name);
                if(j==0)preferredFocus=button;
                var colors=button.colors;
                colors.highlightedColor=new Color(.97f,.91f,.77f);
                colors.selectedColor=colors.highlightedColor;
                button.colors=colors;
                var tile=face.rectTransform;
                ui.Photo(tile,Picture(c),0,0,212,146);
                ui.Fill(tile,212,0,4,146,stock&&c.listed?Jade:"CC5938");
                ui.Txt(tile,c.Name,233,8,308,41,30,Night,Tall);
                ui.Txt(tile,c.year+"   ·   "+c.km.ToString("N0",Tr)+" km   ·   "+c.Spec.gearbox,
                    234,48,309,25,17,Graphite,Bold);
                string captionLine=stock?(c.listed?(c.buyers.Count>0?c.buyers.Count+" alıcı bekliyor":"Yayında"):c.photo>0?"Fotoğraf hazır":"İlanda değil"):c.Spec.type;
                ui.Txt(tile,captionLine,234,72,166,24,16,"48555A");
                if(!stock && c.ask<=Game.cash)
                    ui.Txt(tile,"Bütçene uygun",403,72,127,24,15,"125449",Bold,MiddleRight);
                ui.Fill(tile,233,100,298,1,Ink,.21f);
                ui.Txt(tile,Money(c.ask),233,102,259,40,26,c.ask>Game.cash&&!stock?"92391D":"125449",Bold);
                ui.Icon(tile,Symbol.Arrow,505,110,23,Night);
            }
            if(cars.Count==0)
            {
                ui.Fill(p,0,0,1120,452,Night,.68f,10);
                ui.Icon(p,stock?Symbol.Garage:Symbol.Car,523,116,74,Aqua);
                ui.Txt(p,stock?"Stokta araç yok":"Satılık araç kalmadı",40,202,1040,48,29,White,Bold,MiddleCenter);
                ui.Txt(p,stock?"İlk aracını ofisteki ilanlardan veya oto pazarından alabilirsin.":
                    market?"Oto pazarı gelecek cumartesi yeniden kurulacak.":"Yeni ilanlar yarın yayınlanacak.",
                    40,253,1040,38,20,Muted,Body,MiddleCenter);
            }
            ui.Icon(p,Symbol.Coin,0,478,25,Gold);
            ui.Txt(p,Money(Game.cash),34,468,229,44,22,White,Bold);
            ui.Txt(p,"Stok   "+Game.cars.Count+" / "+Game.Capacity,264,468,157,44,18,
                Game.cars.Count>=Game.Capacity?Warm:Muted,Bold);
            string caption=stock?"Düzenlemek için bir araç seç":market?"Pazarda "+cars.Count+" araç":cars.Count+" ilan   ·   Fiyat teklif etmek için araç seç";
            ui.Txt(p,caption,425,468,451,44,17,Muted,Body,MiddleRight);
            OfficePager(p,937,469,pages);
        }

        void OfficeProperties(RectTransform p)
        {
            for(int i=0;i<Property.All.Length;i++)
            {
                int index=i;
                var item=Property.All[i];
                int y=i*88;
                bool owned=Game.Owns(i), active=Game.activeShop==i;
                if(i>0)ui.Rule(p,0,y-5,1120);
                if(active) ui.Fill(p,0,y+11,4,56,Aqua,1,2);

                ui.Icon(p,item.Home?Symbol.House:Symbol.Garage,27,y+24,30,owned?Aqua:Gold);
                ui.Txt(p,item.name,88,y+6,304,36,22,White,Bold);
                ui.Txt(p,item.area+"   •   "+item.size+" m²",88,y+39,298,30,17,Muted);
                ui.Txt(p,item.Home?"Konut":item.slots+" araç kapasiteli",397,y,197,78,18,Muted);
                ui.Txt(p,active?"Aktif galeri":owned?"Mülküm":Money(item.price),605,y,249,78,21,owned?Aqua:White,Bold,MiddleRight);
                ui.Btn(p,"İncele",890,y+14,210,50,()=>PreviewProperty(index,Page.Shop),Graphite,White,Symbol.Lens,18);
            }
            ui.Txt(p,"Bakiye",0,452,81,52,18,Muted);
            ui.Txt(p,Money(Game.cash),90,452,292,52,24,White,Bold);
            ui.Btn(p,"Galeriyi tasarla",803,452,317,54,()=>Show(Page.PaintShop),Aqua,Night,Symbol.Shine);
        }

        void OfficeLedger(RectTransform p)
        {
            var summary=ui.Fill(p,0,0,380,512,Night,.93f,9).rectTransform;
            ui.Txt(summary,"BAKİYE",24,19,330,30,16,Muted,Bold);
            ui.Txt(summary,Money(Game.cash),24,46,332,53,31,Aqua,Bold);
            ui.Rule(summary,24,109,332);
            void Row(int y,string label,string value,string tint=White)
            {
                ui.Txt(summary,label,24,y,133,40,17,Muted);
                ui.Txt(summary,value,159,y,197,40,19,tint,Bold,MiddleRight);
            }
            Row(123,"Satış kârı",Money(Game.profit),Game.profit<0?Palette.Sun:Aqua);
            Row(166,"Alınan araç",Game.purchased.ToString());
            Row(209,"Satılan araç",Game.sold.ToString());
            Row(252,"İtibar",Game.reputation.ToString(),Gold);
            ui.Rule(summary,24,310,332);
            ui.Txt(summary,"Araç teslimatı",24,326,332,38,23,White,Bold);
            ui.Txt(summary,"Günde bir iş   •   3 saat   •   "+Money(65000),24,368,332,36,17,Muted);
            bool worked=Game.lastWorkDay==Game.day;
            ui.Btn(summary,worked?"Bugünkü iş tamamlandı":"Teslimata çık",24,431,332,55,
                worked?null:OfficeWork,worked?Graphite:Aqua,Ink,Symbol.Key,18);

            var log=ui.Fill(p,396,0,724,512,"F6EFDE").rectTransform;
            ui.Fill(log,0,448,724,64,Ink);
            ui.Fill(log,52,0,1,448,"C25345",.38f);
            ui.Txt(log,"Hesap hareketleri",72,4,490,50,31,Night,Tall);
            ui.Txt(log,Game.day+". gün",528,12,165,34,18,"8A4433",Bold,MiddleRight);
            for(int i=0;i<9;i++)ui.Fill(log,14,58+48*i,696,1,"315771",.23f);
            for(int i=0;i<8;i++)ui.Fill(log,18,75+48*i,14,14,Ink,.86f,7);
            int pages=Mathf.Max(1,(Game.ledger.Count+7)/8);
            browse=Mathf.Clamp(browse,0,pages-1);
            if(Game.ledger.Count==0)
                ui.Txt(log,"İlk işlem burada görünecek.",64,155,628,46,20,Graphite,Body,MiddleCenter);
            for(int i=0;i<8 && browse*8+i<Game.ledger.Count;i++)
            {
                int y=60+48*i;

                ui.Txt(log,Game.ledger[browse*8+i],72,y,625,46,18,Night);
            }
            OfficePager(log,520,455,pages);
        }

        void OfficeWork()
        {
            int before=Game.day;
            if(!Game.Work(OnDisplay)) { Notify(Game.message,true);return; }
            // Work already advances the simulation by three hours.
            LightTime();
            if(Game.day!=before) Sites.Build(TownMap.Market,Game);
            RefreshStock();
            browse=0;
            Draw();
            if(Save()) Notify(Game.message);
        }

        void OfficeDay(RectTransform p)
        {
            int saturday=7-(Game.day+5)%7;
            var calendar=ui.Fill(p,0,0,398,512,Night).rectTransform;
            ui.Fill(calendar,0,8,398,235,"FFF0CC");
            ui.Fill(calendar,0,8,398,55,"BF492F");
            for(int i=0;i<9;i++)
                ui.Fill(calendar,29+41*i,0,9,25,"C7D1D4",1,4);
            ui.Txt(calendar,Game.day+". gün",22,19,351,40,21,White,Bold,MiddleCenter);
            ui.Txt(calendar,Game.Weekday,18,64,362,72,46,Ink,Tall,MiddleCenter);
            ui.Txt(calendar,Game.Clock,20,124,358,100,83,Night,Sport,MiddleCenter);
            for(int j=0;j<7;j++)
                ui.Fill(calendar,28+49*j,227,43,6,j==(Game.day-1)%7?"BF492F":"BBAD98");
            ui.Txt(calendar,"Galeri",24,272,350,35,21,White,Bold);
            ui.Txt(calendar,"Her gün   •   08.00 – 21.00",24,310,350,32,18,Muted);
            ui.Txt(calendar,"Oto pazarı",24,361,350,35,21,White,Bold);
            ui.Txt(calendar,Game.MarketOpen?"Bugün açık":"Cumartesi   •   "+saturday+" gün sonra",24,399,350,32,18,Gold);
            ui.Txt(calendar,"Gün değişince ilanlar yenilenir.",24,454,350,36,17,Muted);

            void Option(int y,Symbol icon,string title,int minutes)
            {
                int total=Game.minutes+minutes, day=Game.day+total/1440, m=total%1440;
                string when="Gün "+day+"   •   "+Days[(day-1)%7]+"   •   "+(m/60).ToString("00")+":"+(m%60).ToString("00");
                ui.Rule(p,442,y+137,667);
                ui.Icon(p,icon,440,y+49,40,Gold);
                ui.Txt(p,title,504,y+28,396,44,29,White,Tall);
                ui.Txt(p,when,504,y+73,396,35,18,Muted);
                ui.Btn(p,"İlerle",923,y+42,173,54,()=>
                {
                    int oldDay=Game.day;
                    clockRemainder=0;
                    Advance(minutes);
                    Draw();
                    if(oldDay==Game.day && Save()) Notify(Game.Weekday+"   •   "+Game.Clock);
                },Graphite,White,Symbol.Arrow);
            }
            Option(0,Symbol.Clock,"3 saat bekle",180);
            Option(153,Symbol.Sun,"Yarın sabah",1440+480-Game.minutes);
            if(saturday>1) Option(306,Symbol.Store,"Gelecek cumartesi",saturday*1440+480-Game.minutes);
            else
            {
                ui.Icon(p,Symbol.Store,440,355,40,Gold);
                ui.Txt(p,"Oto pazarı yarın açık",504,334,560,44,29,White,Tall);
                ui.Txt(p,"Yarın sabahı seçip haritadan oto pazarına gidebilirsin.",504,380,585,38,18,Muted);
            }
            ui.Txt(p,"Galeri kapanınca bekleyen müşteriler ayrılır.",420,461,697,46,18,Warm);
        }
    }
}
