"""Document the packed atlas. Run from the repository root after paint.py."""
import csv
import json
from pathlib import Path
from PIL import Image

def load(name):
    return json.loads(Path(f'Core/{name}.json').read_text(encoding='utf8'))

boards, gear = load('boards'), load('loadouts')
atlas = Image.open('Game/Harbor.png')
rows = []

def add(group, name, x, y, w, h, view):
    assert atlas.crop((x,y,x+w,y+h)).getbbox(), name
    rows.append([group,name,x,y,w,h,view])

for i, board in enumerate(boards['Boards']):
    name = board['Name']
    add('Vorschau',name,400*(i%2),260*(i//2),400,260,'Menü / Auswahl / Sammlung')
    for plane,x,y,h in [('Horizont',0,0,260),('Fähren',400,0,120),('Ufer',400,120,60),('Kai',400,180,60)]:
        add(plane,name,x,1088+i*260+y,400,h,'Brett')
for i, item in enumerate(boards['Streets']+[{'Name':'Start'}]+load('rules')['Sites']):
    group = boards['Districts'][i//4]['Name'] if i<48 else 'Infrastruktur'
    add(group,item['Name'],400+i%9*64,520+i//9*64,64,64,'Brett / Auswahl')
    add('Miniatur',item['Name'],800+i%7*32,1088+i//7*32,32,32,'Sammlung')
for key,y in [('Figures',780),('Dice',812)]:
    for i,item in enumerate(gear[key]):
        add(key,item['Name'],i*32,y,32,32,'Auswahl / Brett / Sammlung')
for i,item in enumerate(gear['Figures']):
    add('Porträt',item['Name'],320+i*34,2490,34,46,'Figurenwahl / Brett')
    add('Beruf',item['Appearance'],320+i%10*66,2388+i//10*51,66,51,'Figurenwahl')
for i,district in enumerate(boards["Districts"]):
    add("Bezirk",district["Name"],i%2*400,3140+i//2*138,400,132,"Spielkarte")
add("Los","Mystery",800,3140,48,74,"Auktion")
for item in load('shop'):
    code = item['Code']
    i = int(code[1:])-1+(40 if code.startswith('L') else 0)
    if i>=40:
        add(code,item['Name'],(i-40)%20*48,2628+(i-40)//20*72,48,72,'Lizenzkarte')
    else:
        add(code,item['Name'],i%20*32,2988+i//20*32,32,32,'Artikel')
        add(code,item["Name"],i%20*48,3060+i//20*36,48,36,"Artikelkarte")
    add(code,item['Name'],i%32*32,928+i//32*32,32,32,'Markt / Inventar / Sammlung')
for i,key in enumerate('Info Buch Regler Haus Start Speicher Katalog Pokal Kurs Optionen Ende Hinweis Heim Geld'.split()):
    add('Icon',key,i%12*32,844+i//12*32,32,32,'Menü / HUD')
add('Kulisse','Kirschbaum',800,0,96,100,'Brett')
add('Straße','Promenade',800,120,68,132,'Brett / Menü')
add('Markt','Stand',800,260,160,82,'Shop')
add('Kulisse','Stadtplan',0,2388,320,240,'Alle')
add('Effekt','Scanlines',980,0,1,720,'Alle')
rows.append(['Laufzeit','Pixel.cs inkl. Vollton',0,910,320,7,'Text / Buttons / Panels / Karte / Partikel'])
with open('Art/Matrix.csv','w',encoding='utf8',newline='') as output:
    writer = csv.writer(output,lineterminator='\n')
    writer.writerow(['Gruppe','Motiv','X','Y','Breite','Höhe','Ansicht'])
    writer.writerows(rows)
