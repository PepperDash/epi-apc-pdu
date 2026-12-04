using System.Collections.Generic;
using PepperDash.Essentials.Core;

namespace PepperDash.Essentials.Plugins
{
    public class Ap89XxFactory : EssentialsPluginDeviceFactory<ApDevice>
    {
        public Ap89XxFactory()
        {
            MinimumEssentialsFrameworkVersion = "3.3.1";
            TypeNames = new List<string>() { "Ap89xx" };
        }

        public override EssentialsDevice BuildDevice(PepperDash.Essentials.Core.Config.DeviceConfig dc)
        {
            return Ap89XxBuilder
                .GetFromDeviceConfig(dc)
                .Build();
        }
    }
}