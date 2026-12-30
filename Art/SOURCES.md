# Hafenviertel

| Quelle | Verwendung | Rechte |
| --- | --- | --- |
| [Pixelarticons](https://github.com/halfmage/pixelarticons/tree/c9ecc2da61afde85dbe539025e3d931c6152ad75/svg) von Gerrit Halfmann | Menü und HUD, neun SVG-Dateien in Pixelarticons | [MIT](Pixelarticons/LICENSE) |
| [HackerNoon Pixel Icon Library](https://github.com/Hackernoon/pixel-icon-library/tree/5fe05c9c81a3eb43448e820b4521307102c248e7/icons/PNG/for-dark-mode/24px/regular) | Münzstapel aus coins.png für den Kontostand | [MIT](HackerNoon/LICENSE) |

Beide MIT-Lizenzen gestatten kommerzielle Nutzung, Änderung und Weitergabe. Beim Vertrieb die beiden Copyright- und Lizenztexte mitliefern. Das Spielprojekt kopiert sie ins Ausgabeverzeichnis.

Für icons.png wurden play, save, book-open, trophy, chart-line, sliders, power, circle-info und home mit CairoSVG auf 24 × 24 Pixel gerastert und mit coins.png aneinandergereiht. Der Atlas verwendet die Alphamasken mit eigenen Farben und Schatten.

Die fünf Panoramen verwenden wieder die Küsten aus Bays.png mit getrennten beweglichen Ebenen. Bays.png und die archivierte Market.png stammen aus der OpenAI-Bildgenerierung.

Die Freigabe vom 30.12.2026 (90931c31) liefert Art/native und die Berufsmuster aus colorful-preview.py. Die Figuren folgen der Reihenfolge in loadouts.json. Die vier Lizenzmotive stehen für L01 Schlüsselbund, L02 Quadratmeter, L16 Fernverkehr und L03 Nachbarschaftsvertrag. C01, C14, C24 und C30 verwenden Würfel, Fahrschein, Uhr und Münzen. Für weitere Lizenzkarten kombiniert paint.py die vorhandenen Einzelillustrationen mit Ausschnitten der Bezirke. Die ursprünglichen Icon-Packs liefern die Masken für die neu eingefärbten Bedienelemente.

Nach dem Atlasbau erstellt `python3 Art/matrix.py` die [Asset-Matrix](Matrix.csv). Koordinaten und Maße sind in Atlaspixeln angegeben. Die Schrift und der weiße Zeichenpunkt werden erst beim Start in die freie Zeile geschrieben.

Die Kamera bewegt pro Feld das Panorama um 2, Fähren um 7, Ufer um 15 und Poller um 82 Atlaspixel. Der Kai bewegt sich um 68 Atlaspixel. Die Animation endet nach 18 Taktzyklen.

[Visueller Vergleich](Review.jpg) – links Freigabe, rechts MonoGame-Galerie mit Testspielständen (Seed 77).

Phase 2 (30.12.2026) uses Leon's approved STONKO transfer package
9462101de8edf11de1906d439719baee4f6a12b7f0cd2b6ea0d256a9d3262ba8.
Art/native contains the four STONKO article prints and panorama-harbor-A.
Art/districts.py combines these with the existing catalog art.
Game/audio contains the original 34 WAV cues and unmodified Ogg loops
Börsenfieber (menu), Markt bei Nacht (run) and Nachtlinie (shop).

Phase 3 uses native-resolution drawings in prints.py and districts.py.
The four original article and four original license examples are preserved.
