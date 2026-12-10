public static class RomanNumeralExtension
{
    public static string ToRoman(this int value)
    {
        string str = value.ToString();
        string result = "";
        for(int i = 0; i < str.Length; i++)
        {
            result = result + GetRoman(str[i], str.Length - 1 - i);
        }
        return result;
    }

    private static string GetRoman(char str, int position)
    {
        string result = "";
        int number = int.Parse(str.ToString());
        
        switch (position) {
            case 3:
                for (int i = 0; i < number; i++)
                {
                    result += "M";
                }
                break;
            case 2:
                result += FindString("CM", "CD", "D", "C", number);
                break;
            case 1:
                result += FindString("XC", "XL", "L", "X", number);
                break;
            case 0:
                result += FindString("IX", "IV", "V", "I", number);
                break;
        }
        return result;
    }

    private static string FindString (string nine, string four, string five, string one, int number) 
    {
        string result = "";
        if (number == 9) {
            result += nine;
        } else if (number == 4) {
            result += four;
        } else if (number == 5) {
            result += five;
        } else {
            int rep = number < 4 ? number : number - 5;
            result = number > 5 ? result + five : result;
            for (int i = 0; i < rep; i++)
            {
                result += one;
            }
        }
        return result;
    }
}