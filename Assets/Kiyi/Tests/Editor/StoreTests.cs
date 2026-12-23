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

        [Test] public void SavingDoesNotSkipOrRestartFirstBuyerDelay()
        {
            var g=Business.New();
            Assert.IsTrue(store.Save(g));
            g=store.Load(out _);
            Assert.IsEmpty(g.cars);
            var car=g.offers[0];
            Assert.IsTrue(g.Buy(car.id,car.ask));
            g.Advance(15);
            Assert.IsTrue(store.Save(g));
            g=store.Load(out _);
            g.Advance(24);
            Assert.AreEqual(0,g.Customers);
            g.Advance(1);
            Assert.AreEqual(1,g.Customers);
        }

        [Test] public void ExistingCampaignWithoutArrivalTimesKeepsStockAndCash()
        {
            var g=Business.Showcase();
            g.cash=1100000;
            var json=JsonUtility.ToJson(g);
            var legacy=System.Text.RegularExpressions.Regex.Replace(json,
                @",""(firstPurchaseDay|nextBuyerMinute)"":\d+","");
            Assert.AreNotEqual(json,legacy);
            File.WriteAllText(Path.Combine(root,"galeri.json"),legacy);
            var restored=store.Load(out _);
            Assert.AreEqual(g.cash,restored.cash);
            Assert.AreEqual(g.cars.Count,restored.cars.Count);
            Assert.AreEqual(g.Customers,restored.Customers);
            restored.Advance(20);
            Assert.AreEqual(g.Customers+1,restored.Customers);
        }

        [Test] public void RoundTripPreservesState()
        {
            var g=Business.Showcase();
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

        [Test] public void RaceRecoveryCannotReverseWin()
        {
            var g=Business.Showcase();
            Assert.IsTrue(g.StartRace(g.cars[0].id,true));
            Assert.IsTrue(store.Save(g));
            Assert.IsTrue(g.EndRace(true));
            Assert.IsTrue(store.Save(g));
            File.WriteAllText(Path.Combine(root,"galeri.json"),"{}");
            var recovered=store.Load(out bool usedBackup);
            Assert.IsTrue(usedBackup);
            Assert.AreEqual(0,recovered.raceCar);
            Assert.AreEqual(4,recovered.cars.Count);
        }

        [Test] public void CorruptPrimaryAfterForfeitCannotRestoreTheLostCar()
        {
            var g=Business.Showcase();
            var stake=g.cars[0].id;
            Assert.IsTrue(g.StartRace(stake,true));
            Assert.IsTrue(store.Save(g));
            var interrupted=store.Load(out _);
            Assert.IsTrue(interrupted.EndRace(false));
            Assert.IsTrue(store.Save(interrupted));
            File.WriteAllText(Path.Combine(root,"galeri.json"),"{}");
            var restored=store.Load(out var recovered);
            Assert.IsTrue(recovered);
            Assert.IsNull(restored.Owned(stake));
            Assert.AreEqual(2,restored.cars.Count);
            Assert.AreEqual(g.cash,restored.cash);
            Assert.IsFalse(restored.EndRace(false));
            Assert.AreEqual(1,restored.lost);
        }

        [Test] public void ReloadKeepsCounterofferAndFinalAttempt()
        {
            var g=Business.Showcase();
            var car=g.cars[0];
            var buyer=car.buyers[0];
            var next=car.buyers[1].id;
            for(int i=0;i<2;i++) Assert.IsFalse(g.Sell(car.id,buyer.id,buyer.limit+1));
            Assert.IsTrue(store.Save(g));
            var restored=store.Load(out _);
            var queue=restored.Owned(car.id).buyers;
            Assert.AreEqual(buyer.cash,queue[0].cash);
            Assert.AreEqual(2,queue[0].attempts);
            Assert.IsFalse(restored.Sell(car.id,buyer.id,buyer.limit+1));
            Assert.AreEqual(next,queue[0].id);
            Assert.IsFalse(restored.Sell(car.id,buyer.id,buyer.cash));
            Assert.AreEqual(g.cash,restored.cash);
        }

        [Test] public void AwayCarsHaveNoNewBuyers()
        {
            var g=Business.Showcase();
            foreach(var c in g.cars)c.buyers.Clear();
            g.Advance(240,c=>c==g.cars[1]);
            Assert.AreEqual(0,g.cars[0].buyers.Count);
            Assert.Greater(g.cars[1].buyers.Count,0);
        }

        [Test] public void NewCampaignCanRecoverArchivedFiles()
        {
            Assert.That(store.Save(Business.Showcase()),Is.True);
            Assert.That(store.Archive(),Is.True);
            Assert.That(store.Exists,Is.False);
            var saved=Directory.GetFiles(root,"galeri.json",SearchOption.AllDirectories);
            Assert.That(saved.Length,Is.EqualTo(1));
            var archived=new GameStore(Path.GetDirectoryName(saved[0]));
            Assert.That(archived.Load(out _).cars.Count,Is.EqualTo(3));
        }

        [Test] public void DuplicateIdsAndUnknownModelsAreNotSaved()
        {
            var g=Business.Showcase();
            g.cars[0].model=1000;
            Assert.That(store.Save(g),Is.False);
            g.cars[0].model=0;
            g.cars[1].id=g.cars[0].id;
            Assert.That(store.Save(g),Is.False);
            Assert.That(store.Load(out _),Is.Null);
        }

        [Test] public void LostImageOnlyAffectsItsOwnListing()
        {
            var g=Business.Showcase();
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
