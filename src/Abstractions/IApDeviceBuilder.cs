using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Crestron.SimplSharp;
using PepperDash.Core;
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Core.Queues;


namespace PepperDash.Essentials.Plugins
{
    public interface IApDeviceBuilder : IKeyName
    {
        IBasicCommunication Coms { get; }
        ReadOnlyDictionary<int, IHasPowerCycle> Outlets { get; } 
        EssentialsDevice Build();
        bool UseEssentialsJoinMap { get;  }
        bool EnableAsOnline { get; }
        ApDeviceConfig Config { get; }
    }
}