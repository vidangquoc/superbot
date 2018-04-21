using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SuperBot.Strategies
{
    class StrategyBase
    {
        int LoggedTimes;

        protected void DoInTimes(Action lambda, int times = 1)
        {
            if (LoggedTimes < times)
            {
                lambda();
                LoggedTimes += 1;
            }
        }
    }
}
