public static class LineUp
{
    public static string Format(string name, int number)
    {
        string numberEnd = "th";
        if (!number.ToString().EndsWith("11") && number.ToString().EndsWith("1"))
        {
             numberEnd = "st";   
        } else if (!number.ToString().EndsWith("12") && number.ToString().EndsWith("2"))
        {
            numberEnd = "nd";
        } else if (!number.ToString().EndsWith("13") && number.ToString().EndsWith("3"))
        {
            numberEnd = "rd";
        }
        return $"{name}, you are the {number}{numberEnd} customer we serve today. Thank you!";
    }
}
