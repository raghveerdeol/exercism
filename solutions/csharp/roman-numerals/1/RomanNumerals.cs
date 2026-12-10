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
                if (number == 9) {
                    result += "CM";
                } else if (number == 4) {
                    result += "CD";
                } else if (number == 5) {
                    result += "D";
                } else {
                    int rep = number < 4 ? number : number - 5;
                    result = number > 5 ? result + "D" : result;
                    for (int i = 0; i < rep; i++)
                    {
                        result += "C";
                    }
                }
                break;
            case 1:
                if (number == 9) {
                    result += "XC";
                } else if (number == 4) {
                    result += "XL";
                } else if (number == 5) {
                    result += "L";
                } else {
                    int rep = number < 4 ? number : number - 5;
                    result = number > 5 ? result + "L" : result;
                    for (int i = 0; i < rep; i++)
                    {
                        result += "X";
                    }
                }
                break;
            case 0:
                if (number == 9) {
                    result += "IX";
                } else if (number == 4) {
                    result += "IV";
                } else if (number == 5) {
                    result += "V";
                } else {
                    int rep = number < 4 ? number : number - 5;
                    result = number > 5 ? result + "V" : result;
                    for (int i = 0; i < rep; i++)
                    {
                        result += "I";
                    }
                }
                break;
        }
        return result;
    }
}