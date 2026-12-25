using System;
using DeliveryApp.Data;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public sealed class FragileSurcharge : ISurchargeOption
    {
        private readonly TariffConfig settings;

        public FragileSurcharge(TariffConfig settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public string Name { get { return "хрупкость"; } }
        public string Question { get { return "Хрупкий груз? (д/н): "; } }
        public string Label { get { return Name; } }

        public ISurcharge Select(bool enabled)
        {
            return new FragileSurcharge(settings);
        }

        public ISurcharge SelectForBatch(Cargo cargo)
        {
            return new FragileSurcharge(settings);
        }

        public void ApplySelection(Cargo cargo, bool enabled)
        {
            cargo.Fragile = enabled;
        }

        public double Calculate(double transportCost, Cargo cargo)
        {
            return cargo.Fragile ? transportCost * settings.FragileRate : 0;
        }
    }
}
