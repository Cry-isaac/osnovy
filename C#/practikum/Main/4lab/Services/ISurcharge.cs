using DeliveryApp.Models;

namespace DeliveryApp.Services
{
    public interface ISurcharge
    {
        string Name { get; }
        double Calculate(double transportCost, Cargo cargo);
    }
}
