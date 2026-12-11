string farben = "roygbv";

string rest = File.ReadAllText("input.txt").Trim();

int position = 0;
long distanz = 0;

while (rest.Length > 0)
{
    for (int schritte = 6; schritte >= 1; schritte--)
    {
        int ziel = (position + schritte) % 6;
        char farbe = farben[ziel];

        if (rest.Contains(farbe))
        {
            rest = rest.Remove(rest.IndexOf(farbe), 1);
            distanz += schritte;
            position = ziel;
            break;
        }
    }
}

Console.WriteLine("Antwort: " + distanz);
