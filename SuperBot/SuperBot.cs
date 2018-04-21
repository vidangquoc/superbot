using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using cAlgo.Indicators;
using SuperBot.Strategies;
using System.Collections.Generic;

namespace cAlgo
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class SuperBot : Robot
    {
        [Parameter("Source")]
        public DataSeries Source { get; set; }

        //[Parameter("Bollinger Bands Deviations", DefaultValue = 2.2)]
        //public double Deviations { get; set; }

        //[Parameter("Bollinger Bands Periods", DefaultValue = 20)]
        //public int Periods { get; set; }

        [Parameter("Bollinger Bands MA Type")]
        public MovingAverageType MAType { get; set; }

        /*
        [Parameter("Bollinger Bands Min", DefaultValue = 30)]
        public int BBMin { get; set; }
        */

        [Parameter("Open Exceeding Pips", DefaultValue = 10)]
        public int OpenExceedingPips { get; set; }

        [Parameter("Close Exceeding Pips", DefaultValue = 5)]
        public int CloseExceedingPips { get; set; }

        //[Parameter("Max Profit", DefaultValue = 1000)]
        public int MaxProfit { get; set; }

        [Parameter("Stop Loss", DefaultValue = 10)]
        public int StopLoss { get; set; }

        //[Parameter("Check Stochastic", DefaultValue = true)]
        //public bool CheckStochastic { get; set; }

        [Parameter("Adjust Positions", DefaultValue = true)]
        public bool AdjustPositions { get; set; }

        [Parameter("MAs Difference", DefaultValue = 25)]
        public int MAsDifference { get; set; }

        [Parameter("Min Distance From MA", DefaultValue = 50)]
        public int MinDistanceFromBaseMA { get; set; }

        private BollingerBands BollingerBands;
        private StochasticOscillator Stochastic;
        private ExponentialMovingAverage ExMovingAvarage25;
        private ExponentialMovingAverage ExMovingAvarage50;
        private ExponentialMovingAverage ExMovingAvarage100;

        private int SellOpenAt = 0;
        private int BuyOpenAt = 0;

        private List<IStrategy> strategies;

        protected override void OnStart()
        {
            this.MaxProfit = 10000;
            BollingerBands = Indicators.BollingerBands(Source, 20, 2, MAType);
            Stochastic = Indicators.StochasticOscillator(9, 3, 9, MovingAverageType.Simple);
            ExMovingAvarage25 = Indicators.ExponentialMovingAverage(Source, 25);
            ExMovingAvarage50 = Indicators.ExponentialMovingAverage(Source, 50);
            ExMovingAvarage100 = Indicators.ExponentialMovingAverage(Source, 100);

            //Strategies
            strategies = new List<IStrategy>();
            strategies.Add(BuildHawCatchFishStrategy());
        }

        private HawkCatchFish BuildHawCatchFishStrategy()
        {
            return new HawkCatchFish(
                Symbol,
                Source,
                MAType,
                OpenExceedingPips,
                CloseExceedingPips,
                MAsDifference,
                MinDistanceFromBaseMA,
                BollingerBands,
                Stochastic,
                ExMovingAvarage25,
                ExMovingAvarage50,
                ExMovingAvarage100
            );
        }

        protected override void OnTick()
        {
            foreach (IStrategy strategy in strategies)
            {
                string strategyName = strategy.GetType().Name;

                if (HasNoSellPositions(strategyName) && strategy.OpenSellOk() )
                {
                    ExecuteSellMarketOrder(strategyName);
                    SellOpenAt = MarketSeries.Open.Count;
                }

                if (strategy.CloseSellOk())
                {
                    CloseAllSellPositions(strategyName);
                }

                if (HasNoBuyPositions(strategyName) && strategy.OpenBuyOk())
                {
                    ExecuteBuyMarketOrder(strategyName);
                    BuyOpenAt = MarketSeries.Open.Count;
                }

                if (strategy.CloseBuyOk())
                {
                    CloseAllBuyPositions(strategyName);
                }
            }
            // Put your core logic here
        }

        protected override void OnStop()
        {
            // Put your deinitialization logic here
        }

        private bool HasNoSellPositions(string strategyName)
        {
            return Positions.Where(p => p.Label == strategyName + "_SELL").Count() == 0;
        }

        private bool HasNoBuyPositions(string strategyName)
        {
            return Positions.Where(p => p.Label == strategyName + "_BUY").Count() == 0;
        }

        private void ExecuteSellMarketOrder(string strategyName)
        {
            ExecuteMarketOrder(TradeType.Sell, Symbol, CalculatePositionSize(), strategyName + "_SELL", StopLoss, MaxProfit);
        }

        private void ExecuteBuyMarketOrder(string strategyName)
        {
            ExecuteMarketOrder(TradeType.Buy, Symbol, CalculatePositionSize(), strategyName + "_BUY", StopLoss, MaxProfit);
        }

        private void CloseAllSellPositions(string strategyName)
        {
            foreach (var position in Positions)
            {
                if (position.Label == strategyName + "_SELL")
                {
                    ClosePosition(position);
                }
            }
        }

        private void CloseAllBuyPositions(string strategyName)
        {
            foreach (var position in Positions)
            {
                if (position.Label == strategyName + "_BUY")
                {
                    ClosePosition(position);
                }
            }
        }

        private long CalculatePositionSize()
        {
            var positionSize = Account.Equity * (1 * 5 * 10 / StopLoss);
            return Convert.ToInt32(positionSize / 1000) * 1000;
        }

    }
}
