using System.Globalization;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public sealed class FloorLiftSurcharge : ISurchargeOption
    {
        private readonly double amount;
        private readonly bool enabled;

        public FloorLiftSurcharge(double amount = 300.0, bool enabled = false)
        {
            this.amount = amount;
            this.enabled = enabled;
        }

        public string Name { get { return "подъём на этаж"; } }
        public string Question { get { return "Подъём на этаж? (д/н): "; } }

        public string Label
        {
            get
            {
                return string.Format(
                    CultureInfo.InvariantCulture,
                    "подъём на этаж ({0:F2} руб.)",
                    amount);
            }
        }

        public ISurcharge Select(bool enabled)
        {
            return new FloorLiftSurcharge(amount, enabled);
        }

        public ISurcharge SelectForBatch(Cargo cargo)
        {
            return new FloorLiftSurcharge(amount, false);
        }

        public void ApplySelection(Cargo cargo, bool enabled)
        {
        }

        public double Calculate(double transportCost, Cargo cargo)
        {
            return enabled ? amount : 0;
        }
    }
}
