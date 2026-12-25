using System;
using DeliveryApp.Data;

namespace DeliveryApp.Services
{
    public sealed class ExpressTariff : Tariff
    {
        private readonly TariffConfig settings;

        public ExpressTariff(TariffConfig settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public override string Name { get { return "экспресс"; } }
        public override double Multiplier { get { return settings.ExpressMultiplier; } }

        public override double Apply(double transportCost)
        {
            return transportCost * Multiplier;
        }
    }
}
