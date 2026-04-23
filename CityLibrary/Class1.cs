namespace CityLibrary
{
    public static class CityDensityCalculator
    {
        public static double CalculateDensity(double area, int population, int precision)
        {
            if (area <= 0)
                return 0;

            if (population < 0)
                return 0;

            double density = (double)population / area;

            return Math.Round(density, precision);
        }
    }
}