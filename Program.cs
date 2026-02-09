using System;
namespace TradeSystem
{
    interface ISellable
    {
        void Sell();
    }
    interface IPurchasable
    {
        void Buy();
    }
    interface IExchangeable
    {
        void Exchange();
    }
    interface IAuctionable
    {
        void StartAuction();
    }
    interface IPriceable
    {
        decimal GetPrice();
    }
    abstract class Trade
    {
        public decimal Price;
        public Trade(decimal price)
        {
            Price = price;
        }
        public abstract decimal GetPrice();
    }
    class DirectSale : Trade, ISellable, IPurchasable
    {
        public DirectSale(decimal price) : base(price) { }
        public void Sell()
        {
            Console.WriteLine("Продажа товара");
        }
        public void Buy()
        {
            Console.WriteLine("Покупка товара");
        }
        public override decimal GetPrice()
        {
            return Price;
        }
    }
    class Auction : Trade, ISellable, IAuctionable
    {
        public Auction(decimal price) : base(price) { }
        public void StartAuction()
        {
            Console.WriteLine("Аукцион начался");
        }
        public void Sell()
        {
            Console.WriteLine("Товар продан на аукционе");
        }
        public override decimal GetPrice()
        {
            return Price + 50;
        }
    }
    class Barter : Trade, IExchangeable
    {
        public Barter(decimal price) : base(price) { }
        public void Exchange()
        {
            Console.WriteLine("Обмен товара на товар");
        }
        public override decimal GetPrice()
        {
            return Price;
        }
    }
    class CommissionTrade : Trade, ISellable, IPurchasable
    {
        public CommissionTrade(decimal price) : base(price) { }
        public void Sell()
        {
            Console.WriteLine("Продажа через комиссию");
        }
        public void Buy()
        {
            Console.WriteLine("Покупка через комиссию");
        }
        public override decimal GetPrice()
        {
            return Price + 20;
        }
    }
    class BlackMarket : Trade, ISellable, IPurchasable, IExchangeable
    {
        public BlackMarket(decimal price) : base(price) { }
        public void Sell()
        {
            Console.WriteLine("Продажа на чёрном рынке");
        }
        public void Buy()
        {
            Console.WriteLine("Покупка на чёрном рынке");
        }
        public void Exchange()
        {
            Console.WriteLine("Нелегальный обмен");
        }
        public override decimal GetPrice()
        {
            return Price * 2;
        }
    }
    class Program
    {
        static void Main()
        {
            Trade[] trades =
            {
                new DirectSale(100),
                new Auction(200),
                new Barter(150),
                new CommissionTrade(120),
                new BlackMarket(300)
            };
            Console.WriteLine("Система торговли\n");
            foreach (Trade trade in trades)
            {
                Console.WriteLine(trade.GetType().Name);
                Console.WriteLine("Цена: " + trade.GetPrice());
                Console.WriteLine();
            }
            Console.Read();
        }
    }
}