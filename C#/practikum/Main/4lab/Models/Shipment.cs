using System;
using System.Collections.Generic;
using DeliveryApp.Services;

namespace DeliveryApp.Models
{
    public sealed class Shipment
    {
        private readonly List<ISurcharge> surcharges;

        public Shipment(
            int number,
            Cargo cargo,
            Route route,
            Tariff tariff,
            IEnumerable<ISurcharge> surcharges)
        {
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(null, "Номер груза не может быть отрицательным.");
            }

            Number = number;
            Cargo = cargo ?? throw new ArgumentNullException(nameof(cargo));
            Route = route ?? throw new ArgumentNullException(nameof(route));
            Tariff = tariff ?? throw new ArgumentNullException(nameof(tariff));
            this.surcharges = new List<ISurcharge>(surcharges ?? throw new ArgumentNullException(nameof(surcharges)));
        }

        public int Number { get; }
        public Cargo Cargo { get; }
        public Route Route { get; }
        public Tariff Tariff { get; }
        public IReadOnlyList<ISurcharge> Surcharges { get { return surcharges; } }
    }
}
