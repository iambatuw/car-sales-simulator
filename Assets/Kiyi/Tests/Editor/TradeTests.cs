using System.Linq;
using NUnit.Framework;

namespace Kiyi.Tests
{
    public class TradeTests
    {
        Business game;
        [SetUp] public void Start() => game = Business.New();

        [Test] public void FirstDayHasRoomForATradeAndTwoKindsOfCustomer()
        {
            Assert.That(game.cars.Count, Is.InRange(2,4));
            Assert.That(game.Capacity, Is.GreaterThan(game.cars.Count));
            Assert.That(game.cars.SelectMany(c=>c.buyers).Any(b=>b.wantsReport), Is.True);
            Assert.That(game.cars.SelectMany(c=>c.buyers).Any(b=>!b.wantsReport), Is.True);
            Assert.That(game.offers.Any(c=>c.ask<=game.cash), Is.True);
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
            var c = game.cars.First(x=>x.buyers.Count>0&&x.buyers[0].wantsReport);
            var b = c.buyers[0];
            Assert.That(game.Sell(c.id,b.id,b.cash), Is.False);
            Assert.That(game.Certify(c.id), Is.True);
            var paid = game.cash;
            Assert.That(game.Certify(c.id), Is.False);
            Assert.That(game.cash, Is.EqualTo(paid));
            Assert.That(game.Sell(c.id,b.id,b.cash), Is.True);
        }

        [Test] public void PublishingRequiresPhotoAndBringsInterestedCustomer()
        {
            var offer = game.offers.First();
            Assert.That(game.Buy(offer.id,offer.ask), Is.True);
            Assert.That(game.Publish(offer.id,offer.Value), Is.False);
            offer.photo = 1;
            Assert.That(game.Publish(offer.id,0), Is.False);
            Assert.That(game.Publish(offer.id,offer.Value), Is.True);
            game.Advance(60);
            Assert.That(offer.buyers, Is.Not.Empty);
        }
    }
}
