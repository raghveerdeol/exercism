public static class Bob
{
    public static string Response(string statement)
    {
        bool question = statement.Trim().EndsWith("?");
        bool isAllCapital = IsUpperString(statement.Trim());
        string replay = "";
        if (statement.Trim() == "")
        {
            replay = "Fine. Be that way!";
        } else if (isAllCapital && question) {
            replay = "Calm down, I know what I'm doing!";
        } else if (question) {
            replay = "Sure.";
        } else if (isAllCapital) {
            replay = "Whoa, chill out!";
        } else {
            replay = "Whatever.";
        }
        return replay;
    }

    public static bool IsUpperString (string statement)
    {
        int isUpperStr = 0;
        int totalLetter = 0;
        foreach (char item in statement)
        {
            if (Char.IsLetter(item))
            {
                totalLetter++;
            }
            
            if (Char.IsUpper(item) && Char.IsLetter(item))
            {
                isUpperStr++;
            }
        }
        return isUpperStr == totalLetter && isUpperStr + totalLetter != 0;
    }
}