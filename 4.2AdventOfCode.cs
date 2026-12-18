string[] zeilen = File.ReadAllLines("input.txt");

string barcode = string.Join("", zeilen);

Console.WriteLine("Antwort: " + KuerzesteLaenge(barcode));


static int KuerzesteLaenge(string barcode)
{
    for (int laenge = 1; laenge <= barcode.Length; laenge++)
    {
        if (Passt(barcode, laenge))
        {
            return laenge;
        }
    }

    return barcode.Length;
}


static bool Passt(string barcode, int laenge)
{
    char[] farbe = new char[laenge];

    for (int i = 0; i < laenge; i++)
    {
        farbe[i] = '?';
    }

    for (int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?')
        {
            continue;
        }

        int platz = i % laenge;

        if (farbe[platz] == '?')
        {
            farbe[platz] = barcode[i];
        }
        else if (farbe[platz] != barcode[i])
        {
            return false;
        }
    }

    return true;
}
