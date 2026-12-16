public static class Identifier
{
    public static string Clean(string identifier)
    {
        string result = identifier.Replace("\0", "CTRL");
        string copy = "";
        for(int i = 0; i < result.Length; i++)
        {
             if(result[i] == ' ')
            {
                copy += "_";
            }
            else if(Char.IsLetter(result[i]) && !IsGreekLowercase(result[i]))
            {
                string item = result[i].ToString();
                if(i != 0 && result[i - 1] == '-')
                {
                    item = item.ToUpper();
                }
                copy += item;
            }
        }
        return copy;
    }
    private static bool IsGreekLowercase(char c) => c >= '\u03B1' && c <= '\u03C9';
}
