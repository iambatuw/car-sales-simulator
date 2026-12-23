using System;
using System.Collections.Generic;

namespace Kiyi
{
    public enum Source { Stock, Web, Visitor, Market, Rival }
    public enum Interest { Discount, Report, Immediate }

    [Serializable]
    public sealed class Buyer
    {
        public int id, cash, limit, attempts;
        public Interest interest;
        public bool wantsReport => interest == Interest.Report;
        public string Name => Catalog.Person(id);
    }

    [Serializable]
    public sealed class Car
    {
        public int id, model, color, year, km, cost, ask, floor, photo, tune;
        public int nextBuyerMinute;
        public int motor, body, tires, dirt, painted, replaced, claim;
        public bool listed, certified;
        public Source source;
        public List<Buyer> buyers = new List<Buyer>();
        public Model Spec => Catalog.Models[model];
        public int Horsepower => (int)Math.Round(Spec.hp*(1+0.09f*tune));
        public int Torque => (int)Math.Round(Spec.nm*(1+0.08f*tune));
        public float Sprint => Spec.seconds*(1-0.055f*tune)*(1+(100-motor)*.004f);
        public int TopSpeed => (int)(Spec.top*(1+tune*.025f));
        public int Condition => (motor*5 + body*3 + tires*2)/10;
        public string Name => Spec.name;
        public string Owner => Catalog.Person(id);
        public string Plate => "35 KY " + (id%1000).ToString("D3");
        public int Value
        {
            get
            {
                double ratio = .62+.0038*Condition - Math.Min(.2,km*.00000095) - dirt*.00055
                    - .012*painted - .025*replaced + .047*tune + (certified?.012:0);
                return Catalog.Round(Spec.price*Math.Max(.38,ratio));
            }
        }

        public static Car Generate(int id,int model,Source source,int seed)
        {
            var r = new Random(seed);
            var c = new Car { id=id, model=model, source=source, color=r.Next(Catalog.Paints.Length) };
            c.year = c.Spec.year+r.Next(-1,2);
            int age = Math.Min(16, Math.Max(1,2026-c.year));
            c.km = r.Next(6300,20200)*age + r.Next(650);
            c.dirt = r.Next(5,91);
            c.motor = Math.Max(52,100-r.Next(0,age*4+9));
            c.body = Math.Max(48,100-r.Next(0,age*4+8));
            c.tires = r.Next(54,100);
            c.painted = (100-c.body)/9;
            c.replaced = c.body<79 ? r.Next(1,3) : 0;
            c.claim = (c.painted*45+c.replaced*180)*r.Next(90,190);
            double rate = source==Source.Market ? .76 : source==Source.Visitor ? .79 : .84;
            c.ask = Catalog.Round(c.Value*(rate+r.NextDouble()*.14));
            c.floor = Catalog.Round(c.ask*(.90+r.NextDouble()*.085));
            return c;
        }
    }
}

