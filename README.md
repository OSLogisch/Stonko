# STONKO

Spielbarer DesktopGL-Prototyp für .NET 8 mit SDL2 und OpenGL. Im Repository ausführen:

```sh
dotnet build -c Release
dotnet run --project Tests -c Release
dotnet run --project Game -c Release -- 42
```

Ohne `-- 42` startet ein zufälliger Seed. Das Fenster benötigt 1200 × 720 Pixel. Der Testtreiber läuft ohne Grafik und beendet sich bei einer fehlgeschlagenen Prüfung mit Fehlercode.

## Spielen

Beim Start mit 1–3 eine freigeschaltete Stadt wählen. Leipzig nutzt die normalen Bossziele, Hamburg 115 % und Sydney 130 %. Ein regulärer Sieg schaltet die nächste Stadt dauerhaft frei. Nach dem Run öffnet M die Stadtauswahl.

- K öffnet den Katalog der spielbaren Inhalte. Mit 1–5 zwischen den Kategorien wechseln, bei mehreren Seiten mit den Pfeiltasten blättern. K oder Esc kehren ins Spiel zurück.
- Leertaste würfelt im Uhrzeigersinn. Vor dem nächsten Wurf mit B das aktuelle Grundstück kaufen oder ausbauen. Mehrere Stufen pro Besuch sind möglich.
- Auf einem freien Bauplatz mit 1–3 eine dauerhafte Infrastruktur wählen. Ihre Boni gelten brettweit und addieren sich.
- Im Shop mit 1–9 kaufen, mit F1–F5 Lizenzen ersatzlos ablegen und mit Enter weiter. Jedes Angebot ist einmal pro Shop verfügbar. Lizenzen sind einzigartig.
- Auf dem Brett mit F1–F3 einen Gegenstand verbrauchen. Pro Wurf kann ein Würfeleffekt vorgemerkt werden.
- Nach dem Endboss mit Enter optional in Endless wechseln. Nach Sieg oder Niederlage mit R denselben Seed oder mit N einen neuen spielen. F6 speichert den aktuellen Run, F9 lädt ihn. Esc beendet das Spiel.

## Vorläufiges Balancing

Ein W6, 180 Startkapital und 5 pro Schritt. Beim Start verfallen überschüssige Schritte. Kapital und Besitz bleiben erhalten. Nur Einnahmen der Bossrunde zählen zum Ziel, auch Prämien. Käufe reduzieren nur das Kapital. Nach zwei Equip-Runden mit je einem Shop folgt der Boss. Der siebte Boss zählt als regulärer Sieg. In Endless steigt das Gewinnziel pro Ante um 25 Prozent des letzten regulären Bossziels, bis zur numerischen Obergrenze.

Kauf, Haus und Hotel kosten den einfachen, doppelten und dreifachen Grundpreis. Die Miete verdoppelt sich je Ausbau. Nach festen Boni folgen gemeinsam der prozentuale Mietbonus und 10 Prozent je weiterem Grundstück derselben Gruppe. Es wird abgerundet. Bei Durchquerung zählt nur der freigeschaltete Anteil der Miete. Tipp für den ersten Boss: Wegerecht früh kaufen und Prämien für den Boss aufheben.

## Aufbau und Umfang

`Core/Run.cs` enthält die Simulation ohne Grafik und Eingaben. `Core/rules.json` definiert Preise, Ziele, Würfelseiten, Effekte und Felder (0 Start, -1 Infrastruktur, positive Nummern ab 1 für Gruppen). Die aktuelle Oberfläche ist für 20 Felder, drei Bauoptionen und neun Angebote ausgelegt. Neue Effektarten benötigen zusätzlich C#-Logik. `Game` zeichnet nur bei Änderungen und verarbeitet Tasteneingaben mit 30 Hz.

Ein Startbrett mit einer Spielfigur und einem Würfeltyp. Weitere Kataloginhalte, Siegesprämien aus den drei Inhaltskategorien und Achievements sind offen. Die Simulationstests nutzen eine feste Kaufstrategie zur Plausibilitätsprüfung. Ihre Siegquote ist keine Prognose für Spieler.
