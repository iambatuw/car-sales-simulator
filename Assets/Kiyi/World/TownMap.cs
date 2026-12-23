using UnityEngine;

namespace Kiyi
{
    public static class TownMap
    {
        public const int Market=5, Wash=6, Service=7, Race=8;
        public static readonly string[] Places = {
            "Merkez Galeri","Bulvar Galeri","Panorama Galeri","Palmiye Villa","Yalı Konak",
            "Oto pazarı","Köpük Oto Yıkama","Piston Modifiye ve Servis","Liman yarışı"
        };

        static readonly Vector3[] Centres = {
            new(0,0,0), new(-120,0,60), new(120,0,120),
            new(-120,0,-180), new(120,0,-180),
            new(-60,0,-60), new(60,0,0), new(60,0,-60), new(0,0,-120)
        };
        public static Vector3 Centre(int i) => Centres[i];
        public static Vector3 Desk(int i) => Centre(i)+new Vector3(-2.35f,0,9.5f);
        public static Vector3 Visitor(int i) => Centre(i)+new Vector3(3.65f,0,8.4f);
        public static Vector3 VisitorCar(int i) => Centre(i)+new Vector3(-18,0,8.8f);
        public static Vector3 Entry(int i) => Centre(i)+new Vector3(0,0,-18.5f);
        public static Vector3 Board(int i) => Centre(i)+new Vector3(0,0,i<3?-10.4f:i<5?-7.9f:-6);
        public static Vector3 Slot(int i,int slot)
        {
            if(i==Market) return Centre(i)+new Vector3((slot%3-1)*9,0,slot/3==0?-6:7);
            float x=i==0 ? new[]{-5.5f,0,5.5f,-11,11}[slot] :
                i==1 ? (slot-3.5f)*4.55f : (slot%6-2.5f)*5.15f;
            return Centre(i)+new Vector3(x,0,i==2&&slot>=6 ? -12.5f : -2.1f);
        }

        public static Vector3 BuyerAt(int site,int slot,int index) =>
            Slot(site,slot)+new Vector3(1.12f,0,-3.22f-index*1.18f);
        public static Vector3 MarketSeller(int slot) => Slot(Market,slot)+new Vector3(1.5f,0,-2.5f);
        public static float Heading(int site,int slot) => site==Market ? 156 : 203;
        public static Vector3 TravelPoint(int i) => i<3 ? Centre(i)+new Vector3(0,0,-9.2f) :
            i==Market ? Centre(i)+new Vector3(0,0,-13) : Centre(i)+new Vector3(0,0,-10);
    }

    public static class Palette
    {
        public const string Ink="102236", Night="0C1C2B", Aqua="47E4CE", Sun="FF8359", Glass="245374",
            Ivory="FFEAC8", Road="414E61", Jade="308D71", White="F6FCFF", Warm="FFBC66", Gold="FFD264",
            Concrete="B6C8C9", Graphite="253C50", Denim="52738E", Muted="A7C0D1", Error="FF6A69";
        public static readonly string[] Walls = {"FFF1CF","124877","119B92","DE623D","ECE5CC","6A576E"};
        public static readonly string[] Floors = {"AFBEC1","D6BE90","37526A","A06B4D","9CAAA0","5D5666"};
        public static Color Hex(string code)
        {
            if(!ColorUtility.TryParseHtmlString("#"+code,out var c)) return new Color(1,1,1);
            return c;
        }
        public static Color Alpha(string code,float a) {var c=Hex(code); c.a=a; return c;}
    }
}
