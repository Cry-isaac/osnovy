using System;
using System.Globalization;
using DeliveryApp.Data;
using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public sealed class ZoneResolver
    {
        private readonly TariffConfig settings;

        public ZoneResolver(TariffConfig settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public Zone Resolve(double distance)
        {
            if (distance < settings.ZoneCityMaxKm)
            {
                return new Zone(
                    "городская",
                    settings.RateCity,
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "(0-{0} км)",
                        Trim(settings.ZoneCityMaxKm)));
            }

            if (distance < settings.ZoneRegionMaxKm)
            {
                return new Zone(
                    "региональная",
                    settings.RateRegion,
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "({0}-{1} км)",
                        Trim(settings.ZoneCityMaxKm),
                        Trim(settings.ZoneRegionMaxKm)));
            }

            return new Zone(
                "магистральная",
                settings.RateMain,
                string.Format(
                    CultureInfo.InvariantCulture,
                    "(>{0} км)",
                    Trim(settings.ZoneRegionMaxKm)));
        }

        private static string Trim(double value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
