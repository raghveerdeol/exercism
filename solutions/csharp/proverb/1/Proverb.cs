public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        string[] result = [];
        if (subjects.Count() > 0)
        {
            for (int i = 0; i < subjects.Length; i++)
            {
                if ((i + 1) == subjects.Length)
                {
                    Array.Resize(ref result, result.Count() + 1);
                    result[result.Count() - 1] = $"And all for the want of a {subjects[0]}.";
                } else {
                    Array.Resize(ref result, result.Count() + 1);
                    result[result.Count() - 1] = $"For want of a {subjects[i]} the {subjects[i + 1]} was lost.";
                }
            }
        }

        return result;
    }
}