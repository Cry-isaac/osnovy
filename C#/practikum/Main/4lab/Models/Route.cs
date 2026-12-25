using System;

namespace DeliveryApp.Models
{
    public sealed class Route
    {
        private double distance;

        public Route()
        {
        }

        public Route(double distance)
        {
            Distance = distance;
        }

        public double Distance
        {
            get { return distance; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Расстояние перевозки должно быть больше 0.");
                }
                if (value > 10_000)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Расстояние перевозки не может быть больше 10 000 км: расчёт невозможен.");
                }
                distance = value;
            }
        }
    }
}
