public static class RunLengthEncoding
{
    public static string Encode(string input)
    {
        int rep = 1;
        string result = "";

        for (int i = 0; i < input.Length; i++)
        {   
            if (input.Length - 1 == i)
            {
                result += rep != 1 ? $"{rep}{input[i]}" : $"{input[i]}";
                break;
            }

            char nextChar = input[i + 1];
            if (nextChar == input[i])
            {
                rep++;
            } else {
                result += rep != 1 ? $"{rep}{input[i]}" : $"{input[i]}";
                rep = 1;
            }
        }
        return result;
    }

    public static string Decode(string input)
    {
        string numberStr = "";
        string result = "";

        for (int i = 0; i < input.Length; i++)
        {
            if (int.TryParse(input[i].ToString(), out int x))
            {
                numberStr = $"{numberStr}{input[i]}";
            } else {
                int rep = numberStr == "" ? 1 : int.Parse(numberStr);
                for (int j = 0; j < rep; j++)
                {
                    result += input[i];
                }
                numberStr = "";
            }
        }
        return result;
    }
}
