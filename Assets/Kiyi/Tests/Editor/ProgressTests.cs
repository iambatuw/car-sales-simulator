using NUnit.Framework;
using System.Linq;

namespace Kiyi.Tests
{
    public class ProgressTests
    {
        Business g;
        Car c;
        [SetUp] public void Fresh() { g = Business.Showcase(); c=g.cars[0]; }

        [Test] public void UpgradeMovesOnlyWhenEveryVehicleFits()
        {
            Assert.That(g.Acquire(2), Is.False);
            g.cash=100000000;
            Assert.That(g.Acquire(1), Is.True);
            Assert.That(g.Owns(1), Is.True);
            Assert.That(g.Capacity, Is.EqualTo(8));
            foreach(var car in g.offers.Take(3).ToArray()) Assert.That(g.Buy(car.id,car.ask),Is.True);
            var before = g.cash;
            Assert.That(g.Acquire(0), Is.False);
            Assert.That(g.cash, Is.EqualTo(before));
            Assert.That(g.activeShop, Is.EqualTo(1));
            Assert.That(g.Acquire(3), Is.True);
            Assert.That(g.activeShop, Is.EqualTo(1));
            Assert.That(g.Acquire(3), Is.False);
        }

        [Test] public void RepaintInvalidatesThePhotoAndListing()
        {
            c.photo=2;
            Assert.That(g.Publish(c.id,c.Value), Is.True);
            Assert.That(g.Service(c.id,Job.Paint,6),Is.True);
            Assert.That(c.color, Is.EqualTo(6));
            Assert.That(c.photo, Is.Zero);
            Assert.That(c.listed, Is.False);
            Assert.That(g.Service(c.id,Job.Paint,20),Is.False);
        }

        [Test] public void NoPayingTwiceForCleanCar()
        {
            c.dirt=84;
            var before=c.Value;
            var cost=c.cost;
            var balance=g.cash;
            var fee=g.Quote(c,Job.Wash);
            Assert.That(fee,Is.Positive);
            Assert.That(g.Service(c.id,Job.Wash),Is.True);
            Assert.That(c.Value,Is.GreaterThan(before));
            Assert.That(c.cost,Is.EqualTo(cost+fee));
            Assert.That(g.Service(c.id,Job.Wash),Is.False);
            Assert.That(g.cash,Is.EqualTo(balance-fee));
        }

        [Test] public void RepairKeepsDamageHistoryAndTuneHasThreeStages()
        {
            g.cash=10000000;
            c.motor=54; c.claim=40000;
            Assert.That(g.Service(c.id,Job.Repair),Is.True);
            Assert.That(c.Condition,Is.EqualTo(100));
            Assert.That(c.claim,Is.EqualTo(40000));
            var power=c.Horsepower;
            for(int i=0;i<3;i++) Assert.That(g.Service(c.id,Job.Tune),Is.True);
            Assert.That(c.Horsepower,Is.GreaterThan(power));
            Assert.That(g.Service(c.id,Job.Tune),Is.False);
        }

        [Test] public void WagerHasExactlyOneSettlement()
        {
            Assert.That(g.StartRace(c.id,true),Is.True);
            var rivalId=g.rival.id;
            Assert.That(g.StartRace(c.id,true),Is.False);
            Assert.That(g.EndRace(true),Is.True);
            Assert.That(g.Owned(c.id),Is.Not.Null);
            Assert.That(g.Owned(rivalId),Is.Not.Null);
            Assert.That(g.EndRace(true),Is.False);
            Assert.That(g.won,Is.EqualTo(1));
            Assert.That(g.cars.Count,Is.EqualTo(4));
        }

        [Test] public void PracticeCostsNothingButForfeitingAWagerCostsTheStake()
        {
            Assert.That(g.StartRace(c.id,false),Is.True);
            Assert.That(g.EndRace(false),Is.True);
            Assert.That(g.Owned(c.id),Is.Not.Null);
            Assert.That(g.StartRace(c.id,true),Is.True);
            Assert.That(g.EndRace(false),Is.True);
            Assert.That(g.Owned(c.id),Is.Null);
            Assert.That(g.EndRace(false),Is.False);
            Assert.That(g.cars.Count,Is.EqualTo(2));
        }

        [Test] public void CannotRiskLastCarOrWinIntoAFullGarage()
        {
            g.cars.RemoveRange(1,g.cars.Count-1);
            Assert.That(g.StartRace(c.id,true),Is.False);
            g.cash=10000000;
            foreach(var o in g.offers.Take(4).ToArray()) Assert.That(g.Buy(o.id,o.ask),Is.True);
            Assert.That(g.StartRace(c.id,true),Is.False);
            Assert.That(g.StartRace(c.id,false),Is.True);
        }

        [Test] public void ActiveWagerReservesSpaceForThePrize()
        {
            g.cash=10000000;
            var first=g.offers[0];
            Assert.IsTrue(g.Buy(first.id,first.ask));
            Assert.IsTrue(g.StartRace(c.id,true));
            var offer=g.offers[0];
            var before=g.cash;
            Assert.IsFalse(g.Buy(offer.id,offer.ask));
            Assert.AreEqual(before,g.cash);
            Assert.IsTrue(g.EndRace(true));
            Assert.AreEqual(g.Capacity,g.cars.Count);
        }

        [Test] public void ActiveWagerPreservesTheLastUnstakedCar()
        {
            g.cars.RemoveAt(1);
            var other=g.cars[1];
            var buyer=other.buyers[0];
            Assert.IsTrue(g.StartRace(c.id,true));
            Assert.IsFalse(g.Sell(other.id,buyer.id,buyer.cash));
            Assert.IsTrue(g.EndRace(false));
            Assert.AreSame(other,g.cars.Single());
            Assert.IsTrue(g.Sell(other.id,buyer.id,buyer.cash));
        }

        [Test] public void BuyersIgnoreTheRacingVehicleUntilItReturns()
        {
            Assert.IsTrue(g.StartRace(c.id,false));
            g.Advance(240);
            Assert.IsEmpty(c.buyers);
            Assert.IsTrue(g.EndRace(false));
            g.Advance(60);
            Assert.IsNotEmpty(c.buyers);
        }

        [Test] public void EmptyWalletAndEmptyStockCanRecoverWithoutRestart()
        {
            g.cash=0;
            g.cars.Clear();
            for(int i=0;i<10;i++) { g.Work(); g.Advance(1440); }
            Assert.That(g.cash, Is.GreaterThanOrEqualTo(g.offers[0].ask));
        }
        [Test] public void ThreeRejectedOffersMoveQueueForward()
        {
            var b=c.buyers[0];
            for(int i=0;i<3;i++) Assert.That(g.Sell(c.id,b.id,b.limit+5000),Is.False);
            Assert.That(c.buyers[0],Is.Not.SameAs(b));
            Assert.That(g.Owned(c.id),Is.SameAs(c));
        }
    }
}
