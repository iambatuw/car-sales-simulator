using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Kiyi
{
    public sealed class GameStore
    {
        readonly string root, main, backup, photos;
        public string Error { get; private set; }
        public bool Exists => File.Exists(main) || File.Exists(backup);

        public GameStore(string root)
        {
            this.root=root;
            main=Path.Combine(root,"galeri.json");
            backup=Path.Combine(root,"galeri.bak");
            photos=Path.Combine(root,"Fotograflar");
        }

        public string PhotoPath(Car c) => Path.Combine(photos,c.id+"-"+c.photo+".jpg");

        public bool SetPhoto(Car c,byte[] data)
        {
            if(c==null || data==null || data.Length<4 || data[0]!=255 || data[1]!=216) return false;
            int old=c.photo;
            try
            {
                Directory.CreateDirectory(photos);
                do { c.photo=Guid.NewGuid().GetHashCode() & int.MaxValue; } while(c.photo==0 || File.Exists(PhotoPath(c)));
                File.WriteAllBytes(PhotoPath(c),data);
                return true;
            }
            catch(Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                c.photo=old;
                Error=ex.Message;
                return false;
            }
        }

        public bool Archive()
        {
            string destination=Path.Combine(root,"Arsiv",DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(destination);
                foreach(string path in new[]{main,backup})
                    if(File.Exists(path)) File.Copy(path,Path.Combine(destination,Path.GetFileName(path)));
                string album=Path.Combine(destination,"Fotograflar");
                if(Directory.Exists(photos)) Directory.Move(photos,album);
                try
                {
                    File.Delete(backup);
                    File.Delete(main);
                }
                catch
                {
                    if(Directory.Exists(album)) Directory.Move(album,photos);
                    string copy=Path.Combine(destination,"galeri.bak");
                    if(!File.Exists(backup)&&File.Exists(copy)) File.Copy(copy,backup);
                    throw;
                }
                Error=null;
                return true;
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException)
            {
                Error=ex.Message;
                return false;
            }
        }

        public bool Save(Business g)
        {
            if(!Valid(g)) { Error="Kayıt verisi tutarsız."; return false; }
            try
            {
                Directory.CreateDirectory(root);
                byte[] json=Encoding.UTF8.GetBytes(JsonUtility.ToJson(g,true));
                string tmp=main+".tmp";
                using(var file = new FileStream(tmp, FileMode.Create,FileAccess.Write,FileShare.None))
                {
                    file.Write(json,0,json.Length);
                    file.Flush(true);
                }
                var prior=Read(main);
                if(!File.Exists(main)) File.Move(tmp,main);
                else
                {
                    // Never rotate a corrupted primary over the last usable copy.
                    File.Replace(tmp,main,prior!=null?backup:null);
                }
                // Both checkpoints must agree on the stake, even after a corrupt primary.
                if(g.raceCar!=0 || (prior??Read(backup))?.raceCar>0)
                {
                    File.Copy(main,tmp);
                    if(File.Exists(backup)) File.Replace(tmp,backup,null);
                    else File.Move(tmp,backup);
                }
                Error=null;
                return true;
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException)
            {
                Error=ex.Message;
                return false;
            }
        }

        Business Read(string path)
        {
            try
            {
                if(!File.Exists(path) || new FileInfo(path).Length>4000000) return null;
                string data=File.ReadAllText(path);
                if(!data.Contains("\"version\"") || !data.Contains("\"nextId\"") || !data.Contains("\"offers\"")) return null;
                var g=JsonUtility.FromJson<Business>(data);
                if(!Valid(g)) return null;
                if(g.raceCar==0) g.rival=null;
                return g;
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                Error=ex.Message;
                return null;
            }
        }

        public Business Load(out bool recovered)
        {
            var g=Read(main);
            recovered=false;
            if(g==null)
            {
                g=Read(backup);
                recovered=g!=null;
            }
            if(g!=null)
                foreach(var c in g.cars)
                    if(c.photo<=0 || !File.Exists(PhotoPath(c))) { c.photo=0; c.listed=false; }
            return g;
        }

        static bool Valid(Business g)
        {
            if(g==null||g.version!=Business.Version||g.day<1||g.day>1000000||g.minutes<0||g.minutes>=1440||
                g.activeShop<0||g.activeShop>2||!g.Owns(g.activeShop)||!g.Owns(0)||g.cash<0||
                g.cars==null||g.cars.Count>g.Capacity||g.offers==null||g.offers.Count>24||g.ledger==null||
                g.styles==null||g.styles.Length!=3||g.nextId<100||g.nextId>1000000000) return false;
            foreach(var d in g.styles)
                if(d==null||d.wall<0||d.wall>=6||d.floor<0||d.floor>=6||d.pattern<0||d.pattern>=3) return false;
            var ids=new HashSet<int>();
            bool Unique(int id) => id>0 && id<g.nextId && ids.Add(id);
            bool Check(Car c)
            {
                if(c==null||!Unique(c.id)||c.model<0||c.model>=Catalog.Models.Length||c.color<0||
                    c.color>=Catalog.Paints.Length||c.tune<0||c.tune>3||c.motor<0||c.motor>100||
                    c.body<0||c.body>100||c.tires<0||c.tires>100||c.km<0||c.dirt<0||c.dirt>100||
                    c.cost<0||c.ask<=0||c.buyers==null||c.buyers.Count>3) return false;
                foreach(var b in c.buyers)
                    if(b==null || !Unique(b.id) || b.cash<=0 || b.cash>b.limit || b.attempts<0 || b.attempts>2) return false;
                return true;
            }
            foreach(var c in g.cars) if(!Check(c)||c.source!=Source.Stock) return false;
            foreach(var c in g.offers)
                if(!Check(c)||c.source<Source.Web||c.source>Source.Market||c.floor<=0||c.floor>c.ask) return false;
            return g.raceCar==0 || (g.Owned(g.raceCar)!=null && Check(g.rival) && g.rival.source==Source.Rival);
        }
    }
}
