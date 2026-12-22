using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Kiyi.Tests
{
    public class StoreTests
    {
        string root;
        GameStore store;
        [SetUp] public void Setup()
        {
            root = Path.Combine(Path.GetTempPath(),"Kiyi-test-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            store=new GameStore(root);
        }
        [TearDown] public void Clean() => Directory.Delete(root,true);

        [Test] public void RoundTripPreservesState()
        {
            var g=Business.New();
            g.Advance(1440);
            g.StartRace(g.cars[0].id,true);
            Assert.That(store.Save(g),Is.True);
            var restored=store.Load(out var recovered);
            Assert.That(recovered,Is.False);
            Assert.That(restored.day,Is.EqualTo(2));
            Assert.That(restored.MarketOpen,Is.True);
            Assert.That(restored.rival.id,Is.EqualTo(g.rival.id));
            Assert.That(restored.EndRace(false),Is.True);
            Assert.That(restored.cars.Count,Is.EqualTo(2));
            Assert.That(store.Save(restored),Is.True);
            Assert.That(store.Load(out _).EndRace(false),Is.False);
        }

        [Test] public void InvalidJsonFallsBackWithoutLosingBackupOnNextWrite()
        {
            var g=Business.New();
            Assert.That(store.Save(g),Is.True);
            g.Advance(1440);
            Assert.That(store.Save(g),Is.True);
            File.WriteAllText(Path.Combine(root,"galeri.json"),"{");
            var restored=store.Load(out var recovered);
            Assert.That(recovered,Is.True);
            Assert.That(restored.day,Is.EqualTo(1));
            Assert.That(store.Save(restored),Is.True);
            File.WriteAllText(Path.Combine(root,"galeri.json"),"{}");
            Assert.That(store.Load(out _).day,Is.EqualTo(1));
        }

        [Test] public void DuplicateIdsAndUnknownModelsAreNotSaved()
        {
            var g=Business.New();
            g.cars[0].model=1000;
            Assert.That(store.Save(g),Is.False);
            g.cars[0].model=0;
            g.cars[1].id=g.cars[0].id;
            Assert.That(store.Save(g),Is.False);
            Assert.That(store.Load(out _),Is.Null);
        }

        [Test] public void LostImageOnlyAffectsItsOwnListing()
        {
            var g=Business.New();
            var c=g.cars[0];
            var t=new Texture2D(8,8,TextureFormat.RGB24,false);
            var data=t.EncodeToJPG();
            UnityEngine.Object.DestroyImmediate(t);
            Assert.That(store.SetPhoto(c,data),Is.True);
            Assert.That(g.Publish(c.id,c.Value),Is.True);
            Assert.That(store.Save(g),Is.True);
            Assert.That(store.Load(out _).cars[0].listed,Is.True);
            File.Delete(store.PhotoPath(c));
            var restored=store.Load(out _);
            Assert.That(restored.cars[0].listed,Is.False);
            Assert.That(restored.cars[0].photo,Is.Zero);
            Assert.That(restored.cash,Is.EqualTo(g.cash));
        }
    }
}

