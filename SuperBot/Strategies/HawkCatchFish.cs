using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SuperBot.Strategies
{
    class HawkCatchFish : StrategyBase, IStrategy
    {
        private Symbol Symbol;
        private BollingerBands BollingerBands;
        private DataSeries Source;
        private MovingAverageType MAType;
        private int OpenExceedingPips;
        private int CloseExceedingPips;
        private int MAsDifference; //in pips
        private int MinDistanceFromBaseMA; //in pips

        private StochasticOscillator Stochastic;
        private ExponentialMovingAverage ExMovingAvarage25;
        private ExponentialMovingAverage ExMovingAvarage50;
        private ExponentialMovingAverage ExMovingAvarage100;

        public IIndicatorsAccessor Indicators;

        public HawkCatchFish(
            Symbol symbol, 
            DataSeries source, 
            MovingAverageType maType, 
            int openExceedingPips,
            int closeExceedingPips,
            int masDifference, 
            int minDistanceFromBaseMA,
            BollingerBands bollingerBands,
            StochasticOscillator stochastic,
            ExponentialMovingAverage exMovingAvarage25,
            ExponentialMovingAverage exMovingAvarage50,
            ExponentialMovingAverage exMovingAvarage100
        )
        {
            Symbol = symbol;
            Source = source;
            MAType = maType;
            OpenExceedingPips = openExceedingPips;
            CloseExceedingPips = closeExceedingPips;
            MAsDifference = masDifference;
            MinDistanceFromBaseMA = minDistanceFromBaseMA;
            BollingerBands = bollingerBands;
            Stochastic = stochastic;
            ExMovingAvarage25 = exMovingAvarage25;
            ExMovingAvarage50 = exMovingAvarage50;
            ExMovingAvarage100 = exMovingAvarage100;
        }

        public bool OpenBuyOk()
        {
            return BellowBottomBollingerBandByPips(OpenExceedingPips) && TrendIsDown() && IsBottomStochasticOk();
        }
        
        public bool OpenSellOk()
        {
            return OverTopBollingerBandByPips(OpenExceedingPips) && TrendIsUp() && IsTopStochasticOk();
        }

        public bool CloseBuyOk()
        {
            return OverTopBollingerBandByPips(CloseExceedingPips);
        }

        public bool CloseSellOk()
        {
            return BellowBottomBollingerBandByPips(CloseExceedingPips);
        }

        private bool OverTopBollingerBandByPips(int pips)
        {
            return Symbol.Bid - BollingerBands.Top.LastValue >= pips * Symbol.PipSize;
        }

        private bool BellowBottomBollingerBandByPips(int pips)
        {
            return BollingerBands.Bottom.LastValue - Symbol.Ask >= pips * Symbol.PipSize;
        }

        private bool TrendIsUp()
        {
            return IsTrend(Trends.Up);
        }

        private bool TrendIsDown()
        {
            return IsTrend(Trends.Down);
        }

        private bool IsTrend(Trends trend)
        {
            var currentPrice = trend == Trends.Up ? Symbol.Bid : Symbol.Ask;
            var ma50Ma100Difference = ExMovingAvarage50.Result.LastValue - ExMovingAvarage100.Result.LastValue;
            var ma25Ma50Difference = ExMovingAvarage25.Result.LastValue - ExMovingAvarage50.Result.LastValue;

            if (trend == Trends.Down)
            {
                ma50Ma100Difference = -ma50Ma100Difference;
                ma25Ma50Difference = -ma25Ma50Difference;
            }

            var isUp = ma50Ma100Difference > MAsDifference * Symbol.PipSize;
            var isUp2 = ma25Ma50Difference > 0.8 * MAsDifference * Symbol.PipSize;

            var farFromMovingAvarage = Math.Abs(currentPrice - ExMovingAvarage100.Result.LastValue) > MinDistanceFromBaseMA * Symbol.PipSize;

            return isUp && isUp2 && farFromMovingAvarage;
        }

        private bool IsTopStochasticOk()
        {
            var stochasticLarge = 80;
            return Stochastic.PercentD.Last(2) > stochasticLarge && Stochastic.PercentD.Last(1) > stochasticLarge && Stochastic.PercentD.LastValue > stochasticLarge;
        }

        private bool IsBottomStochasticOk()
        {
            var stochasticSmall = 20;
            return Stochastic.PercentD.Last(2) < stochasticSmall && Stochastic.PercentD.Last(1) < stochasticSmall && Stochastic.PercentD.LastValue < stochasticSmall;
        }

    }
}
