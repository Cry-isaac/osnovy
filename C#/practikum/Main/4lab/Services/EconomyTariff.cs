using System;
using DeliveryApp.Data;

namespace DeliveryApp.Services
{
    public sealed class EconomyTariff : Tariff
    {
        private readonly TariffConfig settings;

        public EconomyTariff(TariffConfig settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public override string Name { get { return "эконом"; } }
        public override double Multiplier { get { return settings.EconomyMultiplier; } }

        public override double Apply(double transportCost)
        {
            return transportCost * Multiplier;
        }
    }
}
