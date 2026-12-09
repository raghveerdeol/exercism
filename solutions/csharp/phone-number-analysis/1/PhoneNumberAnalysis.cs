public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string[] separatedNumbers = phoneNumber.Split("-");

        bool isNewYork = separatedNumbers[0] == "212";
        bool isFake = separatedNumbers[1] == "555" && separatedNumbers[2] == "1234";
        string localNumber = separatedNumbers[2];
        return (isNewYork, isFake, localNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
