public static class Darts
{
    public static int Score(double x, double y)
    {
        int score = 0;
        double radius = Math.Sqrt(x * x + y * y);
        if (radius <= 1)
        {
            score = 10;
        } else if (radius <= 5)
        {
            score = 5;
        } else if (radius <= 10)
        {
            score = 1;
        }
        return score;
    }
}
