# STONKO · Die Stadt spielt mit
Entwurf 01 · 29.12.2026 · Spielwerte zum Testen

Was wäre, wenn deine beste Straße genau die wäre, auf der du nie landest? Mit dem Doppeltakt erreichst du vom Start aus nur gerade Felder. Kauf per Fernkauf eine ungerade Straße, bau sie aus und kassiere bei jeder Vorbeifahrt. Mit der richtigen Lizenz wird aus dieser vermeintlichen Fehlplanung dein stärkster Zug.

## Spielregeln für den Entwurf
- Grundlage ist der spielbare Branch work. 20 Felder, Start auf 0, Bauplätze auf 5, 10 und 15, ein Würfel, 180 Startkapital, 5 pro gelaufenem Schritt. Start beendet die Runde und schluckt überschüssige Schritte. Zwei Vorrunden mit je einem Shop, dann ein Boss. Nur Einnahmen der Bossrunde zählen zum Ziel. Käufe kosten Kapital, Abzüge senken das Zielkonto nicht.
- Fünf verschiedene Lizenzen, drei Plätze für Einwegartikel, eine Figur und ein Würfel. Bestehende Shopartikel tragen ★. Alle Erweiterungen sind Vorschläge. Die IDs der ersten 48 Lizenzen und 28 Artikel knüpfen an MECHANICS.md an. Bei bisher offenen Regeln gilt hier die konkrete Variante.
- Kauf, Haus und Hotel kosten nacheinander den einfachen, doppelten und dreifachen Straßenpreis. Ihre Grundmieten sind ×1, ×2 und ×4. Bauen und Kaufen erfolgt nach der Landung. Eine neue Straße zahlt dabei noch keine Miete. Ein Hotel zählt als Stufe 2, ein Haus als Stufe 1.
- Miete = (Grundmiete der Stufe + feste Mietboni) × (1 + Summe der Prozentboni) × einzelne Faktoren. Jedes weitere eigene Grundstück im Bezirk gibt +10 %. Erst am Ende je Zahlung abrunden. +50 % und +50 % ergeben zusammen +100 %. ×1,5 und ×1,5 ergeben ×2,25.
- „+8 Miete“ gilt für diese Straße oder, bei Lizenzen ohne Einschränkung, für alle eigenen Straßen. „+8 Kasse“ ist eine eigene Zahlung. Rabatte, Rückerstattungen und Verkäufe zählen nie fürs Bossziel. Ein Rabatt senkt einen Preis höchstens auf 0.
- Überfahrt meint ein übersprungenes Feld, ohne Ziel und Ausgangsfeld. Anteile derselben Überfahrt addieren sich vor der Rundung, auch über 100 %. Passivzahlungen, Fernzahlungen und Echos sind keine Landungen. Ein Echo wiederholt den angegebenen Anteil einer fertigen Zahlung ohne neue Effekte. Mehrere Echos beziehen sich jeweils aufs Original.
- Reihenfolge je Zug: Wurf ändern → Weg festlegen → Schrittgeld → Überfahrten in Wegreihenfolge → Landung → Kauf und Bau → gegebenenfalls Schlusszahlungen und Bossprüfung. „Nächste Miete“ meint die nächste echte eigene Straßenlandung. Einmalboni verfallen am Rundenende, sofern nichts anderes angegeben ist.
- Ein Wurf ist der endgültige Augenwert vor Wegkorrekturen. Niedrig bedeutet 1–3, hoch 4–6. Die Startlinie kürzt nur den Weg. Pro Wurf höchstens ein Würfelartikel. Bei mehreren Echos zuerst Lizenzen von links nach rechts, dann Straßeneffekte auswerten. Markierungen setzt du vor dem ersten Wurf der Runde. Nachbarn sind die direkt angrenzenden Brettfelder. Ein Bezirk ist komplett, wenn dir alle seine Straßen auf dem Brett gehören.
- Zähler starten bei 0. Dauerhafte Lizenzwerte gehen beim Ablegen verloren. Kopien lesen den aktuellen Wert und sammeln keine eigenen Ladungen. Für Zufall gilt der Run-Seed. Effekte einer Quelle können sich nie selbst auslösen. Bei Gleichstand entscheidest du.

## Lizenzen
G = gewöhnlich, U = ungewöhnlich, S = selten, L = legendär. Preis in Stadtgeld. Die letzten zehn sind bewusst außergewöhnliche Kombinationen. Ein Name in der letzten Spalte ist ein möglicher Partner.

### Bestand und Bau
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L01 | Schlüsselbund | G 85 | Viele kleine Schlüssel. +2 Miete pro eigener Straße. | Makler |
| L02 | Quadratmeter | G 90 | Jede Etage zählt. +16 Miete je Stufe der zahlenden Straße. | Architektin |
| L03 | Nachbarschaftsvertrag | G 80 | Gemeinsamer Innenhof. +15 Miete je direkt benachbarter eigener Straße. | Lindenbogen |
| L04 | Kettenbesitz | S 170 | Häuserzeile. Jede Straße in einer lückenlosen eigenen Reihe erhält ×1,3 je weiterer Straße der Reihe, höchstens vier Faktoren. | Baulücke |
| L05 | Bezirkslizenz | U 125 | Das Viertel gehört dir. Komplette Bezirke zahlen ×1,8 Miete. | Fernkauf |
| L06 | Baustellenpass | G 75 | Frühbucher. Erster Bau jeder Runde kostet 30 weniger. | Schnellbau |
| L07 | Architektenkammer | U 105 | Richtfest. Erster Bau pro Runde bringt 45 Kasse nach Zahlung. | Baugutschein |
| L08 | Renovierungsrecht | U 105 | Stammkundschaft. Ab der zweiten Landung derselben Runde zahlt diese Straße ×3 Miete. | Umkehrschein |
| L09 | Denkmalschutz | U 110 | Die Fassade bleibt. Unbebaute Straßen zahlen ×2,4 Miete. | Saniererin |
| L10 | Hochbaugenehmigung | U 135 | Blick über die Stadt. Hotels zahlen ×1,75 Miete. | Turmplatz |
| L11 | Mischnutzung | G 95 | Bunter Bestand. +12 % Miete pro vertretenem eigenem Bezirk. | Verwalter |
| L12 | Spezialist | U 115 | Lokalkenntnis. Markiere einen Bezirk für +100 % Miete. | Bezirksfest |


### Wurf und Strecke
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L13 | Schrittzähler | G 80 | Jede dritte eigene Straßenüberfahrt pro Runde zahlt 30 Kasse. | Express |
| L14 | Abkürzungsausweis | G 90 | Einmal pro Runde nach einer 3 oder 4 den Weg um 1 verlängern oder kürzen. | Präzisionspass |
| L15 | Niedriggang | G 90 | Schaufensterbummel. Bei niedrigem Wurf +60 % Landemiete. | Kurzstrecke |
| L16 | Fernverkehr | G 85 | Auf der Überholspur. Bei hohem Wurf +30 Kasse je überquerter eigener Anlage. | Express |
| L17 | Gleichlauf | U 120 | Zweimal dieselbe Zahl in Folge gibt 40 Kasse und ×1,5 auf die nächste Miete. Eine Verstärkung speicherbar. | Doppeltakt |
| L18 | Gegengewicht | S 155 | Jeder Wechsel hoch ↔ niedrig erhöht den Landemietfaktor der Runde um 0,4 ab ×1. Gleiche Hälfte setzt ihn zurück. | Kontrast |
| L19 | Präzisionspass | U 115 | Punktlandung. Markiere eine eigene Straße. Die erste Landung dort zahlt ×3. | Würfelsiegel |
| L20 | Routenbuch | G 85 | Stadtführung. Erste Landung je Bezirk und Runde bringt 15 Kasse, auch auf freien Straßen. | Seitenschritt |


### Infrastruktur
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L21 | Verkehrsverbund | U 110 | Je verschiedener eigener Anlagenart +20 % Miete. | Logistikzentrum |
| L22 | Gleisanschluss | G 85 | An beiden Seiten eines eigenen Bahnhofs +35 Miete. | Lokführerin |
| L23 | Frachtbrief | G 90 | Je eigenem Hafen und überquerter eigener Gewerbestraße +12 Kasse. | Kranweg |
| L24 | Luftfracht | U 115 | Mit Flughafen zahlt die erste eigene Landung nach einer 5 oder 6 je Runde ×2,5 Miete. | Pilotin |
| L25 | Netzbetreiber | G 100 | Netzgebühr. Zum Start jeder Runde +18 Kasse je eigener Anlage. | Hafenstadt |
| L26 | Nachtbetrieb | U 120 | Nachtschicht. Am Ende 50 % Echo auf die Summe der direkten Anlagenboni dieser Runde. | Flughafen |
| L27 | Mautrecht | G 85 | Schranke. Jede überquerte eigene Anlage bringt 25 Kasse. | Fernverkehr |
| L28 | Logistikzentrum | S 180 | Mit allen drei Anlagentypen zahlen sämtliche Straßen bei Überfahrt 50 % ihrer Miete, sofern sie dir gehören. | Verkehrsverbund |


### Geld und Risiko
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L29 | Sparbrief | G 95 | Am Rundenende 10 % des Guthabens als Kasse, maximal 60. | Buchhalterin |
| L30 | Startkapital | G 80 | Starthilfe. Zu Rundenbeginn +28 Kasse. | Notreserve |
| L31 | Rücklage | G 65 | Halbiert den ersten Gebührenabzug pro Runde und zahlt den gesparten Betrag als Kasse. | Überziehung |
| L32 | Expansionsförderung | G 80 | Die erste Straße jeder Runde kostet 24 weniger. | Gründer |
| L33 | Reinvestition | U 120 | Pro 50 tatsächlich für Bau ausgegebenem Geld +20 % Miete bis Ende der folgenden Runde. Restbeträge verfallen am Rundenende. | Schnellbau |
| L34 | Wachstumskapital | S 160 | Jeder besiegte Boss erhöht den eigenen Mietfaktor dauerhaft um 0,25 ab ×1. | Langzeitvertrag |
| L35 | Wagniskapital | U 125 | Eine markierte eigene Straße zahlt ×3 Miete, alle anderen ×0,75. | Funkschalter |
| L36 | Liquidator | U 100 | Erste im Shop abgelegte, bezahlte Lizenz bringt 50 % ihres Kaufpreises zurück. Nächste Runde +25 Miete. | Resteverkauf |
| L37 | Reservestrategie | G 90 | Unter 60 Guthaben direkt vor der Zahlung gilt ×2 auf Landemieten. | Schlussverkauf |
| L38 | Erfolgsprämie | U 110 | Ab 50 % des Bossziels erhält die nächste Miete einmal ×2,5. | Prämie |


### Inventar und Reihenfolge
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L39 | Großhandel | G 70 | Der erste Artikel jedes Shops kostet 20 weniger. | Händlerin |
| L40 | Wiederverwertung | G 85 | Jeder manuell verbrauchte Artikel bringt 18 Kasse, auch im Shop. | Durchlaufposten |
| L41 | Restposten | U 110 | Je leerem Artikelplatz +25 % Miete. | Wiederverwertung |
| L42 | Minimalismus | U 125 | Pro leerem Lizenzplatz +20 Miete. | Patentlücke |
| L43 | Qualitätskontrolle | G 70 | Erste Lizenzveredelung je Ante kostet 40 weniger. | Tüftler |
| L44 | Patentpool | U 120 | Pro verschiedener Seltenheit unter deinen Lizenzen +20 % Miete. | Fonds |
| L45 | Dominoeffekt | S 165 | Nach Überfahrtsmiete und Landemiete im selben Zug erhält die nächste Miete ×2. Maximal eine Ladung. | Wegerecht |
| L46 | Gegenspiel | U 95 | Beim ersten vom Boss blockierten Effekt +75 Kasse. Ohne Blockade am Bossende +25 Kasse. | Schlussauktion |
| L47 | Schlussauktion | U 130 | Am Ende 80 % Echo der letzten Landemiete der Runde. | Turmplatz |
| L48 | Zwillingsbetrieb | S 160 | Die erste Landemiete im markierten Bezirk erhält ein 100 % Echo. | Bezirkslizenz |


### Grundausstattung und Ausbau
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L49 | Dividende ★ | G 80 | Schrittrendite. +1 Kasse je gelaufenem Schritt. | Flughafen |
| L50 | Wegerecht ★ | U 115 | Beim Überqueren jeder eigenen Straße kassierst du 25 % ihrer Miete. | Express |
| L51 | Makler ★ | G 95 | Provision. +12 Miete. | Denkmalschutz |
| L52 | Fonds ★ | U 145 | Breit gestreut. +50 % Miete. | Makler |
| L53 | Pacht ★ | S 155 | Zum Rundenende 6 % jeder eigenen Straßenmiete kassieren. | Wagniskapital |
| L54 | Ausbau ★ | G 90 | Aufgewertet. +14 Miete pro Gebäudestufe der zahlenden Straße. | Quadratmeter |
| L55 | Baulücke | U 115 | Genau eine freie Straße zwischen eigenen Straßen verbindet die Reihe. Das Loch zählt nicht zur Länge. | Kettenbesitz |
| L56 | Schattenwurf | S 155 | Hotels geben den beiden direkten Nachbarstraßen je 40 % ihrer Grundmiete als festen Bonus. | Nachbarschaftsvertrag |
| L57 | Musterhaus | U 100 | Genau ein Haus im gesamten Besitz gibt diesem Haus ×3 Miete. Hotels zählen nicht als Haus. | Expressumbau |
| L58 | Erbpacht | S 165 | Jede komplette Runde ohne Bau erhöht unbebaute Mieten dauerhaft um +20 %. Ein Bau halbiert den gesammelten Bonus. | Denkmalschutz |


| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L59 | Rohbau | G 75 | Erstes Haus pro Runde zahlt sofort 50 % seiner neuen Miete als Fernzahlung. | Architektin |
| L60 | Staffelmiete | U 115 | Nach jeder Landung auf einer eigenen Straße erhält diese für den Rest des Antes +12 Miete. Stapelbar. | Kreisverkehr |


### Verkehrsplanung
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L61 | Blitzer | G 80 | Jede 6 bringt 35 Kasse, auch wenn der Weg am Start endet. | Express |
| L62 | Bummelbahn | U 115 | Jede 1 erhöht alle weiteren Landemieten dieser Runde um +25 %, inklusive dieser Landung. | Kurzfahrt |
| L63 | Fahrkartenknipser | G 80 | Bei jedem zweiten Wurf der Runde +18 Kasse. | Kurzstrecke |
| L64 | Umsteigerecht | U 105 | Nach Landung auf einer Anlage darfst du den nächsten Wurf durch eine 2 ersetzen. | Lokführerin |
| L65 | Gerade Linie | U 115 | Gerade Feldnummern zahlen bei Landung ×1,7 Miete. | Doppeltakt |
| L66 | Tote Winkel | S 155 | Ungerade eigene Straßen zahlen bei geradem Wurf 55 % Miete bei Überfahrt. | Doppeltakt |
| L67 | Falsche Ausfahrt | U 110 | Verfehlst du die markierte Straße vorwärts um genau 1, kassierst du 90 % ihrer Miete als Fernzahlung. | Präzisionspass |
| L68 | Kilometerstein | G 90 | Jeder fünfte tatsächlich gelaufene Schritt bringt 12 Kasse. Zähler je Runde. | Umkehrschein |
| L69 | Rote Welle | S 160 | Drei niedrige Würfe in Folge geben der dritten Landung ×3 Miete. Danach Serie löschen. | Niedriggang |
| L70 | Reisefieber | U 120 | Für jedes bisher ungewürfelte Ergebnis dieser Runde +10 Kasse und für diesen Zug +20 % Miete. | Formwandler |


### Handel und Verbrauch
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L71 | Durchlaufposten | U 125 | Pro genutztem Artikel +25 % Miete bis Rundenende. | Großhandel |
| L72 | Lagerhalle | G 90 | Je belegtem Artikelplatz +10 Miete. | Händlerin |
| L73 | Pfandautomat | G 80 | Erster verbrauchter Artikel je Runde erstattet seinen tatsächlichen Kaufpreis bis 35. | Wiederverwertung |
| L74 | Schlussverkauf | U 100 | Beim Verlassen eines Shops mit unter 40 Guthaben erhältst du eine kostenlose Kurzfahrt bei freiem Platz. | Reservestrategie |
| L75 | Kassensturz | U 120 | Nach genau drei manuellen Artikeln in einer Runde 100 % Echo der letzten bisherigen Landemiete. Einmal pro Runde. | Lagerhalle |
| L76 | Kleingeld | G 75 | Beim Rundenstart wird die Einerstelle des Guthabens als fester Mietbonus für diese Runde verdoppelt. | Sparbrief |
| L77 | Treuepunkte | U 100 | Jeder dritte bezahlte Artikel seit Erwerb erhöht die Miete dauerhaft um 8. | Großhandel |
| L78 | Überziehung | S 145 | Vor der ersten eigenen Landung je Runde optional 30 Gebühr für ×2,5 auf diese Landemiete. Nur bei Deckung. | Rücklage |
| L79 | Resteverkauf | G 75 | Je beim Shopausgang unverkauftem Artikel +8 Kasse am nächsten Rundenstart, maximal 32. | Kataloganfrage |
| L80 | Langzeitvertrag | S 155 | Je vollständig mit dieser Lizenz gespieltem Ante +12 Miete dauerhaft. | Wachstumskapital |


### Umbauten und Echos
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L81 | Dachgarten | U 110 | Jeder eigene Bezirk mit Hotel gibt allen eigenen Häusern +18 Miete. | Musterhaus |
| L82 | Zweitwohnsitz | U 105 | Bei genau zwei eigenen Straßen im Bezirk löst die erste Landung dort je Runde 60 % Fernmiete der anderen aus. | Grundstückstausch |
| L83 | Stadtarchiv | S 170 | Speichert die höchste Landemiete der letzten Vorrunde. Beim ersten Hotelbesuch der Bossrunde 40 % Echo davon. | Hochbaugenehmigung |
| L84 | Feierabend | G 90 | Ohne eigene Landung am Rundenende +65 Kasse. | Express |
| L85 | Nachlauf | U 115 | Die erste bezahlte Überfahrtsmiete pro Runde gibt ihren Betrag als festen Bonus auf die nächste Miete. | Tote Winkel |
| L86 | Schallwand | S 175 | Das erste Echo jeder Runde zahlt den doppelten Echobetrag. | Zwillingsbetrieb |
| L87 | Grundbuch | U 115 | Jede zum ersten Mal in diesem Run betretene eigene Straße bekommt ab dann dauerhaft +12 Miete, solange diese Lizenz bleibt. | Routenbuch |
| L88 | Baugerüst | G 85 | Jedes Haus zahlt bei Überfahrt 25 % Miete. Hotels verlieren den Effekt. | Wegerecht |
| L89 | Patentlücke | S 150 | Mit maximal drei Lizenzen erhält die erste Landemiete je Runde ein 125 % Echo. | Minimalismus |
| L90 | Nachtmarkt | U 125 | Jeder direkt vor Start verbliebene Artikel zahlt 15 Kasse und +10 % auf die nächsten Mieten für eine Runde. | Lagerhalle |


### Seltene Regeländerungen
| ID | Name | Rang und Preis | Effekt | Partner |
|---|---|---|---|---|
| L91 | Durchschrift | S 180 | Kopiert den festen Mietbonus der Lizenz rechts daneben ein zweites Mal. Nur direkte Zahlenboni auf Miete sind gültig. | Minimalismus |
| L92 | Kreisverkehr | S 170 | Einmal je Runde darfst du nach der Landung 2 Felder zurückspringen. Nur das neue Ziel löst aus. Start darf nicht erreicht werden. | Renovierungsrecht |
| L93 | Wechselkurs | S 160 | Jeder volle Zehner Schrittgeld im Zug gibt +10 % Miete für diesen Zug, maximal +100 %. | Flughafen |
| L94 | Stille Teilhaber | S 165 | Pro unbebauter eigener Straße +12 % Hotelmiete. Pro Hotel +12 % unbebaute Miete. | Denkmalschutz |
| L95 | Buchungsfehler | S 175 | Beim ersten exakt dreistelligen Mietbetrag je Runde werden die Ziffern absteigend sortiert. Die Differenz gibt es als Kasse. | Makler |
| L96 | Bebauungsplan | L 225 | Vor Rundenstart darfst du zwei eigene Straßen samt Gebäuden und Effekten für die Runde die Plätze tauschen lassen. | Doppeltakt |
| L97 | Geisterstadt | L 235 | Eigene Straßen zahlen bei Überfahrt 100 % Miete. Direkte Landemieten entfallen, Käufe und Bau bleiben möglich. | Express |
| L98 | Mietspiegelkabinett | L 240 | Bei der ersten eigenen Landung je Runde zahlen alle anderen eigenen Straßen dieses Bezirks je 80 % Fernmiete. | Bezirkslizenz |
| L99 | Nulltarif | L 220 | Du verzichtest auf Schrittgeld. Jeder tatsächlich gelaufene Schritt erhöht den Landemietfaktor der Runde um 0,12 ab ×1. | Umkehrschein |
| L100 | Letzte Instanz | L 250 | Vor der Bossprüfung darfst du eine andere Lizenz abgeben. Dafür erhältst du ein 100 % Echo deiner höchsten Landemiete dieser Runde. | Wagniskapital |


## Consumables
Einwegartikel. Die Zahl ist der Shoppreis. Wurfartikel werden vor der Bewegung eingesetzt. „Investition“ meint die Bauphase nach einer Landung. Ein Artikel darf nur bei gültigem Ziel verwendet werden.

### Eingriffe unterwegs
| ID | Name | Preis und Zeitpunkt | Einsatz | Partner |
|---|---|---|---|---|
| C01 | Würfelkorrektur | 12 · Wurf | Noch einmal würfeln. Das neue Ergebnis gilt. | Gegengewicht |
| C02 | Plus eins ★ | 10 · Wurf | Einen Schritt weiter gehen. Die Augenzahl bleibt gleich. | Doppeltakt |
| C03 | Minus eins | 10 · Wurf | Einen Schritt früher stoppen. Mindestens einen Schritt gehen. | Präzisionspass |
| C04 | Umkehrschein | 25 · Wurf | Den Wurf rückwärts laufen. Nur erlaubt, wenn der Weg vor Feld 0 endet. Überfahrten zählen normal. | Renovierungsrecht |
| C05 | Magnet | 28 · Wurf | Stoppe auf der ersten eigenen Straße deines Wegs. | Wagniskapital |
| C06 | Würfelsiegel | 32 · Vor Wurf | Wähle eine vorhandene Seite als Wurf. | Auftragswürfel |
| C07 | Sprint | 18 · Nach Landung | Vor dem nächsten Wurf genau 2 Schritte mit eigener Landung gehen. Kein neuer Augenwert. | Gleisanschluss |
| C08 | Ausweichroute | 15 · Wurf | Überspringe das geplante Ziel und lande ein Feld weiter. Am alten Ziel entfallen sämtliche Effekte. | Falsche Ausfahrt |


### Immobilien und Anlagen
| ID | Name | Preis und Zeitpunkt | Einsatz | Partner |
|---|---|---|---|---|
| C09 | Baugutschein | 20 · Investition | Spare 55 beim nächsten Bau dieser Phase. | Architektenkammer |
| C10 | Expressumbau | 30 · Investition | Kaufe eine Stufe auf einer beliebigen eigenen Straße zum normalen Preis. | Hochbaugenehmigung |
| C11 | Mietspiegel | 20 · Vor Wurf | Eine gewählte eigene Straße gibt bei der nächsten Landung +60 Miete. | Präzisionspass |
| C12 | Werbeplakat | 22 · Vor Wurf | Eine eigene Straße bekommt bis Rundenende +80 % Miete. | Wegerecht |
| C13 | Bezirksfest | 35 · Rundenstart | Ein Bezirk zahlt diese Runde ×1,6 Miete. | Spezialist |
| C14 | Durchfahrtschein | 22 · Vor Wurf | Eine eigene Straße zahlt diese Runde zusätzlich 75 % bei Überfahrt. | Tote Winkel |
| C15 | Funkschalter | 38 · Vor Wurf | Kassiere sofort 65 % der Miete einer eigenen Straße aus der Ferne. | Wagniskapital |
| C16 | Expressfracht | 25 · Vor Wurf | Verdopple die direkten Boni einer eigenen Anlage für diesen Zug. | Nachtbetrieb |
| C17 | Umbauauftrag | 30 · Investition | Tausche eine eigene Anlage dauerhaft gegen einen anderen Typ. Zahle nur einen positiven Preisunterschied. | Logistikzentrum |
| C18 | Grundstückstausch | 40 · Shop | Tausche die Positionen zweier eigener Straßen für den Rest des Runs. Bezirk und Ausbau reisen mit. | Kettenbesitz |


### Handel und Absicherung
| ID | Name | Preis und Zeitpunkt | Einsatz | Partner |
|---|---|---|---|---|
| C19 | Rabattmarke | 15 · Shop | Das nächste Lizenzangebot kostet beim Kauf 45 weniger. | Händlerin |
| C20 | Kataloganfrage | 12 · Shop | Zeige zwei weitere Angebote deiner Wahlkategorie für diesen Shop. | Patentpool |
| C21 | Rückruf | 20 · Shop | Veredle eine zulässige Lizenz für 45 weniger. | Tüftler |
| C22 | Notreserve | 12 · Vor Wurf | Bei weniger als 50 Guthaben sofort 40 Kasse. | Reservestrategie |
| C23 | Versicherung | 10 · Vor Wurf | Die nächste Gebühr bis Rundenende sinkt um bis zu 60. | Überziehung |
| C24 | Aufschub | 8 · Vor Zahlung | Verschiebe eine Gebühr bis zum Rundenende. Der Betrag bleibt geschuldet. | Sparbrief |
| C25 | Verstärker | 35 · Vor Wurf | Die nächste Landemiete erhält ×2. | Zwillingsbetrieb |
| C26 | Zwischenspeicher | 35 · Vorrunde | Speichere 35 % der nächsten Landemiete. Beim Start des nächsten Bosses als Kasse auszahlen. Nur ein Speicher aktiv. | Stadtarchiv |
| C27 | Genehmigung | 18 · Investition | Kaufe auf Wunsch eine direkt benachbarte freie Straße zum Listenpreis. | Nachbarschaftsvertrag |
| C28 | Auftragskarte | 12 · Rundenstart | Lande in drei verschiedenen Bezirken. Beim dritten Treffer +75 Kasse. | Routenbuch |


### Spezialwerkzeug
| ID | Name | Preis und Zeitpunkt | Einsatz | Partner |
|---|---|---|---|---|
| C29 | Kurzfahrt ★ | 15 · Vor Wurf | Setzt den Wurf auf 1, auch ohne passende Seite. | Bummelbahn |
| C30 | Prämie ★ | 35 · Vor Wurf | Sofort 50 Kasse. Auch im Boss einsetzbar. | Erfolgsprämie |
| C31 | Fernkauf | 28 · Investition | Kaufe eine beliebige freie Straße zum Listenpreis. | Tote Winkel |
| C32 | Schnellbau | 25 · Investition | Auf der aktuellen Straße kosten alle weiteren Bauten dieser Phase 25 % weniger. | Architektin |
| C33 | Stimmgabel | 25 · Vor Wurf | Übernimm den letzten Augenwert dieser Runde als neuen Wurf. | Gleichlauf |
| C34 | Radiergummi | 15 · Vor Wurf | Entferne einen Augenwert bis Rundenende aus dem Würfelpool. Mindestens eine Seite muss übrig bleiben. | Kontrast |
| C35 | Pausentaste | 30 · Nach Landung | Wiederhole 75 % der aktuellen Landemiete als Echo. | Schallwand |
| C36 | Wechselstube | 10 · Shop | Tausche einen anderen Artikel gegen einen von drei zufälligen Artikeln. Der neue hat Kaufwert 0. | Lagerhalle |
| C37 | Kreidepfeil | 18 · Vor Wurf | Markiere eine eigene Straße neu. Alle auf dieselbe alte Straße gesetzten eigenen Zielmarken wandern mit. | Wagniskapital |
| C38 | Leerstand | 30 · Investition | Entferne eine Gebäudestufe auf einer eigenen Straße. Erhalte 60 % der tatsächlich bezahlten Stufenkosten zurück. | Denkmalschutz |
| C39 | Nachtbus | 35 · Vor Wurf | Alle eigenen Anlagen des nächsten Wegs zählen als überquert, auch auf dem Zielfeld. Dort entfällt die Anlagenlandung. | Mautrecht |
| C40 | Doppelboden | 40 · Vor Wurf | Der nächste manuell eingesetzte Artikel dieser Runde bleibt einmal erhalten. Ausgenommen Doppelboden und Shopartikel. | Verstärker |


## Figuren
Wähle eine Figur vor dem Run. Jeder Perk funktioniert ohne eine bestimmte Lizenz. Die letzte Spalte schlägt einen Einstieg vor.

| ID | Name | Optik | Perk | Einstieg |
|---|---|---|---|---|
| F01 | Gründer | Aktentasche | Eröffnungsangebot. Die erste Straße des Runs ist kostenlos. | Standard + Schlüsselbund |
| F02 | Architektin | Planrolle | Fertighaus. Der erste Bau je Ante kostet die Hälfte. | Kurzstrecke + Reinvestition |
| F03 | Kurier | Fahrradtasche | Hauslieferung. Markiere bis zu zwei eigene Straßen für 40 % Überfahrtsmiete. | Express + Wegerecht |
| F04 | Händlerin | Kassenbuch | Hinterzimmer. Einmal pro Shop ein Angebot kostenlos gegen eines derselben Art austauschen. Der erste Artikel kostet 10 weniger. | Standard + Treuepunkte |
| F05 | Verwalter | Schlüsselring | Mietermix. Bei der ersten eigenen Landung je Bezirk und Runde +10 Kasse pro eigenem Bezirk. | Seitenschritt + Mischnutzung |
| F06 | Lokführerin | Dienstmütze | Sonderhalt. Einmal pro Runde auf einem Bauplatz des Wegs anhalten. Auf einem eigenen Bahnhof zusätzlich 30 Kasse. | Express + Gleisanschluss |
| F07 | Hafenmeister | Anker am Revers | Zollfrei. Erster Hafen kostet 40 weniger. Jede eigene Straßenüberfahrt zahlt zusätzlich 5 % je Hafen. | Express + Frachtbrief |
| F08 | Pilotin | Fliegerbrille | Reiseflughöhe. Bei 5 oder 6 pro tatsächlichem Schritt +3 Kasse, mit Flughafen +6 statt +3. | Kontrast + Luftfracht |
| F09 | Tüftler | Werkzeugkoffer | Prototyp. Die erste Veredelung des Runs ist gratis. Einmal pro Ante eine Würfelseite für die nächste Runde um ±1 ändern, innerhalb 1–6. | Formwandler + Gleichlauf |
| F10 | Buchhalterin | Rechenmaschine | Zinsstaffel. Pro volle 50 Startguthaben zu Rundenbeginn +6 Miete für diese Runde, maximal +36. | Standard + Sparbrief |
| F11 | Freigeist | Rollschuhe | Bordsteinkante. Einmal je Runde nach dem Wurf ±1 Schritt, mindestens 1. | Doppeltakt + Präzisionspass |
| F12 | Saniererin | Farbrolle | Altbauliebe. Unbebaute Straßen erhalten +14 Miete. Beim ersten Hausbau je Straße 25 Kasse. | Kurzstrecke + Denkmalschutz |


## Würfel
Sechs gleich wahrscheinliche Seiten. Nach Boss 2 wählst du kostenlos A oder B für den restlichen Run. Jede Wahl verändert die Strategie. Alle Angaben „einmal“ gelten pro Runde. Das arithmetische Mittel beschreibt die unveränderten Seiten.

| ID | Name | Seiten | Profil | Upgrades |
|---|---|---|---|---|
| W01 | Standard | 1 2 3 4 5 6 | Ø 3,5 · Freie Fahrt ohne Sonderregel. | A Tempomat – einmal eine 3 wählen. / B Trinkgeld – jedes erstmals gewürfelte Ergebnis der Runde gibt 8 Kasse. |
| W02 | Kurzstrecke | 1 1 2 2 3 3 | Ø 2 · Viele Kaufchancen. Landemieten ×0,75 als Ausgleich. | A Hausbesuch – bei Häusern entfällt der Abschlag. / B Bremsprobe – nach einer 3 einmal eine zusätzliche Landung 1 Feld voraus. |
| W03 | Express | 4 4 5 5 6 6 | Ø 5 · Lange Wege. +10 Prozentpunkte auf schon bezahlte Überfahrtsanteile. | A Schnellzug – einmal eine 6 wählen. / B Panoramafenster – erste eigene Überfahrt der Runde zahlt 50 Prozentpunkte extra. |
| W04 | Kontrast | 1 1 2 5 6 6 | Ø 3,5 · Bei Wechsel zwischen niedrig und hoch +10 Kasse. | A Pendel – einmal den Wurf auf 7 minus Augenwert drehen. / B Spitze – nach 1 direkt gefolgt von 6 oder umgekehrt +40 Kasse. |
| W05 | Doppeltakt | 2 2 4 4 6 6 | Ø 4 · Gerade Ziele. Gerade eigene Straßen je Stufe +20 bei erster gerader Landung pro Runde und 12 % bei Überfahrt. | A Spurwechsel – einmal einen Schritt kürzer ziehen. / B Durchmarsch – ungerade eigene Straßen zahlen 35 % bei Überfahrt. |
| W06 | Seitenschritt | 1 1 3 3 5 5 | Ø 3 · Wechselt bei jedem normalen Zug die Feldparität. | A Zickzack – jede zweite eigene Landung der Runde ×1,5. / B Seitentür – einmal beim Kauf die direkte Nachbarstraße stattdessen kaufen. |
| W07 | Formwandler | 1 2 3 4 5 6 | Ø 3,5 vor Umbau · Vor jeder Runde eine Seite vorübergehend durch eine andere vorhandene Zahl ersetzen. | A Gussform – eine zweite Seite ändern, dann 75 % Landemiete. / B Ausschuss – einmal eine doppelt vorhandene Zahl neu würfeln. |
| W08 | Auftragswürfel | 1 2 3 4 5 6 | Ø 3,5 · Vor Rundenstart eine Zahl ansagen. Erster Treffer bringt 35 Kasse. | A Großauftrag – stattdessen ×2,5 auf die nächste Miete inklusive Trefferzug. / B Abonnement – jeder Treffer bringt 25 Kasse. |


## Straßen
Jedes Brett verwendet vier komplette Viererbezirke aus zwölf Bezirken. Jede Straße besitzt einen eigenen Effekt, der ab Kauf gilt. Bezirkspreis und Miete stehen in der zweiten Spalte. Dazu kommt jeweils ein gemeinsamer Bonus für vier eigene Straßen im Bezirk. Gewerbe sind Handwerk, Markt, Industrie und Geschäft. Straßen mit „hier“ beziehen sich nur auf ihre eigene Zahlung. 

### Altstadt · Komplett gibt +10 Miete auf jede unbebaute Straße im Besitz
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S01 | Kupfergasse | 32 / 16 | Kleiner Laden. Beim Kauf 12 zurück. | Gründer |
| S02 | Marktsteg | 32 / 16 | Frühmarkt. Erste eigene Landung der Runde hier gibt 30 Kasse. | Kurzstrecke |
| S03 | Zunftweg | 32 / 16 | Alte Rechte. Hier unbebaut +18 Miete. | Denkmalschutz |
| S04 | Uhrengasse | 32 / 16 | Glockenschlag. Bei genau 3 Augen hier ×2,5 Landemiete. | Tempomat |


### Wohnviertel · Komplett zählt jede Straße hier als Nachbarin einer weiteren eigenen Straße für Geldboni
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S05 | Lindenbogen | 48 / 26 | Innenhof. +12 Miete hier je eigener Nachbarstraße. | Nachbarschaftsvertrag |
| S06 | Birkenallee | 48 / 26 | Reihenhaus. Das erste Haus auf jeder direkten Nachbarstraße kostet 25 weniger. | Baustellenpass |
| S07 | Morgenweg | 48 / 26 | Milchmann. Bei der ersten Überfahrt je Runde +15 Kasse. | Kurier |
| S08 | Kissenplatz | 48 / 26 | Gästezimmer. Bei Landung hier zahlt das nächste eigene Haus vorwärts 40 % Fernmiete. Dieses Feld auslassen. | Musterhaus |


### Handwerk · Komplett senkt alle Baupreise um 20
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S09 | Hammerweg | 48 / 26 | Eigenleistung. Das Haus hier kostet die Hälfte. | Architektin |
| S10 | Werkstattgasse | 48 / 26 | Werkbank. Jeder Bau hier gibt dieser Straße dauerhaft +10 Miete. | Ausbau |
| S11 | Meisterplatz | 48 / 26 | Gesellenstück. Ein eigenes Hotel anderswo verdoppelt die Hausmiete hier. | Dachgarten |
| S12 | Sägezeile | 48 / 26 | Verschnitt. Erster Bau irgendwo pro Runde gibt hier dauerhaft +3 Miete. | Reinvestition |


### Kreativbezirk · Komplett gibt im ersten Shop jedes Antes eine Gratiswahl aus drei Artikeln bei freiem Platz
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S13 | Atelierweg | 32 / 16 | Ausstellung. +15 Miete hier pro in dieser Runde verbrauchtem Artikel. | Durchlaufposten |
| S14 | Klanggasse | 32 / 16 | Soundcheck. Erste Landung hier je Runde mit 60 % Echo. | Schallwand |
| S15 | Lichtpassage | 32 / 16 | Leuchtreklame. Bei leerem Artikelinventar hier ×2,5 Miete. | Restposten |
| S16 | Druckerhof | 32 / 16 | Gutschein. Bei erster Landung hier je Runde kostet der nächste Shopartikel 15 weniger. Kein Stapeln. | Großhandel |


### Markt · Komplett gibt pro Shop eine zusätzliche Artikelauswahl
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S17 | Händlerbogen | 48 / 26 | Stammkunden. +4 Miete hier je bisher besuchtem Shop. | Langzeitvertrag |
| S18 | Münzplatz | 48 / 26 | Wechselgeld. Bei Landung hier die letzte Ziffer des Guthabens vor Miete ×5 als Kasse. | Kleingeld |
| S19 | Kontorstraße | 48 / 26 | Inventur. +12 Miete hier je belegtem Artikelplatz. | Lagerhalle |
| S20 | Basarweg | 48 / 26 | Räumungsverkauf. Nach einem Shop ohne Kauf hier ×3 Miete für die folgende Runde. | Resteverkauf |


### Industrie · Komplett zählt jede eigene Straße für Fracht als Gewerbe
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S21 | Schienenhof | 48 / 26 | Güterzug. +18 Miete hier je eigenem Bahnhof. | Lokführerin |
| S22 | Lagerbogen | 48 / 26 | Zwischenlager. Bei Überfahrt hier +8 Kasse je eigener Anlage. | Express |
| S23 | Kranweg | 48 / 26 | Container. Hier 15 % Überfahrtsmiete je eigenem Hafen. | Frachtbrief |
| S24 | Gießereiring | 48 / 26 | Schichtwechsel. Hier ×2 Landemiete, wenn dieser Zug eine Anlage überquert hat. | Fernverkehr |


### Ufer · Komplett gibt allen eigenen Straßen 10 % Überfahrtsmiete zusätzlich
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S25 | Ankerweg | 32 / 16 | Liegeplatz. Erster Hafen nach Kauf kostet 30 weniger. | Hafenmeister |
| S26 | Gezeitenallee | 32 / 16 | Flut. In jeder zweiten Runde des Runs hier ×2 Miete. | Stadtarchiv |
| S27 | Küstenbogen | 32 / 16 | Promenade. Hier immer 35 % Überfahrtsmiete. | Kurier |
| S28 | Fährstieg | 32 / 16 | Übersetzen. Bei Landung hier zahlt die nächste eigene Uferstraße vorwärts 50 % Fernmiete. Dieses Feld auslassen. | Zweitwohnsitz |


### Geschäft · Komplett gibt allen eigenen Hotels ×1,4 Miete
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S29 | Glasallee | 64 / 38 | Spiegelfassade. +8 Miete hier je anderer eigener Straße mit derselben Gebäudestufe. | Schlüsselbund |
| S30 | Börsenbogen | 64 / 38 | Bullenmarkt. Je volle 100 Guthaben vor Zahlung hier +15 % Miete, maximal +90 %. | Buchhalterin |
| S31 | Turmplatz | 64 / 38 | Penthouse. Hotel hier gibt bei Landung ein 50 % Echo. | Schallwand |
| S32 | Vorstandsweg | 64 / 38 | Chefetage. Ist dies dein einziges Hotel, hier ×2 Miete. | Wagniskapital |


### Nachtleben · Komplett gibt beim Rundenabschluss ein 25 % Echo der letzten Landemiete
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S33 | Neonhof | 48 / 26 | Eröffnung. Bei der ersten eigenen Landung der Runde hier ×2 Miete. | Präzisionspass |
| S34 | Samtgasse | 48 / 26 | Gästeliste. Mit genau fünf Lizenzen hier +30 Miete. | Patentpool |
| S35 | Bassplatz | 48 / 26 | Zugabe. Jedes Echo vor der Landung in dieser Runde gibt hier +35 Miete. | Klanggasse |
| S36 | Mondterrasse | 48 / 26 | Sperrstunde. War dies die letzte Landemiete vor Start, +60 Kasse am Ende. | Schlussauktion |


### Campus · Komplett erlaubt einmal je Runde einen kostenlosen Neuwurf
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S37 | Mensasteg | 32 / 16 | Studentenpreis. Unter 80 Guthaben hier +30 Miete. | Reservestrategie |
| S38 | Laborweg | 32 / 16 | Testlauf. Nach einem Neuwurf hier ×3 Landemiete im selben Zug. | Würfelkorrektur |
| S39 | Aulaplatz | 32 / 16 | Vorlesung. Bei Landung hier +8 Kasse je verschiedener bisheriger Augenzahl der Runde. | Reisefieber |
| S40 | Archivbogen | 32 / 16 | Semesterarbeit. Jeder Boss, den du mit dieser Straße besiegst, gibt ihr dauerhaft +10 Miete. | Wachstumskapital |


### Gartenstadt · Komplett verdoppelt den normalen Bezirksbonus von 10 % auf 20 % nur hier
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S41 | Moosweg | 32 / 16 | Wildwuchs. Pro unbebaut abgeschlossener Runde hier dauerhaft +2 Miete bis zum ersten Bau. | Erbpacht |
| S42 | Gewächshausweg | 32 / 16 | Anzucht. Bei einer 1 oder 2 hier +40 Landemiete. | Niedriggang |
| S43 | Rosenbogen | 32 / 16 | Rankhilfe. +10 Miete hier je Gebäudestufe auf beiden direkten Nachbarstraßen zusammen. | Schattenwurf |
| S44 | Laubensteg | 32 / 16 | Wochenende. Nur in Bossrunden hier ×2 Miete. | Bezirksfest |


### Messe · Komplett gibt bei jeder 6 zusätzlich 35 Kasse
| ID | Name | Kauf / Miete | Effekt | Partner |
|---|---|---|---|---|
| S45 | Terminalring | 64 / 38 | Ankunft. Hier +25 Miete pro eigenem Flughafen. | Pilotin |
| S46 | Pavillonweg | 64 / 38 | Publikum. Pro in diesem Zug überquerter eigener Straße hier +20 Landemiete. | Express |
| S47 | Kongressplatz | 64 / 38 | Delegation. Hier +25 % Miete pro verschiedener eigener Anlagenart. | Verkehrsverbund |
| S48 | Finaleallee | 64 / 38 | Messeschluss. Bei erster Überfahrt je Bossrunde hier 80 % Überfahrtsmiete zusätzlich. | Tote Winkel |


## Bretter
Die vier Bezirke belegen in der genannten Reihenfolge die Blöcke 1–4, 6–9, 11–14 und 16–19. Innerhalb eines Blocks gilt die Reihenfolge im Straßenkatalog. Damit liegen stets acht Straßen gerade und acht ungerade. Die drei Bauplätze bleiben frei wählbar.

| ID | Name | Bezirke | Regel | Figur |
|---|---|---|---|---|
| B01 | Gründerviertel | Altstadt · Wohnviertel · Handwerk · Geschäft | Einfacher Einstieg. Der erste Shop bietet garantiert eine gewöhnliche Mietlizenz. | Gründer |
| B02 | Hafenstadt | Ufer · Industrie · Markt · Messe | Alle Anlagen kosten 15 weniger. Erste eigene Anlagenüberfahrt je Runde bringt 20 Kasse. | Hafenmeister |
| B03 | Kleinstadt | Gartenstadt · Campus · Altstadt · Wohnviertel | Kleine Grundstücke. Jeder komplettierte Bezirk gibt einmalig 60 Kasse. | Saniererin |
| B04 | Skyline | Kreativbezirk · Nachtleben · Geschäft · Messe | Hotels kosten 40 weniger. Unbebaute Straßen zahlen ab Ante 3 nur ×0,8 Miete. | Architektin |
| B05 | Metropolring | Campus · Industrie · Kreativbezirk · Nachtleben | Gerade Runden laufen von 19 nach 1, ungerade normal. Die erste eigene Überfahrt je Runde erhält zusätzlich 40 %. | Freigeist |


## Anlagen
Jeder Typ darf mehrfach gebaut werden. Die Werte bilden die Ausgangsbasis des Prototyps. Als Ausbauvorschlag lässt sich je Anlage einmal im Shop für 80 ein Zusatzperk kaufen. Er verändert die anderen Anlagen nicht.

| ID | Name | Preis | Grundeffekt | Ausbau |
|---|---|---|---|---|
| A01 | Bahnhof | 65 | +8 feste Miete auf jede eigene Straße. | Regionalhalt · Beide direkt benachbarten eigenen Straßen zahlen bei Überfahrt 30 % zusätzlich. |
| A02 | Hafen | 85 | +12 Prozentpunkte Überfahrtsmiete auf jede eigene Straße. | Freihafen · Erste überquerte eigene Gewerbestraße je Runde zahlt 50 Prozentpunkte extra. |
| A03 | Flughafen | 95 | +2 Schrittgeld je tatsächlich gelaufenem Schritt. | Direktflug · Bei 5 oder 6 erhält die nächste Miete +25 %. Maximal zwei Ladungen, gemeinsam verbraucht. |


## Wie man die Builds im Shop findet
- Je Shop vier Lizenzen und vier Artikel. Ein gezielter Platz bietet einen Partner zu deinem Besitz oder Würfel, sofern verfügbar. Zwei Lizenzplätze bleiben komplett zufällig. Der vierte zeigt ab Ante 2 eine andere mögliche Richtung. Bereits aktive Lizenzen aussortieren. Einmal pro Shop alle ungekauften Angebote für 20 neu ziehen.
- Freie Lizenzplätze im Angebot mit 55 % G, 30 % U, 13 % S und 2 % L auslosen. Legendäre ab Ante 3, vorher deren Gewicht auf U legen. Gegenstände mit unerfüllbaren Voraussetzungen auslassen. Kritische Werkzeuge wie Fernkauf ab dem ersten Shop zulassen.
- Einmal pro Shop darfst du statt eines neuen Lizenzkaufs eine gewöhnliche oder ungewöhnliche Lizenz mit festem Mietbonus für 70 veredeln. Der Bonus steigt um 8 je tatsächlich ausgelöster Zahlung, unabhängig von der Zahl seiner Stapel. Einmal pro Lizenz. Die Vorschau zeigt den neuen Wert.
- „Artikel“ bezeichnet nur Consumables. Außerhalb der Runden genutzte Artikel erhöhen keine Rundenzähler. „Dauerhaft“ endet spätestens mit dem Run. Bei doppeltem Verstärker stapeln die Faktoren. Ein Wurfeffekt ohne Augenwert löst keine hoch/niedrig-Boni aus. Beim Nachtbetrieb zählt nur der direkt zurechenbare Betrag vor weiteren Mietfaktoren, etwa 8 je voller Bahnhofsmiete oder anteilig bei Überfahrt. Einmalige Echos und Abschlusswerte bleiben bis nach der letzten Zahlung gespeichert.

## Zehn Builds für bis zu fünf Slots
Der erste genannte Gegenstand je Zeile ist ein guter Einstieg. Die übrigen Lizenzen sind Ausbauziele. Über die Suche findest du jede Karte samt Partnern.

| ID | Name | Start | Lizenzen | Spielweise |
|---|---|---|---|---|
| K01 | Geisterlinie | Kurier · Doppeltakt · Gründerviertel | Wegerecht + Tote Winkel + Nachlauf + Wagniskapital + Geisterstadt | Per Fernkauf auf Feld 13 einsteigen. Bis Geisterstadt zahlt Nachlauf auf geraden Zielen. Danach Nachlauf durch Fonds ersetzen. |
| K02 | Wolke 19 | Architektin · Standard · Skyline | Ausbau + Hochbaugenehmigung + Wagniskapital + Zwillingsbetrieb + Schallwand | Turmplatz ausbauen, markieren und mit Würfelsiegel treffen. Das erste Echo verdoppelt sich. Vorherige Echos vermeiden. |
| K03 | Betonfreie Zone | Saniererin · Kurzstrecke · Kleinstadt | Denkmalschutz + Erbpacht + Schlüsselbund + Mischnutzung + Pacht | Moosweg früh kaufen. Häuser vermeiden. Bei drohendem Fehlwurf mit Funkschalter kassieren. |
| K04 | Containerkönig | Hafenmeister · Express · Hafenstadt | Wegerecht + Frachtbrief + Verkehrsverbund + Logistikzentrum + Nachtbetrieb | Zuerst Hafen und Kranweg, dann die anderen Typen. Umbauauftrag korrigiert Doppelkäufe. |
| K05 | Wellenreiter | Pilotin · Kontrast · Hafenstadt | Niedriggang + Gegengewicht + Luftfracht + Wechselkurs + Blitzer | Zwischen 1 und 6 wechseln. Auf niedrigen Würfen kassieren und hohe Würfe für Terminalring aufsparen. |
| K06 | Kiosk um Mitternacht | Händlerin · Seitenschritt · Skyline | Großhandel + Wiederverwertung + Durchlaufposten + Restposten + Kassensturz | Erst eine Miete sichern, dann drei Artikel nutzen. Die leere Tasche verstärkt Lichtpassage. |
| K07 | Einzige Adresse | Freigeist · Auftragswürfel · Gründerviertel | Minimalismus + Patentlücke + Präzisionspass | Zwei Slots absichtlich frei lassen. Auftragszahl passend zur Zielstraße wählen. Erst später bei Bedarf auf fünf Slots wechseln. |
| K08 | Abrissparty | Architektin · Kurzstrecke · Gründerviertel | Baustellenpass + Architektenkammer + Reinvestition + Dachgarten + Musterhaus | Ein einziges Haus stehen lassen. Andere direkt zu Hotels ausbauen. Leerstand korrigiert eine falsche Stufe. |
| K09 | Linie 8 | Lokführerin · Express · Metropolring | Gleisanschluss + Mautrecht + Fernverkehr + Dominoeffekt + Zwillingsbetrieb | Vor dem Bahnhof kaufen, dahinter landen. Einen Hafen für die Überfahrt einplanen. Bei Richtungswechsel tauschen die beiden Straßen ihre Rollen. |
| K10 | Schlussgong | Buchhalterin · Formwandler · Skyline | Sparbrief + Fonds + Stadtarchiv + Schlussauktion + Letzte Instanz | In der zweiten Vorrunde hohe Miete speichern. Beim Boss ein Hotel treffen. Nur bei Bedarf Sparbrief für das letzte Echo opfern. |


## Drei Rechenproben
1. Vorbeifahrt auf Feld 13 im Gründerviertel. Meisterplatz als Hotel hat 26 × 4 = 104 Grundmiete. Ohne weitere Bezirksstraßen ergeben Wegerecht, Tote Winkel bei geradem Wurf und Kurier zusammen 25 + 55 + 40 = 120 %. Das sind 124 nach Abrundung. Mit Geisterstadt sind es 220 % und damit 228. Mit zusätzlichem Wagniskapital auf dem Feld werden daraus 686.
2. Turmplatz als einziges Grundstück mit Hotel. Ausbau gibt 28 auf 152. Hochbaugenehmigung und Wagniskapital machen daraus 180 × 1,75 × 3 = 945. Zwillingsbetrieb löst vor dem Straßenecho aus. Schallwand verdoppelt das erste Echo auf 1.890. Der Turmplatz ergänzt 472. Gesamt 3.307 aus einer Landung. Hier ist ein Sieg über das aktuelle Ziel 1.800 in einem Zug beabsichtigt, wenn alle Teile zusammenkommen.
3. Lichtpassage unbebaut mit drei verbrauchten Artikeln. Durchlaufposten und Restposten geben jeweils +75 %. Die Straße multipliziert mit 2,5. Aus 16 werden 16 × 2,5 × 2,5 = 100. Die 54 Kasse aus Wiederverwertung fallen separat an.

## Was zuerst ins Spiel sollte
- Erste Testauswahl aus 24 Lizenzen. L01–L06, L09–L10, L15, L18–L19, L21, L23, L35, L40–L41, L48–L54 und L66. Dazu die bereits vorhandenen Artikel und C03, C06, C10, C14, C15, C18, C31, C33, C35. Zuerst Gründerviertel und Hafenstadt testen.
- Für jeden Würfel dieselben Seeds benutzen. Pro Ante getrennt erfassen, wie häufig ein Ziel ganz verfehlt oder um mehr als das Dreifache übertroffen wird. Zusätzlich aufzeichnen, wie oft Spieler eine angebotene Lizenz nehmen und bis zum nächsten Boss behalten.
- Besonders prüfen, ob Kurzstrecke zu früh alle Straßen kauft, Geisterstadt ohne Vorbereitung gewinnt oder der Shop zu selten einen zweiten passenden Effekt anbietet. Erst den jeweiligen Kaufpreis, die Angebotsrate oder den Auslöser ändern. Die Bossziele für den Vergleich zunächst unverändert lassen.
