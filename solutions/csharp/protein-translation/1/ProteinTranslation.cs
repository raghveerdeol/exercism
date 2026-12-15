public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        if (strand == "") return [];
        List<string> amino = new List<string>();
        int startIndex = 0;
        string codon = strand.Substring(startIndex, 3);
        int letterToCheck = strand.Length - 3;

        while (codon != "UAA" && codon != "UAG" && codon != "UGA")
        {
            switch (codon)
            {
                case "AUG":
                    amino.Add("Methionine");
                    break;
                case "UUU":
                case "UUC":
                    amino.Add("Phenylalanine");
                    break;
                case "UUA":
                case "UUG":
                    amino.Add("Leucine");
                    break;
                case "UCU":
                case "UCC":
                case "UCA":
                case "UCG":
                    amino.Add("Serine");
                    break;
                case "UAU":              
                case "UAC":
                    amino.Add("Tyrosine");
                    break;
                case "UGU":
                case "UGC":
                    amino.Add("Cysteine");
                    break;
                case "UGG":
                    amino.Add("Tryptophan");
                    break;
            }
            if (letterToCheck > 0)
            {
                letterToCheck -= 3;
                startIndex += 3;
                codon = strand.Substring(startIndex, 3);
            } else {
                codon = "UAA";
            }
        }
        
        return amino.ToArray();
    }
}