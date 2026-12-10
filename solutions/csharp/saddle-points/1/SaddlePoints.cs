public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        List<(int, int)> result = new List<(int, int)>();
        
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            int? max = GetMax(row, matrix);
            if (max == null) continue;
            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                bool isMax = max == matrix[row, col];
                if (isMax)
                {
                    bool isSmallerThanNord = row == 0 || matrix[row - 1, col] >= max; 
                    bool isSmallerThanSud = row == matrix.GetLength(0) - 1 || matrix[row + 1, col] >= max;
                    if (isSmallerThanNord && isSmallerThanSud)
                    {
                        result.Add((row + 1, col + 1));
                    }
                }
            }
        }
        return result;
    }
    public static int? GetMax (int row, int[,] matrix)
    {
        int? max = null;
        for (int col = 0; col < matrix.GetLength(1); col++)
        {
            if (max == null)
            {
                max = matrix[row, col];
            } else {
                max = max > matrix[row, col] ? max : matrix[row, col];
            }
        }
        return max;
    }
}
