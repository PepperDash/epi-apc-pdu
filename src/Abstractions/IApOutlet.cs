using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Crestron.SimplSharp;
using PepperDash.Core;
using PepperDash.Essentials.Core;

namespace PepperDash.Essentials.Plugins
{
    public interface IApOutlet : IOnline, IHasPowerCycle
    {
        int OutletIndex { get; }
        StringFeedback NameFeedback { get; }
        bool PowerStatus { get; set; }
        void SetIsOnline();
    }
}