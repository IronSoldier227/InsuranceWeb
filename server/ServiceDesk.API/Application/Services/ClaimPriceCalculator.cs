using System;

namespace ServiceDesk.API.Application.Services;

internal static class ClaimPriceCalculator
{
    public static decimal CalculatePrice(decimal basePrice, int enginePower)
    {
        decimal coefficient = enginePower switch
        {
            < 50 => 0.6m,
            < 70 => 1m,
            < 100 => 1.1m,
            < 120 => 1.2m,
            < 150 => 1.4m,
            _ => 1.6m,
        };

        return Math.Round(basePrice * coefficient, 2, MidpointRounding.AwayFromZero);
    }
}
