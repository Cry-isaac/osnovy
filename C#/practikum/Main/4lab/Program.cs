using System.Collections.Generic;
using System.IO;
using DeliveryApp.Data;
using DeliveryApp.Services;
using DeliveryApp.UI;

namespace DeliveryApp
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            string baseDirectory = Directory.GetCurrentDirectory();
            string dataDirectory = Path.Combine(baseDirectory, CsvShipmentRepository.DataFolder);
            string reportsDirectory = Path.Combine(baseDirectory, CsvShipmentRepository.ReportsFolder);

            IShipmentRepository repository = new CsvShipmentRepository(dataDirectory, reportsDirectory);
            TariffLoadResult initialTariffs = repository.LoadTariffs();
            TariffConfig settings = initialTariffs.Config;

            Dictionary<int, Tariff> tariffs = new Dictionary<int, Tariff>
            {
                { 1, new EconomyTariff(settings) },
                { 2, new StandardTariff() },
                { 3, new ExpressTariff(settings) },
                { 4, new NightTariff() }
            };

            List<ISurchargeOption> surchargeOptions = new List<ISurchargeOption>
            {
                new FragileSurcharge(settings),
                new InsuranceSurcharge(settings),
                new FloorLiftSurcharge()
            };

            ConsoleUI ui = new ConsoleUI(repository, tariffs, initialTariffs, surchargeOptions);
            ui.Run();
        }
    }
}
