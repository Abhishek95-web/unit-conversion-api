using Microsoft.AspNetCore.Mvc;
using UnitConversionAPI.Models;
using UnitConversionAPI.Services.Interfaces;

namespace UnitConversionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionController : ControllerBase
    {
        private readonly IConversionService _conversionService;

        public ConversionController(
            IConversionService conversionService
        )
        {
            _conversionService = conversionService;
        }

        [HttpPost("convert")]
        public IActionResult Convert(
            [FromBody] ConversionRequest request
        )
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.FromUnit) ||
                    string.IsNullOrWhiteSpace(request.ToUnit))
                {
                    return BadRequest(new
                    {
                        status = 400,
                        message = "Units are required."
                    });
                }

                var response =
                    _conversionService.Convert(request);

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    message = ex.Message
                });
            }
        }

        [HttpGet("supported-units")]
        public IActionResult GetSupportedUnits()
        {
            var supportedUnits = new
            {
                length = new[]
                {
                    "meter",
                    "kilometer",
                    "centimeter",
                    "feet",
                    "inch",
                    "yard",
                    "mile"
                },

                weight = new[]
                {
                    "kilogram",
                    "gram",
                    "milligram",
                    "pound"
                },

                temperature = new[]
                {
                    "celsius",
                    "fahrenheit",
                    "kelvin"
                }
            };

            return Ok(supportedUnits);
        }
    }
}