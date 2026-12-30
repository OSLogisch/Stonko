# STONKO

Desktop-Spiel für .NET 8 mit MonoGame DesktopGL. Aus dem Repository starten:

    dotnet run --project Game -c Release -- 42

Ohne Seed-Argument beginnt ein zufälliger Run. Wähle eine Stadt, ein freigeschaltetes Brett, eine Figur und einen Würfel. Ein Run hat sieben Antes mit je zwei Vorrunden und einer Bossrunde. Nur die Einnahmen der Bossrunde zählen fürs Ziel. Nach dem zweiten Boss wählst du eines von zwei Würfelupgrades. Nach dem siebten Boss kannst du deine Siegesprämie auswählen und optional Endless spielen.

## Steuerung

Unter Optionen schaltet C zwischen CRT aus, sanft und stark. Enter pausiert die Animationen einschließlich des Stadtplans.

| Situation | Tasten |
| --- | --- |
| Hauptmenü und Pause | 1 oder Enter startet die Auswahl bzw. setzt den Run fort. 3–6 öffnen Katalog, Erfolge, Statistik und Optionen. Esc pausiert im Run und geht in Untermenüs zurück. 7 speichert in der Pause und beendet das Spiel. |
| Im Run | Leertaste würfelt. Tab zeigt den Wurf vor der Bewegung und erlaubt bei komplettem Campus einen Neuwurf. B kauft oder baut die aktuelle Straße. Auf einem Bauplatz wählst du mit 1–3 den Anlagentyp. |
| Artikel und Ziele | F1–F3 verbrauchen Artikel. Die eckigen Klammern wählen ein Zielfeld. M und danach 1–5 weisen dieses Ziel einer geeigneten Lizenz zu. Weitere Optionen stehen am Brett. |
| Shop | Tab zeigt die Details des nächsten Angebots. 1–9 kaufen. Pfeiltasten blättern bei weiteren Angeboten. R zieht offene Angebote für 20 neu. F1–F5 legen Lizenzen ab. Shift+F1–F5 veredelt. Strg+F1–F5 verschiebt Lizenzen nach links, mit zusätzlicher Shift-Taste nach rechts. |
| Anlagenausbau | F7 wählt eine eigene Anlage im Shop. F8 baut sie für 80 aus. |
| Sammlung und Spielstand | K öffnet den Katalog. Zifferntasten wechseln die Kategorie, Pfeiltasten die Seite. Schrägstrich aktiviert die Suche nach Namen, IDs, Effekten und Partnern. F6 speichert, F9 lädt. |
| Nach dem Run | M öffnet die Stadtwahl. R wiederholt den Seed, N startet einen neuen. Offene Siegesprämien lassen sich mit P in der Stadtwahl einlösen. |

Die Kartenwerte und Rechenbeispiele stehen in [CONTENT.md](CONTENT.md). Der [Implementierungs- und Prüfstand](COMPLETENESS.md) dokumentiert die Fortschrittszuordnungen und die Runner-Prüfungen.

## Prüfen

GitHub Actions baut die Lösung und prüft Katalogdaten, Wechselwirkungen, Spielstände, Fortschritt und Desktop-Start. Der Simulationslauf verwendet dieselben Seeds pro Würfel und misst Siege, Boss-Ertragsgrenzen, Käufe und Speicherallokationen für die automatisierte Strategie.

    dotnet run --project Tests -c Release
    dotnet run --project Tests -c Release -- --balance

## Hafenansicht

Klick auf den Würfel zum Würfeln, auf die Straßenkarte zum Bauen oder auf einen Artikel zur Verwendung. Fahre über eine Lizenz für Details. Ein Klick hält die Anzeige offen. Die Minimap öffnet den Stadtplan mit Preisen und Mieten. Info zeigt die kontextabhängigen Tastenkürzel. Unter Option lassen sich die Bewegungen für die Sitzung abschalten. Klick oder Esc schließt die Ansicht.

Das Spiel lädt den fertigen Atlas `Game/Harbor.png`. Zur Bearbeitung mit Pillow 13.0.0 aus dem Projektverzeichnis `python3 Art/paint.py` starten. Der Generator prüft die Spritebereiche auf fehlende und identische Motive. Beschriftungen und Spielwerte zeichnet MonoGame zur Laufzeit.

[Grafikquellen, Lizenzen und Parallax-Ebenen](Art/SOURCES.md)
