using System;
using DeliveryApp.Data;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public sealed class InsuranceSurcharge : ISurchargeOption
    {
        private readonly TariffConfig settings;
        private readonly bool enabled;

        public InsuranceSurcharge(TariffConfig settings, bool enabled = false)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            this.enabled = enabled;
        }

        public string Name { get { return "страхование"; } }
        public string Question { get { return "Страховать груз? (д/н): "; } }
        public string Label { get { return Name; } }

        public ISurcharge Select(bool enabled)
        {
            return new InsuranceSurcharge(settings, enabled);
        }

        public ISurcharge SelectForBatch(Cargo cargo)
        {
            return new InsuranceSurcharge(settings, true);
        }

        public void ApplySelection(Cargo cargo, bool enabled)
        {
        }

        public double Calculate(double transportCost, Cargo cargo)
        {
            return enabled ? cargo.DeclaredValue * settings.InsuranceRate : 0;
        }
    }
}
