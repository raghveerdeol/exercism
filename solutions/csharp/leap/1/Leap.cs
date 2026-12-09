public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        bool div100 = year % 100 == 0;
        bool div400 = year % 400 == 0;
        bool div4 = year % 4 == 0;
        if (div100 && div400 && div4)
        {
            return true;
        } else if (!div100 && div4)
        {
            return true;
        }
        return false;
    }
}