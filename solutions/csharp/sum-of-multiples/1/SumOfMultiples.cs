public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        int result = 0;

        List<int> numbers = new List<int>();
        foreach (var item in multiples)
        {
            if(item < max)
            {
                if (item == 0)
                {
                    numbers.Add(0);
                    continue;
                }
                int nextNumber = item;
                while(nextNumber < max)
                {
                    numbers.Add(nextNumber);
                    nextNumber += item;
                }
            }
        }
        return numbers.Distinct().Sum();
    }
}