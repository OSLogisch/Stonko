# STONKO — Game Design Document (GDD)

**Version:** 0.1  
**Stand:** 29.12.2026  
**Status:** Lebendes Designdokument, Konzeptphase

Dieses Dokument hält die bisher besprochenen und bestätigten Designentscheidungen fest. Offene Fragen und unverbindliche Vorschläge sind ausdrücklich als solche gekennzeichnet. Zahlen in der bestätigten Progression und Slot-Limits sind Designvorgaben; konkrete Erträge, Preise und Effekte sind noch nicht balanciert.

## 1. Vision

STONKO ist ein eigenständiges Singleplayer-Wirtschafts-Roguelike, das ein würfelbasiertes Immobilienbrett mit einer runbasierten Progression kombiniert. Der Spieler bewegt sich über ein Brett, investiert in Immobilien und Infrastruktur und entwickelt durch Upgrades, Lizenzen, Würfel und Consumables einen individuellen Wirtschaftsbuild.

Das zentrale Spielversprechen: Aus einfachen Grundstückserträgen entsteht durch clevere Kombinationen und Multiplikatoren eine immer stärkere Geldmaschine. Während der Run fortschreitet, muss der Spieler steigende Gewinnanforderungen bewältigen.

**Designsäulen**

- Leicht verständlicher Einstieg über Würfeln, Bewegung und Immobilien.
- Strategische Entscheidungen über Investitionen, Ausrüstung und die Nutzung begrenzter Slots.
- Starke Synergien und eskalierende Gewinne.
- Wiederholbarkeit durch unterschiedliche Bretter, Spielfiguren, Würfel und Schwierigkeiten.
- Eigenständige Gestaltung von Spielbrett, Feldnamen, Figuren, Regeln und visueller Identität.

## 2. Begriffe

| Begriff | Bedeutung |
| --- | --- |
| Run | Ein vollständiger Spielversuch vom Start bis zur Niederlage oder zum Sieg in Ante 7; danach optional Endless. |
| Runde | Eine vollständige Brettumrundung; sie endet am bzw. beim Überqueren des Startfeldes. |
| Ante | Eine Fortschrittsstufe des Runs mit zwei Equip-Runden und einer Bossrunde. |
| Equip-Runde | Vorbereitungsrunde zum Verdienen von Geld, Investieren und Entwickeln des Builds. |
| Bossrunde | Runde, in der ein vorgegebenes Gewinnziel erreicht werden muss. |
| Lizenz | Ausrüstbarer Modifikator mit individuellem Effekt, früher als Equipment bezeichnet. |
| Consumable | Verbrauchbarer Gegenstand für einen einmaligen Effekt. |
| Perk | Individuelle Eigenschaft einer Spielfigur oder Infrastruktur; konkrete Ausgestaltung folgt. |

## 3. Run und Gameplay-Loop

Vor einem Run stehen die bereits freigeschalteten Spielbretter, Figuren, Würfeltypen und Schwierigkeiten zur Auswahl.

Ein regulärer Run besteht aus **7 Antes**. Jedes Ante folgt derselben Grundstruktur:

```text
Equip-Runde 1
    ↓
Shop 1
    ↓
Equip-Runde 2
    ↓
Shop 2
    ↓
Bossrunde (Gewinnziel)
    ↓
Erfolg → nächstes Ante / Ende bei Ante 7
Misserfolg → Run beendet
```

- Equip-Runden sind vorerst nicht überspringbar. Eine Skip-Mechanik kann später geprüft werden.
- Eine Runde endet nach einer vollständigen Brettumrundung.
- Nach jeder Equip-Runde steht ein Shop zur Verfügung.
- Der Boss prüft den in seiner Runde erwirtschafteten Gewinn, nicht das gesamte angesammelte Vermögen.
- Wird das Ziel verfehlt, endet der Run.
- In Ante 7 befindet sich der Endboss. Sein erfolgreicher Abschluss zählt als vollständiger Run-Sieg.
- Nach dem Endboss kann der Spieler optional in den Endless-Modus wechseln. Endless ist für den Run-Sieg und dessen reguläre Freischaltung nicht erforderlich.

Ein erfolgreich abgeschlossener regulärer Run umfasst damit 14 Equip-Runden, 14 Shop-Stopps und 7 Bossrunden (21 Brettumrundungen), sofern die Grundstruktur nicht durch spätere Sonderregeln geändert wird.

## 4. Spielbrett und Immobilien

### 4.1 Grundstruktur

Das Brett orientiert sich mechanisch an klassischen Immobilien-Brettspielen: kaufbare Grundstücke, Grundstücksgruppen mit unterschiedlichen Preisen und Erträgen sowie Gebäude-Upgrades. Der Spieler bewegt seine eigene Figur über das Brett; das Konzept ist auf Singleplayer ausgelegt.

Die konkreten Feldnamen, die Feldzahl, Anordnung und Gestaltung werden für STONKO eigenständig entworfen. Weitere mögliche Feldtypen (z. B. Ereignisse, Steuern oder Startfeld-Boni) wurden besprochen, sind als konkrete Mechaniken aber noch nicht final festgelegt.

### 4.2 Grundstücke

- Grundstücke bilden die Basis des Wirtschaftsbuilds.
- Grundstücksgruppen ermöglichen unterschiedliche Investitionsstrategien.
- Grundstücke können mit Häusern und Hotels ausgebaut werden.
- Gebäude und andere Upgrades beeinflussen Erträge und können Synergien erzeugen.
- Konkrete Grundstücksgruppen, Kaufpreise, Mieten, Baukosten, Bauvoraussetzungen und Upgrade-Stufen werden später festgelegt.

### 4.3 Variable Infrastrukturflächen

Anstelle fest vorgegebener Bahnhofsfelder gibt es variable Infrastrukturflächen, auf denen unterschiedliche Einrichtungen gebaut werden können:

| Einrichtung | Status |
| --- | --- |
| Bahnhof | Vorgesehen; individueller Perk noch offen |
| Flughafen | Vorgesehen; individueller Perk noch offen |
| Schiffshafen | Vorgesehen; individueller Perk noch offen |
| Weitere Infrastruktur | Möglich; Typen und Perks noch offen |

Die gewählte Einrichtung besitzt jeweils andere Perks und soll die Ausrichtung eines Builds beeinflussen. Bau- und Wechselregeln, Anzahl und Position dieser Flächen sowie konkrete Effekte sind offen.

### 4.4 Spielbretter

Es sind **5 verschiedene Spielbretter** vorgesehen. Ein Brett ist von Beginn an verfügbar; vier weitere werden progressiv freigeschaltet. Bretter dienen als alternative Ausgangskonfigurationen für Runs und sollen unterschiedliche Spielweisen ermöglichen. Ihre konkreten Unterschiede sind offen.

## 5. Würfel und Bewegung

- Würfel bestimmen die Bewegung der Spielfigur über das Brett.
- Es wird **8 verschiedene Würfeltypen** geben, davon einen als Startinhalt.
- Würfel und Würfelergebnisse sollen durch Upgrades, Consumables und weitere Effekte beeinflussbar sein.
- Die zuvor diskutierte Standardkonfiguration mit zwei sechsseitigen Würfeln bleibt ein Ausgangsvorschlag, bis Anzahl, Seiten und Würfelregeln festgelegt wurden.

Offen sind insbesondere die konkreten Würfeltypen, der Umfang der Manipulation, Regeln für Pasche oder erneutes Würfeln und die Interaktion zwischen Würfeln, Feldern und Modifikatoren.

## 6. Wirtschaft, Erträge und Multiplikatoren

### 6.1 Erträge

Die primäre Einnahmequelle eines eigenen Grundstücks ist die Miete, wenn die eigene Figur darauf landet. Es ist nicht notwendig, einen normalen Gegenspieler auf das Grundstück ziehen zu lassen.

Upgrades und Effekte können zusätzliche Arten der Ertragsauslösung ermöglichen:

| Auslöser | Designregel |
| --- | --- |
| Landen | Standardmechanik für Grundstücksmiete |
| Überqueren | Zusätzliche Erträge durch passende Effekte oder Upgrades |
| Passiv | Zusätzliche Erträge durch passende Effekte oder Upgrades |

### 6.2 Multiplikatoren

Felder, Grundstücks- und Gebäude-Upgrades, Lizenzen sowie weitere Effekte können den pro Runde erwirtschafteten Geldbetrag beeinflussen. Kombinationen sollen starke Synergien ermöglichen.

Das genaue Berechnungsmodell ist offen: Basiswerte, additive und multiplikative Boni, Auswertungsreihenfolge, Rundung, mögliche Mehrfachauslösung und Grenzen müssen gemeinsam mit dem Balancing definiert werden.

### 6.3 Kapital und Bossziel

Für den Boss wird der Gewinn der aktuellen Bossrunde als Zielgröße verwendet. Das Gesamtvermögen allein genügt nicht.

Noch zu klären:
- Wie verfügbares Kapital und Rundengewinn zusammenhängen.
- Ob und welche Ausgaben den gewerteten Rundengewinn reduzieren.
- Welche Geldbeträge nach einer Runde bzw. einem Ante erhalten bleiben.
- Wie Käufe finanziert werden und welche Folgen fehlendes Kapital hat.
- Wie die Gewinnziele über Antes, Schwierigkeiten und Endless skalieren.

## 7. Lizenzen

Lizenzen sind das zentrale Ausrüstungssystem von STONKO. Die Bezeichnung ersetzt den früher verwendeten Begriff Equipment; Equip-Runden behalten vorerst ihren Namen.

- Maximal **5 Lizenzslots**.
- Eine Lizenz besitzt einen individuellen Effekt.
- Lizenzen können miteinander sowie mit Grundstücken, Upgrades, Würfeln und weiteren Mechaniken synergieren.
- Je nach Lizenz ist sie austauschbar oder aufwertbar; die konkreten Regeln werden pro Lizenz definiert.
- Lizenzen sind Teil der Build-Entwicklung und des Shop-Systems.

Die konkrete Lizenzliste, Seltenheiten, Preise, Limitierungen, Upgrade-Stufen und mögliche Interaktionen werden erst in einer späteren Designphase ausgearbeitet. Frühere Beispiel-Lizenzen sind keine verbindlichen Inhalte.

## 8. Consumables

Consumables ergänzen den Build durch einmalig einsetzbare Gegenstände.

- Maximal **3 Consumable-Slots**, getrennt von den 5 Lizenzslots.
- Consumables können beispielsweise Würfel oder andere Spielmechaniken beeinflussen.
- Der konkrete Zeitpunkt, die Voraussetzungen und Auswirkungen einer Nutzung werden pro Consumable festgelegt.

Die Auswahl der tatsächlichen Consumables, Stapelregeln, Preise und Verbrauchsbedingungen bleibt offen.

## 9. Shop

Nach jeder Equip-Runde öffnet sich der Shop. Er dient der Vorbereitung auf spätere Runden und Bosse.

Vorgesehene Funktionen sind der Erwerb von Lizenzen, Consumables und weiteren Build-Verbesserungen. Die genaue Angebotspalette und die Regeln für Verkauf, Ersatz, Aufwertungen, Neuauswürfe und Preise sind noch zu definieren.

## 10. Bosse und Endless

- Jedes Ante endet mit einer Bossrunde und einem Gewinnziel.
- Das Ziel bezieht sich auf den Gewinn in der jeweiligen Bossrunde.
- In Ante 7 wartet der Endboss.
- Der Run gilt nach dem Endboss als gewonnen, unabhängig davon, ob Endless gespielt wird.
- Endless setzt den Run nach dem regulären Ende optional fort.

Individuelle Bossregeln, Einschränkungen und deren Reihenfolge wurden als Konzept besprochen; konkrete Bosse, Sonderregeln, Zielbeträge und Endless-Skalierung sind nicht festgelegt.

## 11. Langzeitprogression

### 11.1 Startinhalt und Gesamtumfang

| Kategorie | Gesamt | Startinhalt | Zusätzliche reguläre Sieges-Freischaltungen | Rest über Schwierigkeiten / Achievements |
| --- | ---: | ---: | ---: | ---: |
| Spielbretter | 5 | 1 | 1 | 3 |
| Spielfiguren | 12 | 1 | 3 | 8 |
| Würfeltypen | 8 | 1 | 2 | 5 |
| **Summe** | **25** | **3** | **6** | **16** |

Damit sind 22 der 25 Inhalte freischaltbar. Diese Tabelle bezieht sich ausschließlich auf Bretter, Figuren und Würfeltypen, nicht auf Lizenzen oder Consumables.

Spielfiguren besitzen individuelle Perks. Die konkreten Perks und Unterschiede zwischen Figuren werden später entworfen.

### 11.2 Reguläre Run-Siege

Ein Sieg entspricht dem Besiegen des Endbosses in Ante 7, nicht einer einzelnen Brettumrundung oder Bossrunde.

Bei einem vollständigen Sieg erhält der Spieler, solange noch reguläre Sieges-Freischaltungen verfügbar sind, genau eine Freischaltung:

1. Der Spieler wählt die gewünschte Kategorie (Spielbrett, Figur oder Würfel).
2. Das freizuschaltende Element innerhalb der gewählten Kategorie wird zufällig aus den noch verfügbaren regulären Sieges-Freischaltungen bestimmt.
3. Der Inhalt wird dauerhaft freigeschaltet und für folgende Runs verfügbar.
4. Eine Kategorie ohne verbleibende reguläre Sieges-Freischaltungen wird nicht mehr angeboten.

Die jeweiligen Obergrenzen für zusätzliche Freischaltungen auf diesem Weg sind 1 Brett, 3 Figuren und 2 Würfeltypen. Ohne Überschneidungen werden damit durch die ersten sechs gewonnenen Runs sechs Inhalte aus diesem Freischaltpool freigeschaltet. Der Spieler entscheidet die Reihenfolge der Kategorien; nicht den konkreten Inhalt.

Nach Ausschöpfung dieser regulären Freischaltungen werden die restlichen Inhalte ausschließlich über Schwierigkeitsstufen oder Achievements freigeschaltet. Die reguläre Siegprämie darf nicht von der Teilnahme am Endless-Modus abhängen.

### 11.3 Schwierigkeiten

- Schwierigkeitsstufen werden nach Städten benannt.
- Die erste Schwierigkeit ist von Anfang an verfügbar.
- Jede folgende Schwierigkeit wird freigeschaltet, indem der Spieler die unmittelbar vorherige Schwierigkeit erfolgreich abschließt.
- Bestimmte Spielbretter, Figuren und Würfel sind an das Besiegen bestimmter Schwierigkeiten gebunden.

Die Anzahl der Stufen, Städtenamen, Reihenfolge, Schwierigkeitseffekte und Zuordnung einzelner Belohnungen sind offen. Die zuvor diskutierten Städtenamen waren Beispiele, keine finale Liste.

### 11.4 Achievements

- Einige Spielbretter, Figuren und Würfel sind ausschließlich über Achievements freischaltbar.
- Achievements stellen einen vom regulären Sieges-Freischaltpool getrennten Weg dar.
- Konkrete Herausforderungen, Bedingungen und Belohnungen sind offen.
- Die 16 verbleibenden Inhalte werden auf Schwierigkeits- und Achievement-Freischaltungen verteilt. Die genaue Aufteilung ist offen.

### 11.5 Katalog

Ein Katalog zeigt alle bereits freigeschalteten Inhalte an und dient als zentraler Überblick über die Sammlung.

Mindestens die freigeschalteten Bretter, Spielfiguren einschließlich Perks und Würfeltypen gehören hinein. Der Umfang für Lizenzen, Consumables, Achievements, entdeckte bzw. gesperrte Einträge und die Darstellung des Fortschritts ist noch abzustimmen.

### 11.6 Implementierter Katalog

[CONTENT.md](CONTENT.md) legt die Karten, Brettlayouts, Perks, Preise und Auslösebedingungen für die Umsetzung fest. [COMPLETENESS.md](COMPLETENESS.md) hält die ergänzenden Entscheidungen zu Stadtregeln, Fortschritt und Prüfungen fest.

## 12. Präsentation und Technik — bisherige Vorschläge

Die folgenden Punkte wurden bereits als mögliche Richtung besprochen, sind aber nicht als endgültig bestätigte Vorgaben zu behandeln:

- Eigenständige 2D-Pixel-Art mit Retro-Brettspiel-Ästhetik.
- Gut lesbare und befriedigende Darstellung von Einnahmen und Multiplikatoren.
- C# und MonoGame als mögliche technische Grundlage.
- Effiziente, deterministische Spielsimulation mit niedrigem Ressourcen- und Akkuverbrauch.
- Seeded Runs, Statistiken und Rekorde als mögliche ergänzende Funktionen.

Zielplattformen, Eingabekonzepte, genauer Artstyle, Audio, UI und technische Architektur sind noch zu bestimmen.

## 13. Offene Designentscheidungen

| Bereich | Zu entscheiden |
| --- | --- |
| Brett | Anzahl und Anordnung der Felder, Unterschiede der 5 Bretter, weitere Spezialfelder |
| Immobilien | Preise, Mieten, Gruppenboni, Bau- und Upgrade-Regeln |
| Infrastruktur | Flächenanzahl, Typen, Perks, Bau- und Austauschregeln |
| Würfel | 8 konkrete Typen, Standardwürfelzahl, Manipulationsmechaniken |
| Figuren | 12 konkrete Figuren und ihre Perks |
| Lizenzen | Konkrete Inhalte, Effekte, Austausch- und Upgrade-Regeln |
| Consumables | Konkrete Inhalte, Nutzung und Stapelregeln |
| Wirtschaft | Kapitalmodell, Gewinnberechnung, Multiplikatorreihenfolge, Skalierung |
| Shop | Angebote, Preise, Verkauf, Verfügbarkeit, Rerolls |
| Bosse | 7 reguläre Bossstufen, Bossregeln und Gewinnziele |
| Endless | Skalierung, weitere Herausforderungen, Ende und Rekorde |
| Meta-Progression | Städte-Liste, Achievement-Bedingungen, Zuordnung aller 16 späteren Inhalte |
| Katalog | Sichtbarkeit gesperrter Inhalte, Erfassungsregeln für Lizenzen und Consumables |
| Technik und Art | Engine-Bestätigung, Plattformen, UI, Grafik, Audio |

## 14. Nächste Designschritte (Vorschlag)

1. Den grundlegenden Gewinn- und Kapitalfluss definieren.
2. Ein erstes eigenständiges Spielbrett und die Regeln für Feldbewegung und Grundstücksausbau entwerfen.
3. Einen kleinen, testbaren Satz an Lizenzen, Consumables, Würfeln und Perks konzipieren.
4. Die Boss-Gewinnziele und Multiplikatoren anhand von Test-Runs balancieren.
5. Die restlichen Bretter, Figuren, Würfel und langfristigen Freischaltungen ausarbeiten.

## Änderungsverlauf

- **0.1** — Erste konsolidierte Fassung: Run-Loop, Ante 7, Endless, Grundstücke, variable Infrastruktur, Wirtschaft, Lizenz- und Consumable-Slots, 25 Start- und Freischaltinhalte, Sieges-Freischaltungen, stadtbasierte Schwierigkeiten, Achievements und Katalog.

## 15. Freigabe Phase 2 vom 30.12.2026

Ereignisfelder und optionale Mystery-Versteigerungen ergänzen den Markt.
Die Umsetzung markiert je Brett die Anlagen 5 und 15 zusätzlich mit einem
Fragezeichen. Bei Landung wird eine von sechs Stadtkarten aufgelöst.
Der jüngste Verkehrseffekt gilt bis Rundenende, im Markt ab der nächsten
Runde. Ein Markttag auf dem Brett gewährt den Rabatt beim nächsten Einkauf
im folgenden Shop. Die Historie bleibt im Spielstand erhalten.

Als erste Balancewerte haben 42 % der Märkte ein Los. Drei lokale Bieter
arbeiten mit vorab bestimmten Grenzen nach Ante, Kategorie und sichtbarer
Seltenheit. Nur der Sieger zahlt. Esc nach dem ersten Gebot ist ein Pass.
Keine Neuauslosung beim Neuziehen. Für volle Inventare entfällt die
betroffene Kategorie. Ereignisse belegen keinen Platz.

## 16. Phase 3 · Erträge und Balance

Die Abrechnung zeigt Buchungen und erklärende Rechenschritte getrennt.
[I] blättert durch die letzte Abrechnung auf dem Brett. Sie ist flüchtig
und hat keinen Einfluss auf Spielstände oder Würfe.

Doppeltakt erreicht ohne Wegkorrektur nur gerade Ziele. Bei +1 im Boss
verfehlt er die zuvor aufgebauten geraden Straßen fast durchgehend.
Daher geben diese bei Überfahrt 12 % pro Stufe. Der erste gerade eigene
Treffer erhält 20 je Stufe. Durchmarsch belohnt den aufwendigeren Erwerb
ungerader Straßen mit 35 %. Bei der Gussform senkt der Umbau von 6 und 5
auf 1 und 2 die durchschnittliche Zugweite von 3,5 auf 2,17. Nur bei
Nutzung der zweiten Änderung gelten deshalb 75 % Landemiete.

Auktionsbudgets orientieren sich an rund 80 % der sichtbaren Preisgruppe
(Mediane G/U/S/L 85/115/160/235, Artikel 22). Unbekannte Lizenzen haben
einen gemeinsamen Ansatz. Ereignisse können Gebühren und vorübergehend
geringere Miete bringen. Ihr Ansatz bleibt deshalb bei 8 ohne Ante-Aufschlag.
Die sechs Ereigniseffekte bleiben unverändert.

Vergleich gegen e98329f mit unveränderter Katalogstrategie (5 Bretter,
Seeds 0–31 je Stadt und Würfel). Die Zahlen messen nur diese Strategie.

| Würfel | Leipzig | Hamburg | Sydney |
| --- | --- | --- | --- |
| Doppeltakt | 11 → 64 | 4 → 36 | 4 → 18 |
| Formwandler | 114 → 108 | 93 → 82 | 80 → 68 |

Die übrigen sechs Profile blieben gleich. Kontrollaufbau mit festen Zweien
und L65/L17/L11 in Runde 2 unverändert 1597, mit C02 statt L11 475 → 508.
Bei 500 Seeds und Einerschritten bis zum Zuschlag kosteten Artikel im
Mittel 20,5 → 19,0, Ereignisse 14,9 → 7,8 und Lizenzen 56,1 → 76,6.
