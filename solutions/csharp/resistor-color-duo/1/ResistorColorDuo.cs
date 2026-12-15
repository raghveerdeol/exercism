public static class ResistorColorDuo
{
    public static int Value(string[] colors)
    {
        string[] data = ["black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"];

        string result = "";
        for (int i = 0; i < 2; i++)
        {
            result += Array.IndexOf(data, colors[i]);
        }
        return int.Parse(result);
    }
}
