# Hafenviertel

| Quelle | Verwendung | Rechte |
| --- | --- | --- |
| [Pixelarticons](https://github.com/halfmage/pixelarticons/tree/c9ecc2da61afde85dbe539025e3d931c6152ad75/svg) von Gerrit Halfmann | Menü und HUD, neun SVG-Dateien in Pixelarticons | [MIT](Pixelarticons/LICENSE) |
| [HackerNoon Pixel Icon Library](https://github.com/Hackernoon/pixel-icon-library/tree/5fe05c9c81a3eb43448e820b4521307102c248e7/icons/PNG/for-dark-mode/24px/regular) | Münzstapel aus coins.png für den Kontostand | [MIT](HackerNoon/LICENSE) |

Beide MIT-Lizenzen gestatten kommerzielle Nutzung, Änderung und Weitergabe. Beim Vertrieb die beiden Copyright- und Lizenztexte mitliefern. Das Spielprojekt kopiert sie ins Ausgabeverzeichnis.

Für icons.png wurden play, save, book-open, trophy, chart-line, sliders, power, circle-info und home mit CairoSVG auf 24 × 24 Pixel gerastert und mit coins.png aneinandergereiht. Der Atlas verwendet die Alphamasken mit eigenen Farben und Schatten.

Bays.png und Market.png sind archivierte Entwürfe aus der OpenAI-Bildgenerierung. Die neuen Panoramen, der Marktstand und die übrigen Illustrationen entstehen in paint.py. Die ursprünglichen Icon-Packs liefern die Masken für die neu eingefärbten Bedienelemente.

Nach dem Atlasbau erstellt `python3 Art/matrix.py` die [Asset-Matrix](Matrix.csv). Koordinaten und Maße sind in Atlaspixeln angegeben. Die Schrift und der weiße Zeichenpunkt werden erst beim Start in die freie Zeile geschrieben.

Die Kamera bewegt pro Feld das Panorama um 2, Fähren um 7, Ufer um 15 und Poller um 82 Atlaspixel. Der Kai bewegt sich um 68 Atlaspixel. Die Animation endet nach 18 Taktzyklen.
