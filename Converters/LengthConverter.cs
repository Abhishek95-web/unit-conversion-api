using UnitConversionAPI.Converters.Interfaces;

namespace UnitConversionAPI.Converters
{
    public class LengthConverter : IUnitConverter
    {
        private readonly Dictionary<string, double> _lengthUnits =
            new Dictionary<string, double>()
            {
                { "meter", 1 },
                { "kilometer", 1000 },
                { "centimeter", 0.01 },
                { "feet", 0.3048 },
                { "inch", 0.0254 },
                { "yard", 0.9144 },
                { "mile", 1609.34 }
            };

        public double Convert(string fromUnit, string toUnit, double value)
        {
            fromUnit = fromUnit.ToLower();
            toUnit = toUnit.ToLower();

            if (!_lengthUnits.ContainsKey(fromUnit) ||
                !_lengthUnits.ContainsKey(toUnit))
            {
                throw new ArgumentException("Invalid length unit.");
            }

            double valueInMeters = value * _lengthUnits[fromUnit];

            return valueInMeters / _lengthUnits[toUnit];
        }
    }
}