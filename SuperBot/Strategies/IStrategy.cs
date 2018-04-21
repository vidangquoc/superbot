using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SuperBot.Strategies
{
    interface IStrategy
    {
        bool OpenSellOk();
        bool CloseSellOk();
        bool OpenBuyOk();
        bool CloseBuyOk();
    }
}
