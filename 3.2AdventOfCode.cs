string[] karte = File.ReadAllLines("input.txt");

List<int> baumX = new List<int>();
List<int> baumY = new List<int>();

for (int y = 0; y < karte.Length; y++)
{
    for (int x = 0; x < karte[y].Length; x++)
    {
        if (karte[y][x] == '#')
        {
            baumX.Add(x);
            baumY.Add(y);
        }
    }
}

int anzahl = 0;

for (int a = 0; a < baumX.Count; a++)
{
    for (int b = 0; b < baumX.Count; b++)
    {
        if (a == b)
        {
            continue;
        }

        int dx = baumX[b] - baumX[a];
        int dy = baumY[b] - baumY[a];

        if (IstBaum(karte, baumX[b] - dy, baumY[b] + dx) &&
            IstBaum(karte, baumX[a] - dy, baumY[a] + dx))
        {
            anzahl++;
        }
    }
}

Console.WriteLine("Antwort: " + anzahl / 4);


static bool IstBaum(string[] karte, int x, int y)
{
    if (y < 0 || y >= karte.Length || x < 0 || x >= karte[y].Length)
    {
        return false;
    }

    return karte[y][x] == '#';
}
