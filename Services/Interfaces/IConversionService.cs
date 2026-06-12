using UnitConversionAPI.Models;

namespace UnitConversionAPI.Services.Interfaces
{
    public interface IConversionService
    {
        ConversionResponse Convert(ConversionRequest request);
    }
}