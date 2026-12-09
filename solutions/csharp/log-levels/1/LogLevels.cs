static class LogLine
{
    public static string Message(string logLine)
    {
        int startIndex = logLine.IndexOf(":");
        return logLine.Substring(startIndex + 1).Trim();
    }

    public static string LogLevel(string logLine)
    {
        int startIndex = logLine.IndexOf("[");
        int endIndex = logLine.IndexOf("]");
        int substringLength = (endIndex - startIndex) - 1; 
        return logLine.Substring(startIndex + 1, substringLength).ToLower().Trim();
    }

    public static string Reformat(string logLine)
    {
        return $"{Message(logLine)} ({LogLevel(logLine)})";
    }
}
