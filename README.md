# Lernperiode-2

# Grob-Planung

## 16.10.2026
- [x] Ein zufälliges Zahlenratespiel entwickeln, das einem mit den Hinweisen „höher“ und „tiefer“ beim Erraten der Zahl hilft.
- [x] Auf Empfehlung des Lehrers habe ich eine Überprüfung für ungültige Eingaben programmiert. Wenn man etwas anderes als eine Zahl zwischen 1 und 100 eingibt, erscheint die Meldung „Ungültige Eingabe“.
- [ ] Levels hinzufügen man kann entscheiden Lvl.1 = 1 bis 100,  Lvl.2 = 1-1000,  Lvl.3 = 1 bis 100'000

✍️Heute habe ich mit der Startaufgabe des Lehrers angefangen, nämlich ein Zahlenratespiel zu programmieren. Er hat mir empfohlen, ungültige Eingaben auszusortieren und dem Benutzer eine Nachricht anzuzeigen, dass er eine falsche Eingabe gemacht hat, die nicht zur Fragestellung passt.




## 23.10.2026
- [x] Den Benutzer nach der gewünschten Passwortlänge fragen und die Eingabe im Programm verarbeiten. Anschliessend soll die eingegebene Länge zur Kontrolle im Terminal ausgegeben werden.
- [x] Einen Passwort-Generator entwickeln, der mithilfe von Zufallszahlen Kleinbuchstaben und Zahlen auswählt und zu einem Passwort kombiniert. Die Länge des generierten Passworts soll der eingegebenen Länge entsprechen.
- [x] Den Passwort-Generator um Grossbuchstaben und Sonderzeichen erweitern, damit abwechslungsreichere Passwörter erstellt werden können. Der Benutzer soll auswählen können, welche Zeichentypen im Passwort vorkommen dürfen.
- [x] Eine Überprüfung für ungültige Eingaben programmieren, damit beispielsweise falsche Passwortlängen erkannt und mit einer Fehlermeldung beantwortet werden. Zusätzlich soll der Benutzer bestimmen können, wie viele Passwörter generiert und anschliessend im Terminal angezeigt werden.

✍️ Heute habe ich einen Passwort-Generator programmiert, bei dem man die Länge, die Zeichentypen und die Anzahl der Passwörter selbst wählen kann.


## 30.10.2026

- [x] HA: Eine Passwort-Bewertung programmieren: Am Schluss wird der Benutzer gefragt, ob er das Passwort bewerten lassen möchte. Wenn er „j“ eingibt, bekommt das Passwort eine Bewertung von 1 bis 10. Die Bewertung hängt davon ab, wie viele Zeichentypen ausgewählt wurden (Kleinbuchstaben, Grossbuchstaben, Zahlen, Sonderzeichen) und wie lang das Passwort ist. Je länger das Passwort und je mehr Zeichentypen, desto besser die Bewertung.


- [x] Ein Schere-Stein-Papier-Spiel programmieren, bei dem der Benutzer etwas eingibt und der Computer zufällig auswählt.
- [x] Die Gewinnregeln programmieren und ungültige Eingaben mit einer Fehlermeldung abfangen.
- [x] Mehrere Runden ermöglichen und einen Punktestand für Benutzer und Computer mitzählen.
- [x] Am Schluss den Gesamtsieger anzeigen und fragen, ob man nochmals spielen möchte (j/n).

✍️ Heute habe ich ein Schere Stein Papier Game programmiert was eine Zufallsoption nimmt nachdem ich meine gesagt habe (Schere, Stein oder Papier). Ich habe diese Idee umgesetzt, da ich es liebe spassige Projekte zu machen und ich eh mit "random" arbeiten wollte weil ich Schwierigkeiten letztes mal hatte.

## 06.11.2026

- [x] HA: Mit ToLower() die Eingabe in Kleinbuchstaben umwandeln, damit das Programm „Papier“ und „papier“ beide erkennt.


- [x] Ein Kampfspiel im Terminal programmieren, bei dem per Zufall ein Monster erscheint: Goblin (50 %), Shrek (35 %) oder Drache (15 %). Jedes Monster hat eigene Lebenspunkte und eigenen Schaden.
  
- [x] Den Kampf programmieren: Der Benutzer greift an, das Monster greift zurück, und nach jeder Runde werden die Lebenspunkte angezeigt.

- [x] Mehrere Aktionen einbauen: Angreifen, Heilen (max. 3x) und Spezialangriff (max. 1x). Ungültige Eingaben werden mit einer Fehlermeldung abgefangen.
 
- [x] Nach einem Sieg erscheint ein neues Monster. Am Schluss wird angezeigt, wie viele Monster man besiegt hat, und gefragt, ob man nochmals spielen möchte (j/n).


✍️ Heute habe ich ein Monster-Kampfspiel im Terminal programmiert, bei dem zufällig ein Goblin, Shrek oder Drache erscheint und man mit Angreifen, Heilen und einem Spezialangriff gegen die Monster kämpft.


## 13.11.2026

- [x] Am Anfang den Spielernamen abfragen und ihn im Spiel verwenden, zum Beispiel „Muris greift an und macht 15 Schaden!“ und bei der Lebenspunkte-Anzeige.

- [x] Farben einbauen mit Console.ForegroundColor: Schaden wird rot angezeigt, Heilung grün und Fehlermeldungen gelb.

- [x] Ein neues Monster hinzufügen (z. B. Skelett) mit eigenen Lebenspunkten und eigenem Schaden. Die Wahrscheinlichkeiten werden so angepasst, dass sie zusammen 100 % ergeben.

- [x] Am Anfang einen Schwierigkeitsgrad auswählen lassen (1 = leicht, 2 = schwer): Bei leicht startet der Spieler mit 150 Lebenspunkten, bei schwer mit 70. Ungültige Eingaben werden mit einer Fehlermeldung abgefangen.


✍️ Heute habe ich mein Monsterspiel erweitert: Am Anfang gibt man jetzt seinen Namen ein und wählt einen Schwierigkeitsgrad. Ausserdem gibt es mit dem Skelett ein neues Monster, und Schaden, Heilung und Fehler werden in verschiedenen Farben angezeigt. Dabei habe ich gemerkt, dass mein Visual-Studio-Projekt nicht mit GitHub verbunden ist. Das will ich als Hausaufgabe lösen.

## 20.11.2026

- [x] HA: Mein GitHub-Repo „Lernperiode-2“ in Visual Studio klonen, das Monsterspiel als Projektordner hinzufügen und mit „Commit und Push“ hochladen, damit Änderungen direkt aus Visual Studio auf GitHub kommen.
Antwort: Code vom Monsterspiel: https://github.com/2sunraku17/Spiel. Aus diesem Grund habe ich die Spiel-.cs Dateien gelöscht oder werde sie noch löschen, denn das ganze Projekt mit Aktualisierungen befindet sich in 2sunraku17/Spiel

- [x] Kritische Treffer einbauen: Jeder Angriff hat eine Chance von 5 %, doppelten Schaden zu machen. Dann erscheint in Rot die Meldung „Kritischer Treffer!“.

- [x] Ausweichen einbauen: Der Spieler hat eine Chance von 15 %, einem Monsterangriff auszuweichen. Dann bekommt er keinen Schaden, und es erscheint die Meldung „Du bist ausgewichen!“.

- [x] Ein Upgrade-System einbauen: Nach jeweils 2 besiegten Monstern kann der Spieler eins von drei Upgrades wählen: +10 % Crit-Chance, +20 maximale Lebenspunkte oder +5 Schaden. Ungültige Eingaben werden mit einer Fehlermeldung abgefangen.

- [x] Am Spielende eine Statistik anzeigen: wie viele Runden gespielt wurden, wie viel Schaden man insgesamt gemacht hat und wie oft man sich geheilt hat.

✍️ Heute habe ich mein Monsterspiel um kritische Treffer, Ausweichen und ein Upgrade-System erweitert, bei dem man nach jedem zweiten Sieg stärker werden kann. Am Spielende wird jetzt ausserdem eine Statistik mit Runden, Schaden und Heilungen angezeigt.




## 27.11.2026

- [x] HA: Im Repo „Spiel“ ein README erstellen, das erklärt, worum es im Monsterspiel geht und wie man es spielt (Aktionen, Monster, Upgrades). Im Lernjournal von „Lernperiode-2“ einen Link zum Repo „Spiel“ einfügen.

- [x] Einen Endboss einbauen: Nach 5 besiegten Monstern erscheint statt eines normalen Monsters der Endboss mit vielen Lebenspunkten und viel Schaden. Wenn man ihn besiegt, erscheint eine spezielle Siegesmeldung.

- [x] Monster-Spezialangriffe einbauen: Der Drache hat eine Chance von 20 %, Feuer zu speien und doppelten Schaden zu machen. Dann erscheint in Rot die Meldung „Der Drache speit Feuer!“.

- [x] Ein Gold-System einbauen: Jedes besiegte Monster gibt Gold (z. B. Goblin 5, Drache 30). Nach jedem Kampf kann man für 20 Gold einen Heiltrank kaufen. Bei zu wenig Gold oder ungültiger Eingabe erscheint eine Fehlermeldung.

✍️ Heute habe ich mein Monsterspiel um einen Endboss, einen Feuerangriff für den Drachen und ein Gold-System mit Heiltränken erweitert. Ausserdem habe ich im Repo „Spiel“ ein README erstellt, das erklärt, wie das Spiel funktioniert.



## 04.12.2026

- [x] HA: Godot (.NET-Version) installieren und ein 2D-Projekt erstellen. Einen Boden und ein paar Plattformen bauen und eine Spielerfigur programmieren, die mit den Pfeiltasten läuft, mit der Leertaste springt und durch die Schwerkraft wieder runterfällt.

- [x] HA: Ein Monster einbauen, das auf dem Boden hin und her läuft. Wenn der Spieler das Monster berührt, verliert er Lebenspunkte. Die Lebenspunkte werden oben im Bild mit einem Label angezeigt.

- [x] Advent of Code Day 1 Teil 1: Die Container-IDs aus input.txt mit File.ReadAllLines() einlesen, leere Zeilen überspringen und jede Zeile mit int.Parse() in eine Zahl umwandeln. Mit einem Dictionary<int, int> zählen, wie oft jede ID vorkommt. Danach das Dictionary in eine Liste umwandeln, absteigend nach Anzahl sortieren und die drei häufigsten IDs miteinander multiplizieren (Ergebnis als long).

- [x] Advent of Code Day 1 Teil 2: Den Code von Teil 1 wiederverwenden und die Sortierung umdrehen (aufsteigend statt absteigend), damit die drei IDs zuoberst stehen, die am seltensten vorkommen. Diese drei IDs miteinander multiplizieren und die Lösung abgeben.

✍️ Heute habe ich Day 1 von Advent of Code gelöst und dabei zum ersten Mal ein Dictionary benutzt, um zu zählen, wie oft jede ID vorkommt. Mit Sort() habe ich danach die häufigsten und die seltensten IDs gefunden.


## 11.12.2026

- [x] HA: Advent of Code Day 2 Teil 1: Den Input mit File.ReadAllText() einlesen und mit einer foreach-Schleife jeden Buchstaben durchgehen. Mit IndexOf() und Modulo (%) die Distanz zur nächsten Farbe berechnen und alle Distanzen in einem long aufsummieren. Zuerst mit den Beispielen testen, dann die Lösung abgeben.

- [x] Advent of Code Day 2 Teil 2: Die Änderungen gegenüber Teil 1 analysieren, den bestehenden Code anpassen und die Lösung abgeben.

- [x] Advent of Code Day 3 Teil 1: Die Karte mit File.ReadAllLines() als 2D-Raster (Grid) einlesen und einzelne Felder mit karte[y][x] abfragen. Mit verschachtelten for-Schleifen jede mögliche linke obere Ecke und jede Quadratgrösse durchgehen und prüfen, ob an allen vier Ecken ein Baum (#) steht. Alle gefundenen Quadrate zählen und zuerst mit den Beispielen testen (5 und 30).

✍️ Heute habe ich Day 2 und Teil 1 von Day 3 von Advent of Code gelöst. Bei Day 2 habe ich gelernt, wie man mit Modulo (%) im Kreis rechnet, und dass man die input.txt in Visual Studio auf „Immer kopieren“ stellen muss, damit das Programm sie findet. Bei Day 3 habe ich die Karte als Raster eingelesen und mit verschachtelten for-Schleifen alle Quadrate gezählt.


## 18.12.2026


- [x] Advent of Code Day 3 Teil 2: Den Code in Methoden aufteilen und so erweitern, dass auch gedrehte Quadrate gezählt werden. Zuerst mit den Beispielen testen (6 und 196), dann die Lösung abgeben.
  
- [x] Advent of Code Day 4 Teil 1: Die Barcodes einlesen und für jeden die kürzeste Anweisung finden, die mit Wiederholen den Barcode ergibt (? = egal). Alle Längen zusammenzählen und mit dem Beispiel testen (16).

- [x] Advent of Code Day 4 Teil 2: Die Änderungen gegenüber Teil 1 analysieren, den bestehenden Code anpassen und die Lösung abgeben.

- [x] Advent of Code Day 5 Teil 1: Die Knöpfe einlesen und für jeden Knopf eine Methode schreiben. Mit einem HashSet alle Zahlen sammeln, die man mit max. 3 Knopfdrücken erreicht, und zusammenzählen. Zuerst mit dem Beispiel testen (4268).

- [x] Advent of Code Day 5 Teil 2: Die Änderungen gegenüber Teil 1 analysieren, den bestehenden Code anpassen und die Lösung abgeben.

# Fertige Lernperiode

### Douku:
In dieser Lernperiode habe ich verschiedene Programme in C# programmiert. Angefangen habe ich mit einem Zahlenratespiel, bei dem man mit den Hinweisen „höher“ und „tiefer“ eine Zufallszahl erraten muss. Danach habe ich einen Passwort-Generator gemacht, bei dem man die Länge, die Zeichentypen und die Anzahl der Passwörter selbst wählen kann. Am Schluss bekommt das Passwort noch eine Bewertung von 1 bis 10. Danach habe ich ein Schere-Stein-Papier-Spiel mit Punktestand programmiert.

Mein grösstes Projekt war das Monsterspiel im Terminal. Dort kämpft man gegen zufällige Monster wie Goblin, Shrek, Drache oder Skelett und kann angreifen, sich heilen oder einen Spezialangriff machen. Mit der Zeit habe ich immer mehr eingebaut: Spielernamen, Schwierigkeitsgrade, Farben, kritische Treffer, Ausweichen, Upgrades, Gold mit Heiltränken, einen Endboss und eine Statistik am Schluss. Den Code habe ich auf GitHub hochgeladen und ein README dazu geschrieben: https://github.com/2sunraku17/Spiel

Als Hausaufgabe habe ich in Godot ein kleines 2D-Spiel gemacht, mit einer Spielerfigur, die laufen und springen kann, und einem Monster, das Lebenspunkte abzieht. Zum Schluss habe ich bei Advent of Code mitgemacht und Day 1 bis Day 5 gelöst, jeweils Teil 1 und Teil 2. Dabei habe ich mit Dictionary, HashSet, Modulo, 2D-Rastern, verschachtelten Schleifen und eigenen Methoden gearbeitet. Die Dateien habe ich nach Tag und Teil benannt, zum Beispiel 4.2AdventOfCode.cs.


### Reflexion:
Am meisten Spass gemacht haben mir das Monsterspiel, der Passwort-Generator und Advent of Code. Beim Monsterspiel fand ich es cool, dass ich jede Woche neue Sachen einbauen konnte und das Spiel immer besser wurde. Bei Advent of Code hat es mir gefallen, dass man eine echte Lösung abgeben kann und sofort sieht, ob sie stimmt.

Am schwierigsten war für mich, die Logik bei Advent of Code zu verstehen. Die Aufgaben sind lang und auf Englisch, und ich musste oft zuerst herausfinden, was überhaupt gefragt ist, bevor ich programmieren konnte. Besonders bei Teil 2 ändert sich die Aufgabe oft so, dass der Code von Teil 1 nicht mehr reicht, zum Beispiel weil er zu langsam ist. Auch Godot war schwierig, weil es ein ganz neues Programm für mich war und alles anders funktioniert als in Visual Studio.

Gelernt habe ich viel über Zufallszahlen, das Abfangen von ungültigen Eingaben, Dictionaries, HashSets, das Aufteilen von Code in Methoden und wie man Projekte mit GitHub verbindet. In der nächsten Lernperiode will ich mehr selbst ausprobieren, bevor ich nach Hilfe frage, damit ich die Lösungen besser verstehe und mir länger merken kann.
