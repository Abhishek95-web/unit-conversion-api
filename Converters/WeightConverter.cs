using UnitConversionAPI.Converters.Interfaces;

namespace UnitConversionAPI.Converters
{
    public class WeightConverter : IUnitConverter
    {
        private readonly Dictionary<string, double> _weightUnits =
            new Dictionary<string, double>()
            {
                { "kilogram", 1 },
                { "gram", 0.001 },
                { "milligram", 0.000001 },
                { "pound", 0.453592 }
            };

        public double Convert(string fromUnit, string toUnit, double value)
        {
            fromUnit = fromUnit.ToLower();
            toUnit = toUnit.ToLower();

            if (!_weightUnits.ContainsKey(fromUnit) ||
                !_weightUnits.ContainsKey(toUnit))
            {
                throw new ArgumentException("Invalid weight unit.");
            }

            double valueInKilograms = value * _weightUnits[fromUnit];

            return valueInKilograms / _weightUnits[toUnit];
        }
    }
}