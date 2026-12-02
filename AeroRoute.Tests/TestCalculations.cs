using System; 
using Xunit;
using AeroRoute.Calculations;

namespace AeroRoute.Tests;

public class TestCalculations
{
    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0)]
    [InlineData(0.0, 0.0, 0.0, 1.0, 60.04)]
    public static void TestCalculations_CalculateHarversineDistance(double depLat, double depLon, double arrLat, double arrLon, double expected)
    {
        var harversine = new AeroRoute.Calculations.Calculations();
        Assert.Equal(expected, harversine.CalculateHarversineDistance(depLat, depLon, arrLat, arrLon), 2);
    }
    [Fact]
    public static void TestCalculations_CalculateHarversineRejectsNonFiniteValues()
    {
        var harversine = new AeroRoute.Calculations.Calculations();
        Assert.Throws<ArgumentException>(() 
            => harversine.CalculateHarversineDistance(double.NegativeInfinity, double.NaN, -125.89, 126.0));
    }

    [Fact]
    public static void TestCalculations_CalculateHarversineRejectsIncorrectValues()
    {
        var harversine = new AeroRoute.Calculations.Calculations();
        Assert.Throws<ArgumentException>(()
            => harversine.CalculateHarversineDistance(-91.0, -180.0, 91.0, 181.0));
    }

    [Theory]
    [InlineData(6000, 200, 30.0)]
    [InlineData(0, 200, 0.0)]
    public static void TestCalculations_CalculateFlightTimeCorectData(double distanceNm, double groundSpeed, double expected)
    {
        var result = new AeroRoute.Calculations.Calculations();
        Assert.Equal(expected, result.CalculateFlightTime(distanceNm, groundSpeed));    
    }

    [Theory]
    [InlineData(double.NegativeInfinity, double.NaN)]
    [InlineData(-2000.0, 250.0)]
    [InlineData(2000.0, -250.0)]
    public static void TestCalculations_CalculateFlightTimeIncorrectData(double distanceNm, double groundSpeed)
    {
        var result = new AeroRoute.Calculations.Calculations();
        Assert.Throws<ArgumentException>(() 
            => result.CalculateFlightTime(distanceNm, groundSpeed));
    }
}