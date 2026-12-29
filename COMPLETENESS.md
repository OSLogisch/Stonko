# STONKO-Vollständigkeitsmatrix

Die bestätigten Spielregeln stammen aus [GDD.md](GDD.md), die Kartenwerte und Sonderregeln aus [CONTENT.md](CONTENT.md). Vorschläge außerhalb des Katalogs stehen in [MECHANICS.md](MECHANICS.md).

| Anforderung | Implementierung | Prüfung im Runner |
| --- | --- | --- |
| 100 Lizenzen | Fünf Plätze, Seltenheiten, situative, wiederholte und dauerhafte Effekte. Veredelung und Reihenfolge im Shop. | IDs, Namen, Preise, Seltenheiten, Effekte und Partner jedes Eintrags gegen CONTENT. Tests für Markierungen, Reiheneffekte, Kopien, Opfer und Miete. |
| 40 Consumables | Drei Plätze, Phasen, Ziele, Würfelartikel, Investitionen, Rabatte, zusätzliche Angebote und Artikeltausch. | Alle Katalogdaten gegen CONTENT. Phasen- und Zieltests, Bewegung, Fernkauf, Ausbau, Rückerstattung und Gebühren. |
| 48 Straßen und 12 Bezirke | Eigene Straßeneffekte, bezirksweite Boni, unterschiedliche Kauf- und Mietwerte, freie Anlagenplätze. | Alle Einträge und Bezirksregeln gegen CONTENT. Lage, Vollbesitz, Rundenzähler, Nachbarn und Kaufregeln. |
| Fünf Bretter | Vier vollständige Bezirke je Brett, Brettregeln und Auswahl. | Alle Layouts gegen CONTENT. Infrastrukturslots, Rückwärtsrunden, Rabatte und Bezirksprämie. |
| Drei Infrastrukturtypen | Bahnhof, Hafen und Flughafen. Einzelne Anlagen lassen sich im Shop ausbauen. | Preise gegen CONTENT. Regionalhalt, Freihafen und Direktflug mit Miet- und Schrittzahlungen. |
| 12 Figuren | Zwölf Perks, Auswahl, Ziele, Darstellung und dauerhafte Freischaltungen. | Alle Einträge gegen CONTENT. Perks in den jeweiligen Kauf-, Bau-, Miet-, Würfel- und Shopphasen. |
| Acht Würfel und 16 Varianten | Würfelseiten und Perks. Nach Boss 2 steht je Würfel A oder B für den Rest des Runs zur Wahl. | Seiten und Upgradebeschreibungen gegen CONTENT. Jede Variante einzeln sowie dieselben Simulationsseeds pro Würfel. |
| Gemeinsamer Effektkern | Feste Miete, additive Prozentboni und einzelne Faktoren. Abrunden je Zahlung. Schrittgeld vor Überfahrt, Landung und Investition. Eigene Regeln für Echos und Abschlusszahlungen. | Die drei Rechenproben aus CONTENT, Reihenfolge der Echos, kumulierte Zahlungsanteile über 100 %, alte Effektkombinationen. |
| Shop und Katalog | Vier Lizenz- und vier Artikelangebote mit Seltenheiten, Partnerwahl und Neuziehung. Markt-Zusatzangebot, Kreativbezirk-Gratiswahl, Figurenangebote sowie Katalogsuche. | Deterministische Ziehung, unveränderte verkaufte Plätze, Freischaltanzeige und Desktop-Smoke-Test. |
| Schwierigkeit, Boss und Endless | Sieben reguläre Antes, drei Städte, angekündigte Bossbeschränkungen und optionales Endless. | Reguläre Siege, Zielskalierung, Gegenspiel, Entscheidungen vor der Bosswertung und wiederholtes Endless. |
| Langzeitprogression | Sechs wählbare Siegesprämien, drei Stadtpakete und sechs an Bedingungen gebundene Inhalte. | Gesperrte Kategorien, einmalige Siegesprämie pro Run, Stadtfolge und persistente Freischaltung. |
| Speicherstände | Fortschritt, aktuelle Angebote, Charakter, Würfel, Brett und laufende Entscheidungen bleiben erhalten. | Alte Formate, stabiler Artikelbezug bei anderer Reihenfolge, Zustandssprünge und fortgesetzter Zufall nach Neuladen. |
| Balancing und Ressourcen | Reproduzierbare Sims über alle Würfel, Bretter und Städte mit Laufzeit- und Allokationsmessung. | 32 gemeinsame Seeds je Würfel, Brett und Stadt. Der Workflow fasst beobachtete Siege, Überschreitungen, Käufe und Speicherallokationen zusammen. |

## Offene Entwurfsdaten aus dem GDD konkretisiert

- Leipzig nutzt das normale Bossziel und schaltet Kleinstadt, Verwalter und Kontrast frei. Hamburg nutzt 115 % und blockiert pro Bossrunde die erste Überfahrtsmiete. Die Prämien sind Skyline, Lokführerin, Hafenmeister und Doppeltakt. Sydney nutzt 130 % und blockiert pro Bossrunde das erste Echo. Die Prämien sind Pilotin, Tüftler und Seitenschritt.
- Drei Anlagenarten ab Ante 4 schalten Metropolring frei. 1.000 Kapital schaltet Buchhalterin frei, das dreifache Bossziel Freigeist und ein Hotel im kompletten Bezirk Saniererin. Ein Anlagenausbau schaltet Formwandler frei. Endless-Ante 10 schaltet Auftragswürfel frei.
- Der erste Balancing-Lauf beobachtete mit der automatisierten Kaufstrategie besonders wenige Siege mit Doppeltakt. Die Ergebnisse der einzelnen Würfel stehen im GitHub-Actions-Protokoll. Die Kartenpreise und Bossziele aus dem Entwurf dienen als Vergleichsbasis.
