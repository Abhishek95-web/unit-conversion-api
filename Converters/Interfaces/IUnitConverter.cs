namespace UnitConversionAPI.Converters.Interfaces
{
    public interface IUnitConverter
    {
        double Convert(string fromUnit, string toUnit, double value);
    }
}