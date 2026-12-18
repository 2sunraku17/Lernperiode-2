string[] barcodes = File.ReadAllLines("input.txt");

int summe = 0;

foreach (string barcode in barcodes)
{
    if (barcode == "")
    {
        continue;
    }

    summe += KuerzesteLaenge(barcode);
}

Console.WriteLine("Antwort: " + summe);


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
    for (int i = 0; i < barcode.Length; i++)
    {
        for (int j = 0; j < barcode.Length; j++)
        {
            if (i % laenge == j % laenge &&
                barcode[i] != '?' &&
                barcode[j] != '?' &&
                barcode[i] != barcode[j])
            {
                return false;
            }
        }
    }

    return true;
}
