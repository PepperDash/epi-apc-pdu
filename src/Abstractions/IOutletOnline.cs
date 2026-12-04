using PepperDash.Essentials.Core;

namespace PepperDash.Essentials.Plugins
{
    public interface IOutletOnline : IApDevice
    {
        bool TryGetOutletOnlineFeedback(uint outletIndex, out BoolFeedback result); 
    }
}