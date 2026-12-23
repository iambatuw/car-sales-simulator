using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Kiyi.Tests
{
    public class VisualTests
    {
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
