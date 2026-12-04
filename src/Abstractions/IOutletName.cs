using PepperDash.Essentials.Core;

namespace PepperDash.Essentials.Plugins
{
    public interface IOutletName : IApDevice
    {
        bool TryGetOutletNameFeedback(uint outletIndex, out StringFeedback result);
    }
}