public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        List<(int, int)> rimaste = dominoes.ToList();
        if (rimaste.Count() == 0) return true;
        int valoreIniziale = rimaste[0].Item1;
        int estremitaLibera = rimaste[0].Item2;
        rimaste.Remove(rimaste[0]);
        return Try(estremitaLibera, valoreIniziale, rimaste);
    }

    private static bool Try(int estremitaLibera, int valoreIniziale, List<(int, int)> rimaste)
    {
        if (rimaste.Count() == 0)
        {
            return estremitaLibera == valoreIniziale;
        }
        for(int i = 0; i < rimaste.Count(); i++)
        {
            var t = rimaste[i];
            if (t.Item1 == estremitaLibera || t.Item2 == estremitaLibera)
            {
                int newLibera = t.Item1 == estremitaLibera ? t.Item2 : t.Item1;
                rimaste.RemoveAt(i);
                if (Try(newLibera, valoreIniziale, rimaste))
                {
                   return true; 
                } else {
                    rimaste.Insert(i, t);
                }
            }
        }
        return false;
    }
}