public class Anagram
{
    private string baseWord = "";
    public Anagram(string baseWord)
    {
        this.baseWord = baseWord.Trim().ToLower();
    }

    public string[] FindAnagrams(string[] potentialMatches)
    {
        List<string> anagrams = new List<string>();

        foreach (string word in potentialMatches)
        {
            string wordToCheck = word.ToLower().Trim();
            if (baseWord != "" && wordToCheck != "" && wordToCheck != baseWord && wordToCheck.Length == word.Length)
            {
                char[] baseArray = baseWord.ToCharArray();
                char[] checkArray = wordToCheck.ToCharArray();
                baseArray.Sort();
                checkArray.Sort();
                if (string.Join("", baseArray) == string.Join("", checkArray))
                {
                    anagrams.Add(word);
                }
            }
        }
        return anagrams.ToArray();
    }
}