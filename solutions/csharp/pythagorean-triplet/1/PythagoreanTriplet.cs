public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        int end = sum / 2;
        List<(int, int, int)> result = new List<(int, int, int)>();
        for (int a = 2; a < end; a++)
        {
            for (int c = end; c > 3; c--)
            {
                int b = sum - (a + c);
                bool allDifferent = a < b && b < c;
                bool isEqual = (a * a) + (b * b) == c * c;
                if (allDifferent && isEqual)
                {
                    result.Add((a, b, c));
                }
            }
        }
        return result;
    }
}