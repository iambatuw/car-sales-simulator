using System.Linq;
using NUnit.Framework;

namespace Kiyi.Tests
{
    public class TradeTests
    {
        Business game;
        [SetUp] public void Start() => game = Business.New();

        [Test] public void EmptyShowroomWaitsForFirstPurchaseAcrossDays()
        {
            Assert.That(game.cash,Is.EqualTo(420000));
            for(int i=0;i<8;i++)
            {
                Assert.That(game.cars,Is.Empty);
                Assert.That(game.Customers,Is.Zero);
                Assert.That(game.offers.Any(c=>c.source==Source.Visitor),Is.False);
                var first=game.offers.First();
                Assert.That(first.source,Is.EqualTo(Source.Web));
                Assert.That(first.ask+Business.ReportFee,Is.LessThanOrEqualTo(game.cash));
                Assert.That(first.floor,Is.InRange(1,first.ask));
                game.Advance(1440);
            }
        }

        [Test] public void FirstVisitorArrivesTheMorningAfterBuying()
        {
            game.Advance(1440-game.minutes+530);
            var car=game.offers.First();
            Assert.IsTrue(game.Buy(car.id,car.ask));
            game.Advance(1449);
            Assert.IsFalse(game.offers.Any(c=>c.source==Source.Visitor));
            game.Advance(1);
            Assert.AreEqual(1,game.offers.Count(c=>c.source==Source.Visitor));
        }

        [Test] public void NewlyBoughtCarsAttractOneBuyerAtATime()
        {
            game.cash=10000000;
            game.Advance(19);
            foreach(var car in game.offers.Take(2).ToArray())
                Assert.IsTrue(game.Buy(car.id,car.ask));
            game.Advance(29);
            Assert.AreEqual(0,game.Customers);
            game.Advance(20);
            Assert.AreEqual(1,game.Customers);
            game.Advance(20);
            Assert.IsTrue(game.cars.All(c=>c.buyers.Count==1));
        }

        [Test] public void MarketOnlyOpensSaturdayAndClosesAtMidnight()
        {
            Assert.That(game.MarketOpen, Is.False);
            game.Advance(1440-game.minutes);
            Assert.That(game.MarketOpen, Is.True);
            game.Advance(1440);
            Assert.That(game.MarketOpen, Is.False);
            game.Advance(6*1440);
            Assert.That(game.MarketOpen, Is.True);
        }

        [Test] public void FirstBuyRespectsFundsAndCannotBeClaimedTwice()
        {
            var c = game.offers.First();
            var before = game.cash;
            var price = c.ask;
            Assert.That(game.Buy(c.id,0), Is.False);
            Assert.That(game.Buy(c.id,c.ask), Is.True);
            Assert.That(game.Buy(c.id,c.ask), Is.False);
            Assert.That(game.cash, Is.EqualTo(before-price));
            Assert.That(game.cars.Count(x=>x.id==c.id), Is.EqualTo(1));
        }

        [Test] public void NoPaymentForImpossiblePurchase()
        {
            var c = game.offers.First();
            game.cash = c.ask-1;
            Assert.That(game.Buy(c.id,c.ask), Is.False);
            Assert.That(game.cash, Is.EqualTo(c.ask-1));
            game.cash = 99999999;
            while(game.cars.Count<game.Capacity) {
                var offer = game.offers.First();
                Assert.That(game.Buy(offer.id,offer.ask), Is.True);
            }
            var next = game.offers.First();
            var before = game.cash;
            Assert.That(game.Buy(next.id,next.ask), Is.False);
            Assert.That(game.cash, Is.EqualTo(before));
        }

        [Test] public void OnlyFrontBuyerCanPayAndOneCarSellsOnce()
        {
            game=Business.Showcase();
            var c = game.cars.First(x=>x.buyers.Count>1&&!x.buyers[0].wantsReport);
            var head = c.buyers[0];
            var before = game.cash;
            Assert.That(game.Sell(c.id,c.buyers[1].id,100), Is.False);
            Assert.That(game.Sell(c.id,head.id,0), Is.False);
            Assert.That(game.Sell(c.id,head.id,head.cash), Is.True);
            Assert.That(game.Sell(c.id,head.id,head.cash), Is.False);
            Assert.That(game.cash, Is.EqualTo(before+head.cash));
            Assert.That(game.cars.Contains(c), Is.False);
        }

        [Test] public void ReportIsRequiredAndPaidOnce()
        {
            game=Business.Showcase();
            var c = game.cars.First(x=>x.buyers.Count>0&&x.buyers[0].wantsReport);
            var b = c.buyers[0];
            Assert.That(game.Sell(c.id,b.id,b.cash), Is.False);
            Assert.That(game.Certify(c.id), Is.True);
            var paid = game.cash;
            Assert.That(game.Certify(c.id), Is.False);
            Assert.That(game.cash, Is.EqualTo(paid));
            Assert.That(game.Sell(c.id,b.id,b.cash), Is.True);
        }

        [Test] public void UnaffordableReportPreservesNegotiationAndWorkPaysOnlyOnce()
        {
            game=Business.Showcase();
            var car=game.cars.First(x=>x.buyers[0].wantsReport);
            var buyer=car.buyers[0];
            var cost=car.cost;
            game.cash=Business.ReportFee-1;
            Assert.IsFalse(game.Certify(car.id));
            Assert.IsFalse(game.Sell(car.id,buyer.id,buyer.cash));
            Assert.AreEqual(0,buyer.attempts);
            Assert.AreEqual(cost,car.cost);
            Assert.AreEqual(Business.ReportFee-1,game.cash);
            Assert.IsTrue(game.Work());
            Assert.IsFalse(game.Work());
            Assert.IsTrue(game.Certify(car.id));
            Assert.AreEqual(64999,game.cash);
            Assert.IsTrue(game.Sell(car.id,buyer.id,buyer.cash));
            Assert.AreEqual(64999+buyer.cash,game.cash);
            Assert.AreEqual(buyer.cash-cost-Business.ReportFee,game.profit);
        }

        [Test] public void PublishingRequiresPhotoAndBringsInterestedCustomer()
        {
            var offer = game.offers.First();
            Assert.That(game.Buy(offer.id,offer.ask), Is.True);
            Assert.That(game.Publish(offer.id,offer.Value), Is.False);
            offer.photo = 1;
            Assert.That(game.Publish(offer.id,0), Is.False);
            Assert.That(game.Publish(offer.id,offer.Value), Is.True);
            game.Advance(39);
            Assert.That(offer.buyers, Is.Empty);
            game.Advance(21);
            Assert.That(offer.buyers.Count, Is.EqualTo(1));
            game.Advance(20);
            Assert.That(offer.buyers.Count, Is.EqualTo(2));
        }
    }
}
