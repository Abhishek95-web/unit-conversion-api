using UnitConversionAPI.Converters.Interfaces;

namespace UnitConversionAPI.Converters
{
    public class TemperatureConverter : IUnitConverter
    {
        public double Convert(string fromUnit, string toUnit, double value)
        {
            fromUnit = fromUnit.ToLower();
            toUnit = toUnit.ToLower();

            if (fromUnit == toUnit)
                return value;

            if (fromUnit == "celsius")
            {
                if (toUnit == "fahrenheit")
                    return (value * 9 / 5) + 32;

                if (toUnit == "kelvin")
                    return value + 273.15;
            }

            if (fromUnit == "fahrenheit")
            {
                if (toUnit == "celsius")
                    return (value - 32) * 5 / 9;

                if (toUnit == "kelvin")
                    return ((value - 32) * 5 / 9) + 273.15;
            }

            if (fromUnit == "kelvin")
            {
                if (toUnit == "celsius")
                    return value - 273.15;

                if (toUnit == "fahrenheit")
                    return ((value - 273.15) * 9 / 5) + 32;
            }

            throw new ArgumentException(
                "Invalid temperature conversion."
            );
        }
    }
}