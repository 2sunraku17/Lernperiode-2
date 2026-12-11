string[] karte = File.ReadAllLines("input3.1.txt");

int hoehe = karte.Length;
int breite = karte[0].Length;

int anzahl = 0;

for (int zeile = 0; zeile < hoehe; zeile++)
{
    for (int spalte = 0; spalte < breite; spalte++)
    {
        for (int groesse = 1; zeile + groesse < hoehe && spalte + groesse < breite; groesse++)
        {
            if (karte[zeile][spalte] == '#' &&
                karte[zeile][spalte + groesse] == '#' &&
                karte[zeile + groesse][spalte] == '#' &&
                karte[zeile + groesse][spalte + groesse] == '#')
            {
                anzahl++;
            }
        }
    }
}

Console.WriteLine("Antwort: " + anzahl);
