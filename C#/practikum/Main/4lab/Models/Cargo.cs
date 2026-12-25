using System;

namespace DeliveryApp.Models
{
    public sealed class Cargo
    {
        private double weight;
        private double volume;
        private double declaredValue;

        public Cargo()
        {
        }

        public Cargo(double weight, double volume, bool fragile, double declaredValue)
        {
            Weight = weight;
            Volume = volume;
            Fragile = fragile;
            DeclaredValue = declaredValue;
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Масса груза должна быть больше 0.");
                }
                if (value > 20_000)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Масса груза не может быть больше 20 000 кг: требуется спецтранспорт, расчёт невозможен.");
                }
                weight = value;
            }
        }

        public double Volume
        {
            get { return volume; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Объём груза должен быть больше 0.");
                }
                if (value > 90)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Объём груза не может быть больше 90 м3: требуется спецтранспорт, расчёт невозможен.");
                }
                volume = value;
            }
        }

        public bool Fragile { get; set; }

        public double DeclaredValue
        {
            get { return declaredValue; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        null,
                        "Объявленная стоимость груза не может быть отрицательной.");
                }
                declaredValue = value;
            }
        }

        public double VolumetricWeight(double coefficient)
        {
            return coefficient * Volume;
        }
    }
}
