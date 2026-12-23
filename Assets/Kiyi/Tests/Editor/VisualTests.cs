using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Kiyi.Tests
{
    public class VisualTests
    {
        [Test] public void GroveMeshesMatchTheSpeciesOrderAndReduceDetail()
        {
            using var data=new System.IO.BinaryReader(new System.IO.MemoryStream(Resources.Load<TextAsset>("Grove").bytes));
            foreach(Plant plant in System.Enum.GetValues(typeof(Plant)))
            {
                int last=int.MaxValue;
                int levels=plant is Plant.Olive or Plant.Judas or Plant.Cypress ? 3 : 2;
                for(int i=0;i<levels;i++)
                {
                    int vertices=data.ReadInt32(),indices=data.ReadInt32();
                    Assert.That(vertices,Is.InRange(3,300000));
                    Assert.That(indices%3,Is.Zero);
                    Assert.That(indices,Is.InRange(3,Mathf.Min(last-1,600000)));
                    last=indices;
                    data.BaseStream.Position+=vertices*15L;
                    int largest=0;
                    for(int j=0;j<indices;j++) largest=Mathf.Max(largest,data.ReadInt32());
                    Assert.That(largest,Is.EqualTo(vertices-1));
                }
            }
            Assert.That(data.BaseStream.Position,Is.EqualTo(data.BaseStream.Length));
        }
        [Test] public void SitesOccupyDistinctRoadBlocks()
        {
            var plots=new HashSet<Vector3>();
            for(int i=0;i<9;i++)
            {
                var p=TownMap.Centre(i);
                Assert.That(Mathf.Abs(p.x),Is.LessThan(200));
                Assert.That(Mathf.Abs(p.z),Is.LessThan(200));
                Assert.That(plots.Add(p),Is.True);
            }
        }
        [Test] public void CarsAndQueueSpaceFitEachPlot()
        {
            for(int i=0;i<3;i++)
            for(int j=0;j<Property.All[i].slots;j++)
            {
                var slot=TownMap.Slot(i,j);
                var local=slot-TownMap.Centre(i);
                Assert.That(Mathf.Abs(local.x),Is.LessThan(20));
                Assert.That(local.z,Is.InRange(-15f,12f));
                Assert.That(Vector3.Distance(slot,TownMap.Desk(i)),Is.GreaterThan(4));
                for(int k=0;k<j;k++)
                {
                    var delta=TownMap.Slot(i,k)-slot;
                    Assert.That(Mathf.Abs(delta.x)>3.9 || Mathf.Abs(delta.z)>9,Is.True);
                }
            }
        }
        [Test] public void PresentationResourcesAreShippable()
        {
            Assert.That(Resources.Load<TextAsset>("SignLetters").bytes.Length,Is.GreaterThan(2000));
            Assert.That(Resources.Load<Shader>("KiyiColor").isSupported,Is.True);
            Assert.That(Resources.Load<Material>("KiyiLit").shader.isSupported,Is.True);
            foreach(var name in new[]{"KiyiBody","KiyiBold","KiyiDisplay","KiyiTall"})
            {
                var f=Resources.Load<Font>(name);
                Assert.That(f,Is.Not.Null);
                foreach(char letter in "ĞğÜüŞşİıÖöÇç₺") Assert.That(f.HasCharacter(letter),Is.True,name+" "+letter);
            }
        }
    }
}
