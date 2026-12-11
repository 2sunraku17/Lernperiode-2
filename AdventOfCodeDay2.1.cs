string farben = "roygbv";

string programm = File.ReadAllText("input.txt").Trim();

int position = 0;
long distanz = 0;

foreach (char befehl in programm)
{
    int ziel = farben.IndexOf(befehl);

    int schritte = (ziel - position + 6) % 6;

    if (schritte == 0)
    {
        schritte = 6;
    }

    distanz += schritte;
    position = ziel;
}

Console.WriteLine("Antwort: " + distanz);
