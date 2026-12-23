using System;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.TypeFace;
using static UnityEngine.TextAnchor;
using static Kiyi.Business;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        void Report(RectTransform content)
        {
            var p=Modal(content,"Ekspertiz raporu","ARAÇ İNCELEME");
            InspectionReport.Draw(ui,ui.Group(p,32,106,1120,556,"Ekspertiz"),selected);
        }

        bool TradeCurrent(Car c,Buyer b)
        {
            return c!=null && c==selected && Game.Owned(c.id)==c && partner?.car==c &&
                   b!=null && partner.buyer==b && c.buyers.Count>0 && c.buyers[0]==b;
        }

        void Trade(RectTransform content)
        {
            var c=selected;
            bool buying=ScreenMode==Page.Buy;
            bool selling=ScreenMode==Page.Customer;
            var b=selling?partner?.buyer:null;
            if(c==null || (selling && !TradeCurrent(c,b)) || (buying?Game.Offer(c.id):Game.Owned(c.id))!=c)
            {
                Show(Page.Walk);
                Notify("Bu görüşme sona erdi.",true);
                return;
            }
            string channel=c.source==Source.Web?"BİREYSEL İLAN":c.source==Source.Market?"OTO PAZARI":"GALERİ";
            var p=Modal(content,buying?"Araç satın al":selling?"Satış görüşmesi":"Araç yönetimi",
                buying?channel:selling?"MÜŞTERİ":"STOK");
            var left=ui.Fill(p,32,98,576,576,Night,.89f,10).rectTransform;
            ui.Photo(left,Picture(c),0,0,576,324);
            ui.Fade(left,0,195,576,129,Night,0,Night,1,true);
            ui.Fill(left,15,15,141,39,Night,1,4);
            ui.Fill(left,17,17,137,35,"FFFBEF",1,3);
            ui.Fill(left,17,17,22,35,"184797");
            ui.Txt(left,"TR",17,30,22,21,12,White,Bold,MiddleCenter);
            ui.Txt(left,c.Plate,41,16,111,36,22,Night,Tall,MiddleCenter);
            ui.Heading(left,c.Name,20,235,368,39);
            ui.Txt(left,c.year+"   •   "+c.Spec.type+"   •   "+Catalog.Paints[c.color],22,282,345,33,18,White);
            ui.Txt(left,c.km.ToString("N0",Business.Tr)+" km",370,278,184,39,21,White,Bold,MiddleRight);
            void Info(int x,Symbol icon,string val)
            {
                ui.Icon(left,icon,x,342,23,Aqua);
                ui.Txt(left,val,x+32,334,145,39,17,White,Bold);
            }
            Info(22,Symbol.Engine,c.Horsepower+" hp");
            Info(170,Symbol.Gear,c.Spec.gearbox);
            Info(367,Symbol.Speed,"Kondisyon %"+c.Condition);
            ui.Rule(left,22,386,532);
            ui.Txt(left,"Piyasa değeri",22,398,252,30,17,Muted);
            ui.Txt(left,Money(c.Value),22,424,252,42,26,Aqua,Bold);
            ui.Fill(left,287,404,1,57,Muted,.23f);
            ui.Txt(left,buying?"Bakiye":"Toplam maliyet",310,398,244,30,17,Muted);
            ui.Txt(left,Money(buying?Game.cash:c.cost),310,424,244,42,26,White,Bold);
            ui.Txt(left,c.certified?"Onaylı ekspertiz belgesi var":buying?"Hasar kaydı   •   "+Money(c.claim):
                "Ekspertiz belgesi yok",22,473,532,28,17,c.certified?Aqua:Muted);
            bool cert=!buying&&!c.certified&&(!selling||!b.wantsReport);
            preferredFocus=ui.Btn(left,"Raporu incele",22,510,cert?220:532,48,()=>
            {
                reportFrom=ScreenMode;
                Show(Page.Report);
            },Graphite,White,Symbol.Doc,18);
            if(cert) ui.Btn(left,"Belge al   •   "+Money(ReportFee),254,510,300,48,()=>TradeCertify(c,b),Glass,White,Symbol.Check,18);

            var right=ui.Fill(p,632,98,520,576,Night,.9f,10).rectTransform;
            if(buying||selling) TradeOffer(right,c,b);
            else TradeListing(right,c);
        }

        void TradeCertify(Car c,Buyer b)
        {
            if((ScreenMode==Page.Customer&&!TradeCurrent(c,b)) || Game.Owned(c.id)!=c) return;
            if(!Game.Certify(c.id)) { Notify(Game.message,true); return; }
            reply="";
            Draw();
            if(Save()) Notify(Game.message);
        }

        void TradeOffer(RectTransform p,Car c,Buyer b)
        {
            bool sell=b!=null;
            bool needs=sell&&b.wantsReport&&!c.certified;
            string name=sell?b.Name:c.Owner;
            int split=name.LastIndexOf(' ');
            string initials=name.Substring(0,1)+(split>0&&split<name.Length-1?name.Substring(split+1,1):"");
            ui.Fill(p,22,18,52,52,sell?Aqua:Warm,1,26);
            ui.Txt(p,initials,22,18,52,52,23,Night,Bold,MiddleCenter);
            ui.Txt(p,name,88,10,250,39,29,White,Tall);
            ui.Txt(p,sell?"Alıcı":"Satıcı",89,45,200,26,17,Muted);
            ui.Txt(p,sell?"Kalan hak   "+(3-b.attempts)+"/3":"Stok   "+Game.cars.Count+"/"+Game.Capacity,
                347,24,151,38,17,sell&&b.attempts==2?Warm:Aqua,Bold,MiddleRight);

            string line=!sell?"Fiyatta biraz esneyebilirim. Teklifiniz nedir?":
                needs?"Satın almadan önce onaylı ekspertiz belgesini görmek istiyorum.":
                b.interest==Interest.Discount?"Araç hoşuma gitti. Fiyatta biraz indirim yapabilir misiniz?":
                b.wantsReport?"Raporu gördüm. Fiyatta anlaşırsak aracı alırım.":"Bugün alabilirim. Bu fiyata el sıkışalım mı?";
            bool response=!string.IsNullOrWhiteSpace(reply);
            ui.Fill(p,41,80,14,14,Graphite).rectTransform.localRotation=Quaternion.Euler(0,0,45);
            ui.Fill(p,22,86,476,74,Graphite,1,10);
            ui.Txt(p,response?reply:line,40,86,441,74,18,response?Warm:White,Body,MiddleLeft,true);
            int original=sell?b.cash:c.ask;
            ui.Txt(p,sell?"Alıcının teklifi":"Satıcının fiyatı",22,170,219,37,19,Muted);
            ui.Txt(p,Money(original),247,167,251,43,25,White,Bold,MiddleRight);
            ui.Rule(p,22,217,476);
            ui.Btn(p,sell?"Müşteriyi gönder":"Vazgeç",22,501,195,54,()=>
            {
                if(!sell) {Back();return;}
                if(!TradeCurrent(c,b)||!Game.Dismiss(c.id,b.id)) return;
                TradeExit(Page.Walk,false);
            },Graphite,White,null,18);
            if(needs)
                ui.Btn(p,"Belge al  •  "+Money(ReportFee),229,501,269,54,()=>TradeCertify(c,b),Warm,Night,Symbol.Doc,18);
            var submit=needs?null:sell?
                ui.Btn(p,"Teklif et ve sat",229,501,269,54,()=>TradeSell(c,b,false),Gold,Night,Symbol.Sell):
                ui.Btn(p,"Teklif et ve al",229,501,269,54,()=>TradeBuy(c),Gold,Night,Symbol.Key);
            TradePrice(p,c,original,sell?"Satış fiyatın":"Alış teklifin",submit);
        }

        void TradeListing(RectTransform p,Car c)
        {
            ui.Icon(p,Symbol.Garage,22,22,27,Aqua);
            ui.Txt(p,"Galerideki araç",61,15,256,39,22,White,Bold);
            ui.Txt(p,c.listed?"İlan yayında":"İlanda değil",323,15,175,39,18,c.listed?Aqua:Muted,Bold,MiddleRight);
            ui.Btn(p,c.buyers.Count>0?"Sür • Alıcılar ayrılır":"Aracı sür",22,69,232,52,()=>EnterCar(c.id),Glass,White,Symbol.Wheel);
            ui.Btn(p,c.photo>0?"Yeniden çek":"Fotoğraf çek",266,69,232,52,()=>StartPhoto(c.id),Glass,White,Symbol.Lens);
            ui.Rule(p,22,142,476);
            ui.Txt(p,c.listed?"Güncel ilan fiyatı":"Etiket fiyatı",22,156,211,46,19,Muted);
            ui.Txt(p,Money(c.ask),235,156,263,46,24,White,Bold,MiddleRight);
            ui.Rule(p,22,217,476);
            if(!atComputer || c.photo<=0)
            {
                bool photo=c.photo<=0;
                ui.Icon(p,photo?Symbol.Lens:Symbol.Monitor,234,263,52,Aqua);
                ui.Txt(p,photo?"Önce fotoğraf çek":"İlan yönetimi",22,333,476,42,25,White,Bold,MiddleCenter);
                ui.Txt(p,photo?"Aracın fotoğrafını çek. Ardından galerideki bilgisayardan ilan verebilirsin.":
                    "İlan işlemleri için galerideki bilgisayardan stok ekranını aç.",52,378,416,82,19,Muted,Body,MiddleCenter,true);
                ui.Btn(p,"Geri dön",22,501,476,54,Back,Graphite,White,Symbol.Back);
                return;
            }
            if(c.listed) ui.Btn(p,"İlanı kaldır",22,501,182,54,()=>TradePublish(c,false),Graphite,White,Symbol.Close,18);
            var publish=ui.Btn(p,c.listed?"Fiyatı güncelle":"İlanı yayınla",c.listed?216:22,501,c.listed?282:476,54,()=>
                TradePublish(c,true),Aqua,Night,Symbol.Monitor);
            TradePrice(p,c,c.ask,"İlan fiyatın",publish);
        }

        void TradePrice(RectTransform p,Car c,int original,string label,UnityEngine.UI.Button submit)
        {
            bool buy=ScreenMode==Page.Buy;
            bool listing=ScreenMode==Page.Car;
            int minimum=listing?(c.Value+1)/2:100;
            int maximum=buy?c.ask:listing?2*c.Value:int.MaxValue-100000;
            ui.Txt(p,label,22,227,188,34,19,Gold,Bold);
            var hint=ui.Txt(p,"",211,227,287,34,17,Muted,Body,MiddleRight);
            var face=ui.Fill(p,96,271,328,62,Graphite,1,5);
            PriceEntry entry=null;
            preferredFocus=ui.Click(face,()=>entry.SelectAmount(),label);
            entry=face.gameObject.AddComponent<PriceEntry>();
            var amount=ui.Txt(face.transform,"",12,0,304,62,43,Ivory,Tall,MiddleCenter);

            int step=1000;
            long draft=price;
            void Adjust(int direction)
            {
                long next=draft+direction*step;
                entry.Set((int)Math.Max(minimum,Math.Min(maximum,next)));
            }
            ui.Mini(p,Symbol.Minus,22,271,62,()=>Adjust(-1),Glass);
            ui.Mini(p,Symbol.Plus,436,271,62,()=>Adjust(1),Glass);
            ui.Txt(p,"Adım",22,347,58,39,17,Muted);
            var selector=ui.Fill(p,81,347,174,39,Graphite,1,4);
            var stepLabel=ui.Txt(selector.transform,Money(step),10,0,122,39,17,White,Bold,MiddleCenter);
            ui.Icon(selector.transform,Symbol.Arrow,140,10,19,Aqua);
            ui.Click(selector,()=>
            {
                step=step==100000?100:step*10;
                stepLabel.text=Money(step);
            },"Adımı değiştir");
            ui.Btn(p,"Sıfırla",362,347,136,39,()=>entry.Set(Mathf.Clamp(original,minimum,maximum)),Graphite,White,Symbol.Back,17);
            ui.Rule(p,22,403,476);
            ui.Txt(p,"Piyasaya göre",22,411,208,32,17,Muted);
            var delta=ui.Txt(p,"",232,411,266,32,18,White,Bold,MiddleRight);
            var outcome=ui.Txt(p,"",22,444,214,40,19,White,Bold);
            var net=ui.Txt(p,"",236,444,262,40,23,Aqua,Bold,MiddleRight);
            entry.Changed=value=>
            {
                draft=value??0;
                bool valid=value>=minimum && value<=maximum;
                if(submit) submit.interactable=valid && (!buy || (draft<=Game.cash && Game.cars.Count<Game.Capacity));
                hint.text=!value.HasValue?"Tutar gir":value<minimum?"En az "+Money(minimum):
                    value>maximum?"En fazla "+Money(maximum):
                    buy && Game.cars.Count>=Game.Capacity?"Galeri dolu":
                    buy && draft>Game.cash?"Bütçen "+Money(Game.cash):"Klavyeden tutar yaz";
                hint.color=Hex(valid && (!buy || draft<=Game.cash)?Muted:Warm);
                HudText(amount,value.HasValue?Money(value.Value):"—",43);
                amount.color=Hex(valid?Ivory:Warm);
                if(!valid)
                {
                    delta.text=net.text="—";
                    outcome.text=buy?"Kalan bakiye":"Beklenen kâr";
                    return;
                }
                price=(int)value.Value;
                int spread=price-c.Value;
                HudText(delta,spread==0?"Piyasa fiyatı":Money(Math.Abs(spread))+(spread<0?" altında":" üstünde"),18);
                long difference=buy?Game.cash-price:price-c.cost;
                outcome.text=buy?(difference<0?"Eksik bakiye":"Kalan bakiye"):
                    difference<0?"Zarar":listing?"Beklenen kâr":"Satış kârı";
                HudText(net,(!buy&&difference>0?"+":"")+Money(buy?Math.Abs(difference):difference),23);
                net.color=Hex(difference<0?Palette.Sun:Aqua);
            };
            entry.Set(Mathf.Clamp(price,minimum,maximum));
        }

        void TradePublish(Car c,bool publish)
        {
            if(!atComputer || ScreenMode!=Page.Car || Game.Owned(c.id)!=c) return;
            if(publish)
            {
                if(!Game.Publish(c.id,price)) { Notify(Game.message,true);return; }
            }
            else Game.Unlist(c);
            price=c.ask;
            Draw();
            if(Save()) Notify(Game.message);
        }

        void TradeBuy(Car c)
        {
            if(ScreenMode!=Page.Buy || Game.Offer(c.id)!=c) return;
            bool web=c.source==Source.Web;
            if(Game.Buy(c.id,price))
            {
                bool first=Game.purchased==1;
                TradeExit(first?Page.Walk:web?Page.Office:Page.Walk,true);
                if(first) FirstDelivery(c);
            }
            else
            {
                sound.Play("deny");
                reply=Game.message;
                if(price<c.floor && Game.cars.Count<Game.Capacity) price=c.floor;
                Draw();
            }
        }

        void TradeSell(Car c,Buyer b,bool approved)
        {
            if(ScreenMode!=(approved?Page.ConfirmSale:Page.Customer) || !TradeCurrent(c,b)) return;
            if(!approved && price<c.cost) { Show(Page.ConfirmSale);return; }
            if(Game.Sell(c.id,b.id,price)) { TradeExit(Page.Walk,true);return; }
            if(!TradeCurrent(c,b)) { TradeExit(Page.Walk,false,true);return; }
            reply=Game.message;
            price=b.cash;
            sound.Play("deny");
            Show(Page.Customer);
            Save();
        }

        void TradeExit(Page destination,bool completed,bool rejected=false)
        {
            string message=Game.message;
            reply="";
            partner=null;
            RefreshStock();
            if(completed) sound.Play("sale");
            if(rejected) sound.Play("deny");
            Show(destination);
            if(Save()) Notify(message,rejected);
        }

        void SaleWarning(RectTransform content)
        {
            var c=selected;
            var b=partner?.buyer;
            if(!TradeCurrent(c,b)) { Show(Page.Walk);return; }
            var p=Modal(content,"Maliyetin altında satış","SATIŞ ONAYI",650,438);
            ui.Txt(p,c.Name+"   •   "+c.Plate,32,100,586,38,23,White,Bold);
            void Amount(int y,string label,int value,string ink)
            {
                ui.Txt(p,label,48,y,245,46,19,Muted);
                ui.Txt(p,Money(value),299,y,303,46,23,ink,Bold,MiddleRight);
            }
            ui.Fill(p,32,149,586,144,Night,.9f,8);
            Amount(152,"Toplam maliyet",c.cost,White);
            Amount(198,"Satış teklifi",price,White);
            Amount(244,"Zarar",c.cost-price,Palette.Sun);
            ui.Txt(p,"Alıcı kabul ederse satış bu fiyatla tamamlanacak.",32,299,586,44,19,White);
            ui.Btn(p,"Pazarlığa dön",32,355,281,54,Back,Graphite,White,Symbol.Back);
            ui.Btn(p,"Zararı kabul et",325,355,293,54,()=>TradeSell(c,b,true),Palette.Sun,Night,Symbol.Sell);
        }
    }
}
