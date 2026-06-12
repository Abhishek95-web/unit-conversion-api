using UnitConversionAPI.Converters;
using UnitConversionAPI.Models;
using UnitConversionAPI.Services.Interfaces;

namespace UnitConversionAPI.Services
{
    public class ConversionService : IConversionService
    {
        private readonly LengthConverter _lengthConverter;
        private readonly WeightConverter _weightConverter;
        private readonly TemperatureConverter _temperatureConverter;

        private readonly List<string> _lengthUnits =
            new()
            {
                "meter",
                "kilometer",
                "centimeter",
                "feet",
                "inch",
                "yard",
                "mile"
            };

        private readonly List<string> _weightUnits =
            new()
            {
                "kilogram",
                "gram",
                "milligram",
                "pound"
            };

        private readonly List<string> _temperatureUnits =
            new()
            {
                "celsius",
                "fahrenheit",
                "kelvin"
            };

        public ConversionService()
        {
            _lengthConverter = new LengthConverter();
            _weightConverter = new WeightConverter();
            _temperatureConverter = new TemperatureConverter();
        }

        private string DetectCategory(string fromUnit, string toUnit)
        {
            fromUnit = fromUnit.ToLower();
            toUnit = toUnit.ToLower();

            if (_lengthUnits.Contains(fromUnit) &&
                _lengthUnits.Contains(toUnit))
            {
                return "length";
            }

            if (_weightUnits.Contains(fromUnit) &&
                _weightUnits.Contains(toUnit))
            {
                return "weight";
            }

            if (_temperatureUnits.Contains(fromUnit) &&
                _temperatureUnits.Contains(toUnit))
            {
                return "temperature";
            }

            throw new ArgumentException(
                "Units do not belong to the same category or are invalid."
            );
        }

        public ConversionResponse Convert(ConversionRequest request)
        {
            string category = DetectCategory(
                request.FromUnit,
                request.ToUnit
            );

            double result;

            switch (category)
            {
                case "length":
                    result = _lengthConverter.Convert(
                        request.FromUnit,
                        request.ToUnit,
                        request.Value
                    );
                    break;

                case "weight":
                    result = _weightConverter.Convert(
                        request.FromUnit,
                        request.ToUnit,
                        request.Value
                    );
                    break;

                case "temperature":
                    result = _temperatureConverter.Convert(
                        request.FromUnit,
                        request.ToUnit,
                        request.Value
                    );
                    break;

                default:
                    throw new ArgumentException(
                        "Unsupported conversion category."
                    );
            }

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = Math.Round(result, 2),
                ConversionCategory = category
            };
        }
    }
}