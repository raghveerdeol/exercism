public static class BinarySearch
{
    public static int Find(int[] input, int value)
    {
        int result = -1;
        int[] toUse = input.ToArray();
        while (toUse.Length > 1)
        {
            int center = toUse.Length / 2;
            if (value < toUse[center])
            {
                int[] subArray = toUse[..center];
                Array.Resize(ref toUse, subArray.Length);
                toUse = subArray;
            } else {
                int[] subArray = toUse[center..];
                Array.Resize(ref toUse, subArray.Length);
                toUse = subArray;
            }
        }
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == toUse[0] && toUse[0] == value)
            {
                result = i;
            }
        }
        return result;
    }
}