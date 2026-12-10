public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string str, string strStart)
    {
        int index = str.IndexOf(strStart) + strStart.Length;
        return str.Substring(index);
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween( this string str, string strStart, string strEnd)
    {
        int start = str.IndexOf(strStart) + strStart.Length;
        int end = str.IndexOf(strEnd);
        return str.Substring(start, end - start);
    }
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string str)
    {
        return str.SubstringAfter(": ");
    }

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string str)
    {
        return str.SubstringBetween("[", "]");
    }
}