string eingabe = File.ReadAllText("input.txt").Trim();

string[] knoepfe = eingabe.Replace("[", "").Replace("]", "").Split(' ');

HashSet<long> alleZahlen = new HashSet<long>();
List<long> aktuell = new List<long>();

alleZahlen.Add(0);
aktuell.Add(0);

for (int druck = 1; druck <= 3; druck++)
{
    List<long> neu = new List<long>();

    foreach (long wert in aktuell)
    {
        foreach (string knopf in knoepfe)
        {
            long ergebnis = Druecken(wert, knopf);
            neu.Add(ergebnis);
            alleZahlen.Add(ergebnis);
        }
    }

    aktuell = neu;
}

long summe = 0;

foreach (long zahl in alleZahlen)
{
    summe += zahl;
}

Console.WriteLine("Antwort: " + summe);


static long Druecken(long wert, string knopf)
{
    if (knopf == "oct")
    {
        return long.Parse(Convert.ToString(wert, 8));
    }

    if (knopf == "bksp")
    {
        string text = wert.ToString();

        if (text.Length == 1)
        {
            return 0;
        }

        return long.Parse(text.Substring(0, text.Length - 1));
    }

    if (knopf.StartsWith("*"))
    {
        return wert * long.Parse(knopf.Substring(1));
    }

    if (knopf.StartsWith("/"))
    {
        return wert / long.Parse(knopf.Substring(1));
    }

    if (knopf.Contains("->"))
    {
        string[] teile = knopf.Split("->");
        return long.Parse(wert.ToString().Replace(teile[0], teile[1]));
    }

    if (wert == 0)
    {
        return long.Parse(knopf);
    }

    return long.Parse(wert.ToString() + knopf);
}
