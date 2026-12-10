public static class SquareRoot
{
    public static int Root(int number)
    {
        int x = 1;
        while (x * x != number)
        {
            x++;
        }
        return x;
    }
}
