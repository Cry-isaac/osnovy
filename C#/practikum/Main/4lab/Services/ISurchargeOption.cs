using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public interface ISurchargeOption : ISurcharge
    {
        string Question { get; }
        string Label { get; }
        ISurcharge Select(bool enabled);
        ISurcharge SelectForBatch(Cargo cargo);
        void ApplySelection(Cargo cargo, bool enabled);
    }
}
