"""Build the runtime atlas with Pillow. All coordinates are native pixels."""
from PIL import Image, ImageDraw
from math import sin,pi
import json
sheet=Image.new('RGBA',(1024,3980))
ink='#151627'; cream='#ffedcd'; snow='#fff9eb'; sun='#ffc047'; red='#ff494e'; rose='#a82d52'; sea='#308cf5'; navy='#25425a'; mint='#32dfac'; plum='#9951c5'
colors=[red,sea,mint,plum,sun,'#f48251','#42becd','#8589de','#f76fa4','#efaa4e','#98c94c','#df5854']
def start(w=32,h=32):
 global a,d
 a=Image.new('RGBA',(w,h));d=ImageDraw.Draw(a)
def save(x,y):sheet.paste(a,(x,y))
def r(x,y,w,h,c,b=None):d.rectangle((x,y,x+w-1,y+h-1),c,b)
def p(c,*pts,b=None):d.polygon(pts,c,b)
def line(c,*pts,w=1):d.line(pts,c,w)
def ball(x,y,t,c,b=None):d.ellipse((x-t,y-t,x+t,y+t),c,b)
def tree(x,y,t,sakura=False):
 dark,mid,light=('#763467','#ea6397','#ffb4c1') if sakura else ('#185366','#539648','#c6dd4e')
 r(x-2,y-t,5,t+1,ink);r(x,y-t,2,t,'#975057')
 for i,j in [(-6,1),(6,0),(0,-5),(-2,3)]:
  u=x+i*t//10;v=y-t+j*t//10
  ball(u,v,t*2//3,dark,ink)
  ball(u-1,v-2,t//2,mid)
  r(u-t//3,v-t//2,t//2,3,light);r(u+1,v-t//2+3,3,2,light)
# Four independently tiled strips per district. Keep the lower water in the sky strip.
for n in range(5):
 start(400,260)
 sky,mid,haze,water,deep,shadow,lit=[
 ('#508ee5','#85c7ff','#ffe2bf','#47abd7','#255593','#516299','#959ccb'),
 ('#348cb9','#65d3da','#fff1bf','#168ba5','#164067','#245477','#71afbd'),
 ('#79cbd4','#b9e8e1','#fff0ae','#60bbad','#22657a','#417575','#9dbe78'),
 ('#4d427f','#9964a4','#ffac91','#7959a2','#24284e','#312d60','#75558e'),
 ('#bd4971','#fd897b','#ffda88','#ce6072','#483566','#5e325d','#c16974')][n]
 # Grade the water from the painted reflection into the local harbour colour.
 bay=Image.open('Art/Bays.png').convert('RGBA').crop((0,n*80+1,400,n*80+79))
 a.paste(bay,(0,0))
 for y in range(78,260):
  base=Image.new('RGBA',(400,1),water if y<150 else deep)
  row=bay.crop((0,76-y%5,400,77-y%5))
  a.paste(Image.blend(row,base,min(.94,(y-76)/49)),(0,y))
 for i in range(145):r((i*67)%400,81+i*19%174,2+i%11,1,[mid,deep,water][i%3])
 preview=a.copy()
 def layer(j):
  # Stack city, trees and pier beside the sky. Ignore only fully transparent rows.
  x,offset,top,bottom=[(0,0,0,260),(400,180,200,260),(400,0,0,120),(400,120,60,120)][j]
  if j:
   # Match the chunky distant silhouettes on all moving planes.
   a.paste(a.resize((200,a.height//2),0).resize(a.size,0))
  bounds=a.getbbox()
  assert bounds and top<=bounds[1] and bounds[3]<=bottom
  sheet.paste(a.crop((0,top,400,bottom)),(x,1088+n*260+offset))
  preview.alpha_composite(a)
 layer(0)
 start(400,120)
 # Twin deck ferries with wheelhouse, vents and reflected lights.
 for x,y in [(42,80),(238,87),(345,74)]:
  p(shadow,x,y,x+58,y,x+50,y+6,x+6,y+6)
  r(x+6,y-7,42,7,cream);r(x+11,y-12,26,5,lit)
  r(x+10,y-13,29,2,cream);r(x+17,y-17,5,4,red)
  for u in range(9,46,5):r(x+u,y-5,3,3,shadow)
  for u in range(13,34,5):r(x+u,y-10,3,2,shadow)
  r(x+2,y,52,2,red);r(x-6,y+6,52,1,cream)
  for k in range(5):r(x+7+k*8,y+8+k%3,6,1,lit)
 layer(2)
 start(400,120)
 for x in [12,29,46,61,80,96,119,348,365,387]:tree(x,104,10+x%8,n==4)
 for x,y in [(189,95),(332,108)]:
  p(snow,x,y,x+8,y-15,x+8,y);p(red,x-2,y+1,x+15,y+1,x+12,y+4,x+2,y+4)
 layer(3)
 start(400,260)
 for x in [19,53,319,354]:
  r(x,204,8,56,ink);r(x+1,205,3,53,'#b86259');r(x-1,203,10,3,cream)
  line(ink,x+4,208,x+21,216,x+38,208,w=2)
 layer(1)
 sheet.paste(preview,(n%2*400,n//2*260))
start(96,100)
for x,y,t in [(31,85,30),(58,74,26),(12,66,30),(40,49,27)]:tree(x,y,t,True)
save(800,0)
for i in range(52):
 start(64,64)
 c=colors[i//4%12]; h=24+i%4*4
 if i==48:h=39;c=red
 y=58-h
 r(1,56,62,7,ink);r(2,57,60,3,'#d5977a');r(3,57,58,1,cream)
 r(7,y,49,h,ink);r(9,y+1,45,h-3,'#bf7270');r(15,y+1,39,h-3,cream)
 r(15,y+1,39,4,'#dd9b76')
 for k in range(3):
  x=19+k*12
  r(x,43,9,14,ink);r(x+1,45,7,10,navy);r(x+2,45,5,6,sea);r(x+2,45,2,5,snow)
  if k!=1:r(x-1,54,11,2,'#dc7757')
  if h>=32:r(x,y+4,8,8,ink);r(x+2,y+5,4,6,sun)
 if i%4==1:
  p(c,4,y+2,16,y-10,47,y-10,58,y+2,b=ink)
  line(cream,10,y,17,y-8,46,y-8)
 else:
  r(11,y-7,7,9,ink);r(12,y-6,5,6,cream)
  r(4,y-4,55,7,ink);r(6,y-3,51,3,c);r(6,y-3,50,1,snow)
 if i%4!=1:
  for j in range(7):
   x=16+j*6
   r(x-1,36,8,8,ink);r(x,37,6,6,c if j%2==0 else snow);r(x,41,6,2,rose if j%2==0 else '#e4ab8a')
 if i==48:r(14,20,41,15,rose,ink)
 if i==49:ball(33,28,7,cream,ink);line(ink,33,23,33,28,36,29)
 if i==50:
  r(17,9,4,25,ink);line(ink,14,10,51,10,51,19,w=2);r(46,18,10,7,sun,ink)
 if i==51:p(snow,7,26,25,20,29,8,34,8,36,20,57,26,36,27,31,34,26,27,b=ink)
 if i<48:
  group=i//4
  if group in (3,8):r(18,37,36,5,plum,ink);r(19,38,34,1,'#ffa2e1')
  if group in (2,5):
   for x in (36,45):r(x,y-10,7,10,rose,ink);r(x,y-8,7,2,cream)
  if group in (7,11):
   r(14,y+2,41,13,navy,ink)
   for x in range(16,53,6):r(x,y+3,4,10,sea);r(x,y+3,1,9,snow)
  if group in (1,10):tree(9,55,14,group==10)
  if group in (0,9):ball(33,y,5,sun,ink);line(ink,33,y-3,33,y,36,y)
  if group in (4,6):r(4,y-10,2,20,ink);p(c,6,y-10,17,y-7,6,y-4,b=ink)
  # Street-specific rooflines, side returns and shop fittings.
  wall=['#863d50','#48618d','#9f4b37','#704082','#ad5742','#733b44','#1a6477','#3e4772','#4c316c','#9a6049','#376356','#424973'][group]
  p(wall,5,y,15,y+3,15,56,5,53,b=ink)
  for v in range(y+7,51,10):
   r(8,v,4,6,ink);r(9,v,2,3,sun)
  p(c,4,y-4,14,y-10,52,y-10,59,y-4,b=ink)
  line(cream,8,y-5,15,y-9,50,y-9)
  if group in (0,1,9):
   x=[19,33,47,26][i%4]
   p(wall,x-10,y+2,x,y-13,x+10,y+2,b=ink)
   line(cream,x-8,y,x,y-11,x+7,y)
   ball(x,y-3,3,sun,ink)
   if i==3:ball(x,y-2,6,cream,ink);line(ink,x,y-6,x,y-2,x+3,y)
   if i in (5,6,7):
    r(17,32,38,4,wall,ink)
    for u in range(19,53,5):r(u,30,2,3,mint)
  if group in (2,5):
   for u in [15,29,43]:
    p(rose,u,y-3,u+12,y-12,u+12,y-3,b=ink)
    line(sun,u+5,y-5,u+10,y-9)
   r(18,40,25,17,ink)
   for v in range(41,54,3):r(19,v,23,2,wall)
   if i in (8,10,21,23):
    for u,v in [(38,49),(46,49),(42,41)]:
     r(u,v,9,9,sun,ink);line(wall,u+2,v+2,u+6,v+6)
   if i==22:
    line(ink,7,41,7,6,43,6,43,17,w=3);line(sun,7,41,7,6,43,6)
    r(38,16,11,7,sun,ink)
  if group in (3,8):
   r(16,26,39,13,wall,ink)
   line(c,17,27,53,27,53,37,17,37,w=2)
   if i in (12,14,32,35):
    ball(35,31,8,sun,ink);ball(38,29,6,wall)
   else:
    for u,h2 in [(22,3),(26,5),(30,7),(34,4),(38,2),(42,6),(46,3)]:r(u,36-h2,2,h2,mint)
  if group in (4,6):
   p(c,15,33,53,33,60,43,11,43,b=ink)
   for u in range(17,54,10):r(u,35,5,8,cream)
   for u in [14,54]:r(u,43,2,15,wall)
   if group==6:
    line(ink,32,y-14,32,y-2,w=2);p(snow,31,y-13,19,y-4,31,y-4,b=navy)
    p(red,34,y-12,43,y-4,34,y-4,b=ink)
   else:
    for u in [20,43]:
     r(u,52,11,6,wall,ink)
     for v in [u+2,u+6]:ball(v,51,2,red if i%2 else mint,ink)
  if group in (7,11):
   top=4+(i%4)*3
   r(19,top,29,34-top,wall,ink)
   for u in [21,28,35,42]:
    r(u,top+2,5,30-top,sea)
    r(u,top+2,1,30-top,snow)
   for v in range(top+6,33,7):r(20,v,27,2,wall)
   if i in (30,44,47):line(ink,33,1,33,top);ball(33,2,1,red)
  if group==10:
   p(mint,12,y,34,y-14,57,y,b=ink)
   for u in [18,29,42,53]:line(cream,34,y-12,u,y-1)
   for u in [16,48]:tree(u,56,12,i==42)
 # Fine copper cornices and sunlit upper-left edges.
 for u in range(2,62):
  for v in range(2,60):
   if a.getpixel((u,v))[3] and not a.getpixel((u-1,v-1))[3]:
    if a.getpixel((u+1,v+1))[3]:r(u+1,v+1,1,1,cream)
 tree(7,58,8)
 if i%2:tree(54,58,7)
 save(400+i%9*64,520+i//9*64)
 # Pre-sample the catalog thumbnails. Downscaling at exact texel boundaries varies by GPU.
 sheet.paste(a.resize((32,32),Image.Resampling.NEAREST),(800+i%7*32,1088+i//7*32))
for i in range(12):
 start()
 c=colors[i];skin=['#ffc495','#d38263','#ffdbad'][i%3]
 ball(15,27,4,sea,ink);r(5,26,23,5,ink);r(6,26,21,3,sea);r(8,26,16,1,'#77dcff')
 for x in [10,18]:r(x,21,5,6,ink);r(x+1,22,3,3,navy)
 r(8,13,16,10,ink);r(10,15,12,6,c);r(15,16,3,5,cream)
 r(6,15,5,7,ink);r(7,16,3,4,sun)
 r(7,5,18,12,ink);r(11,8,13,8,skin);r(9,10,3,4,skin)
 for x in [16,22]:r(x,10,2,4,ink)
 if i in (4,8,9):r(14,10,11,3,navy);r(15,10,3,1,snow)
 if i%3==1:r(5,9,5,8,ink)
 ball(15,9,8,ink);ball(15,9,7,c)
 r(6,8,20,3,ink);r(8,8,17,1,c)
 r(11,4,5,2,snow)
 r(11,11,13,5,skin)
 for x in [16,22]:r(x,11,2,3,ink)
 if i in (4,8,9):r(14,11,11,3,navy);r(15,11,3,1,snow)
 if i%2==0:r(19,8,10,3,ink);r(21,8,7,1,red)
 else:ball(16,3,3,sun,ink)
 # Hats, hair, coat folds and occupational details.
 r(11,19,3,2,rose);r(18,17,3,1,snow);r(15,20,2,1,sun)
 r(9,13,2,2,'#bb6253');r(19,15,3,1,'#b76a55')
 if i==0:
  r(7,3,17,6,navy,ink);r(8,7,15,1,sun);r(6,9,21,2,ink)
  p(red,15,17,18,17,17,22,15,21)
 if i==1:
  ball(6,9,5,rose,ink);ball(6,8,3,'#e68456')
  ball(16,9,9,sun,ink);r(7,9,20,3,ink);r(8,9,18,2,sun)
  r(15,1,3,8,cream);r(12,4,2,4,snow)
  r(11,12,13,4,skin)
  for x in [16,22]:r(x,12,2,2,ink)
 if i==2:
  for x in [10,15,20]:line(navy,x,7,x+2,4,w=2)
  line(ink,10,10,14,16,20,16)
 if i==3:
  ball(7,5,4,ink);ball(7,4,3,rose)
  line(sun,8,8,22,8);r(11,14,2,3,sun)
 if i==4:
  r(8,4,15,6,navy,ink);r(9,8,13,1,sun);r(5,9,22,2,ink)
  r(16,15,6,1,ink)
 if i==6:
  p(navy,5,6,10,2,24,2,26,6,22,10,8,10,b=ink)
  r(8,5,16,3,snow);r(11,9,15,2,ink)
  r(12,15,12,2,ink);r(17,15,4,1,cream)
 if i==8:
  for x in [9,14,19]:p(sun,x,8,x-2,1,x+5,7,b=ink)
  r(8,8,17,3,red,ink)
 if i==9:
  ball(8,6,5,ink);r(8,7,12,3,'#783f4a')
  for x in [16,22]:r(x-2,10,6,5,cream,ink);r(x,11,2,3,navy)
 if i==10:
  for x,y in [(7,6),(11,4),(16,3),(21,5),(25,7)]:ball(x,y,3,plum,ink);r(x-1,y-1,2,1,snow)
  r(9,8,15,2,mint)
 if i==11:
  p(snow,6,9,9,2,20,2,25,9,b=ink)
  r(8,8,18,2,mint);ball(14,5,2,red)
 # Equipment silhouettes
 if i in (0,2,8):
  r(4,16,6,4,ink);r(2,18,10,7,[rose,navy,sun][[0,2,8].index(i)],ink)
  r(3,20,8,1,cream);r(6,20,2,2,sun)
 if i==1:r(5,12,5,13,cream,ink);r(6,18,3,2,sea)
 if i==3:r(3,14,8,10,rose,ink);r(5,15,1,8,cream)
 if i==4:ball(6,19,4,sun,ink);ball(6,19,2,ink);r(3,21,2,5,sun)
 if i==5:r(7,4,18,6,navy,ink);r(8,8,16,1,sun);ball(16,6,2,sun)
 if i==6:line(snow,17,17,17,21);line(snow,15,19,17,21,19,19)
 if i==7:
  for x in (15,22):ball(x,7,4,navy,ink);r(x-2,5,3,2,snow)
 if i==9:
  r(3,14,8,11,navy,ink);r(4,15,6,2,mint)
  for x in (5,8):
   for y in (19,22):r(x,y,2,2,cream)
 if i==10:
  for x in (10,14,18,22):ball(x,26,2,red,ink)
 if i==11:r(5,12,2,11,ink);r(1,10,11,5,mint,ink)
 # Warm rim on the light side of the silhouette.
 for v in range(2,29):
  for u in range(1,30):
   if a.getpixel((u,v))[3]:
    if v%7!=0:r(u-1,v,1,1,sun)
    break
 save(i*32,780)
for i,c in enumerate([cream,mint,red,plum,sun,sea,'#ed93bf','#77d9ec']):
 start()
 p(c,2,9,16,1,30,9,30,23,16,31,2,23,b=ink)
 shade=['#be7869','#257769','#97264c','#533279','#b35825','#27418e','#942f70','#297b92'][i]
 p(shade,3,10,15,17,15,29,3,22)
 p(c,17,17,29,10,29,22,17,29,b=ink)
 line(cream,4,11,15,17,15,28)
 if i==1:line(snow,18,21,27,16,w=2)
 if i==2:
  for v in (18,23):line(sun,18,v,23,v-3,22,v,28,v-4,w=2)
 if i==3:p(ink,17,17,29,10,17,28)
 if i==4:ball(23,19,4,rose,ink);ball(23,19,2,sun)
 if i==5:line(mint,18,24,21,22,21,19,26,16,w=2)
 if i==6:p(plum,18,18,23,15,27,18,22,25,b=ink)
 if i==7:r(19,16,8,8,cream,ink);line(rose,20,19,22,21,25,17)

 line(shade,4,9,16,15,28,9)
 line(cream,18,27,28,21,28,12)
 r(8,7,3,1,snow);r(9,6,1,3,snow)
 line(snow,4,9,16,3,28,9,w=2)
 for x,y in [(6,15),(12,23)]+([(20,19),(26,21)] if i==0 else []):ball(x,y,1,ink)
 # Bevel and individual enamel on the upper facet.
 line(snow,4,8,16,2,28,8)
 line(shade,5,10,16,16,27,10)
 line(cream,16,17,16,28)
 line(snow,7,7,10,6,w=2)
 save(i*32,812)
motifs="""die up down ticket magnet stamp bolt path ticket hammer
mirror book star ticket bolt crate hammer path ticket book
path coin shield clock bolt crate stamp book down star
key hammer bell rubber clock coin up house train crate
key book stamp magnet house ticket hammer hammer shield tower
stamp house star clock path down train die crate ticket
book train train book plane bolt moon coin crate book
coin shield up path up die coin crate star crate
path ticket down mirror book die shield hammer house coin
path key coin book hammer house moon house stamp crate
tower bolt train ticket path up mirror down clock bolt
plane crate house coin ticket coin coin star down crate
book tree house book clock path bell book hammer key
moon book path coin shield rubber house moon mirror ticket""".split()
for i,item in enumerate(json.load(open('Core/shop.json'))):
 start()
 c=colors[(i//5+i)%12];m=motifs[i]
 def bar(x,y,w,h,col):r(x,y,w,h,col,ink);r(x+1,y+1,w-2,1,snow)
 if m in ['book','ticket','stamp']:
  bar(6,5,20,23,c);bar(9,4,17,21,cream)
  for y in (8,11,14):r(12,y,10,1,navy)
  if m=='ticket':r(8,17,19,6,red,ink)
  if m=='stamp':ball(22,21,6,red,ink);ball(22,21,3,sun)
 elif m in ['coin','clock','mirror','key']:
  if m=='key':
   line(ink,7,25,20,12,w=6);line(sun,7,25,20,12,w=3);r(9,23,6,4,sun,ink)
   ball(21,10,8,sun,ink);ball(21,10,4,c,ink)
  else:
   ball(16,17,12,rose,ink);ball(16,15,12,sun,ink)
   ball(16,15,9,cream if m=='clock' else sea if m=='mirror' else '#ffda55',rose)
   line(snow,8,13,13,8,w=2)
   if m=='clock':line(ink,16,8,16,15,21,18,w=2)
   if m=='coin':ball(16,15,5,'#ea9040');ball(15,14,4,sun)
 elif m in ['house','tower','train']:
  if m=='tower':bar(5,10,11,17,cream);bar(14,3,13,24,c)
  else:bar(5,9,22,17,cream)
  if m=='house':p(c,2,13,16,3,30,13,b=ink)
  if m=='train':bar(4,6,24,18,c);bar(7,9,18,8,navy)
  for x in range(8,24,6):r(x,15,4,5,ink);r(x+1,15,2,3,sea)
  r(3,25,26,3,navy,ink)
 elif m in ['bolt','star','plane','up','down','path','shield']:
  shape={'bolt':[18,2,7,18,14,18,11,30,26,12,19,12,24,2],
  'star':[16,2,20,11,30,12,23,19,25,29,16,24,7,29,9,19,2,12,12,11],
  'plane':[3,15,13,12,15,3,18,3,20,12,29,16,29,20,19,18,20,26,23,29,10,29,13,25,13,18,3,20],
  'shield':[4,5,16,3,28,5,26,20,16,29,6,20]}.get(m,[3,15,16,3,29,15,22,15,22,27,10,27,10,15])
  for offset,col in [(2,rose),(0,sun if m in ['star','bolt'] else cream)]:
   p(col,*[v+offset*(j%2) for j,v in enumerate(shape)],b=ink)
  if m=='down':a=a.rotate(180)
  if m=='path':a=a.rotate(-90)
 elif m=='tree':tree(16,27,13)
 elif m=='moon':ball(15,16,13,sun,ink);ball(21,11,10,navy,ink)
 elif m=='bell':ball(16,25,4,sun,ink);ball(16,14,10,sun,ink);bar(4,20,24,5,sun)
 elif m=='magnet':
  ball(16,17,12,red,ink);r(4,5,25,12,red,ink);r(11,4,11,15,ink);ball(16,17,5,ink)
  for x in (4,22):bar(x,4,7,7,cream)
 elif m in ['hammer','rubber']:
  bar(13,8,7,21,sun);bar(4,5,24,11,c if m=='rubber' else navy);a=a.rotate(-36)
 else:
  bar(5,6,22,22,cream if m=='die' else '#dd8646')
  if m=='die':
   for x,y in [(10,11),(16,17),(21,22)]:ball(x,y,2,ink)
  else:line(ink,7,8,24,25,w=3);line(sun,7,8,24,25)
 d=ImageDraw.Draw(a)
 # Small enamel emblems distinguish related cards.
 code=item['Code']
 emblem={
 'C01':'orbit','C02':'sun','C03':'moon','C04':'orbit','C05':'bolt','C06':'star',
 'C07':'wind','C08':'flag','C09':'house','C10':'bolt','C11':'house','C12':'bell',
 'C13':'flag','C14':'wind','C15':'bell','C16':'wind','C17':'book','C18':'house',
 'C19':'coin','C20':'lens','C21':'bell','C22':'shield','C23':'heart','C24':'moon',
 'C25':'star','C26':'clock','C27':'flag','C28':'star','C29':'wind','C30':'crown',
 'C31':'lens','C32':'wind','C33':'wind','C34':'book','C35':'clock','C36':'orbit',
 'C37':'flag','C38':'moon','C39':'moon','C40':'shield',
 'L01':'house','L02':'ruler','L03':'heart','L04':'key','L05':'flag','L06':'hammer',
 'L07':'ruler','L08':'house','L09':'house','L10':'flag','L11':'moon','L12':'lens',
 'L13':'wind','L14':'wind','L15':'clock','L16':'flag','L17':'heart','L18':'ruler',
 'L19':'lens','L20':'flag','L21':'heart','L22':'hammer','L23':'wind','L24':'wind',
 'L25':'orbit','L26':'bolt','L27':'coin','L28':'house','L29':'coin','L30':'flag',
 'L31':'coin','L32':'house','L33':'coin','L34':'tree','L35':'bolt','L36':'hammer',
 'L37':'key','L38':'coin','L39':'coin','L40':'tree','L41':'clock','L42':'shield',
 'L43':'star','L44':'bolt','L45':'moon','L46':'sun','L47':'coin','L48':'heart',
 'L49':'tree','L50':'key','L51':'book','L52':'crown','L53':'key','L54':'sun',
 'L55':'hammer','L56':'sun','L57':'star','L58':'clock','L59':'hammer','L60':'coin',
 'L61':'bolt','L62':'clock','L63':'hammer','L64':'orbit','L65':'ruler','L66':'moon',
 'L67':'flag','L68':'flag','L69':'moon','L70':'heart','L71':'bolt','L72':'flag',
 'L73':'wind','L74':'coin','L75':'clock','L76':'star','L77':'heart','L78':'coin',
 'L79':'moon','L80':'clock','L81':'house','L82':'key','L83':'house','L84':'sun',
 'L85':'moon','L86':'shield','L87':'key','L88':'hammer','L89':'star','L90':'coin',
 'L91':'orbit','L92':'ruler','L93':'sun','L94':'moon','L95':'bolt','L96':'ruler',
 'L97':'shield','L98':'orbit','L99':'moon','L100':'shield'}[code]
 ball(24,23,7,ink);ball(24,23,6,rose if code.startswith('C') else navy)
 if emblem=='house':r(21,22,7,5,cream);p(red,19,22,24,18,29,22);r(23,24,2,3,rose)
 if emblem=='tree':tree(24,27,4)
 if emblem=='book':r(20,19,9,9,red);r(21,19,2,9,cream);r(23,21,5,2,cream)
 if emblem=='wind':
  for j in range(3):r(20+j,20+3*j,8-j*2,2,snow)
 if emblem=='orbit':ball(24,23,4,mint);ball(24,23,2,navy);p(cream,19,22,24,22,21,26)
 if emblem=='flag':r(21,19,2,9,cream);r(23,19,6,5,red)
 if emblem=='shield':p(mint,20,19,28,19,27,25,24,28,21,25)
 if emblem=='crown':p(sun,19,20,22,23,24,18,26,23,29,20,28,26,20,26)
 if emblem=='ruler':r(19,21,11,5,sun);r(22,21,1,3,rose);r(25,21,1,2,rose)
 if emblem=='hammer':r(23,21,2,7,sun);r(20,19,8,4,snow)
 if emblem=='heart':ball(22,21,2,red);ball(26,21,2,red);p(red,20,22,28,22,24,27)
 if emblem=='bell':ball(24,22,3,sun);r(20,24,9,2,sun);r(23,26,3,2,cream)
 if emblem=='clock':ball(24,23,4,cream);line(ink,24,20,24,23,27,23)
 if emblem=='star':p(sun,24,17,26,21,30,23,26,25,24,29,22,25,18,23,22,21)
 if emblem=='bolt':p(sun,24,18,20,24,24,24,23,28,29,22,25,22,27,18)
 if emblem=='sun':ball(24,23,4,sun);ball(24,23,2,snow)
 if emblem=='moon':ball(24,23,5,cream);ball(26,21,4,navy)
 if emblem=='coin':ball(24,23,5,sun,rose);r(22,20,3,2,snow);r(24,25,3,1,rose)
 if emblem=='lens':line(cream,24,23,28,27,w=2);ball(23,22,3,sea,snow)
 if emblem=='key':ball(26,21,3,sun);ball(26,21,1,ink);line(sun,21,26,25,22,w=2)
 slot=int(code[1:])-1+(40 if code.startswith('L') else 0)
 icon=a
 if code.startswith('L'):
  index=slot-40
  start(48,72)
  example={'L01':1,'L02':2,'L16':3,'L03':4}.get(code)
  if example:
   a=Image.open(f'Art/native/license-example-{example}.png').convert('RGBA')
  else:
   # Printed district scenery under the item's own illustration.
   district=index%5
   left=(index*53)%352
   scene=sheet.crop((left,1088+260*district,left+48,1160+260*district))
   a=Image.blend(scene,Image.new('RGBA',a.size,c),.42)
   d=ImageDraw.Draw(a)
   for row in range(48,72):
    r(0,row,48,1,navy if row%5 else ink)
   # Street frontage behind the seal. Property cards foreground the
   # facade, other licenses foreground their individual object.
   building=(index*7)%48
   u,v=400+building%9*64,520+building//9*64
   facade=sheet.crop((u,v,u+64,v+64))
   property_card=index<12 or 50<=index<60 or index in (71,80,81,82,86,87,89,95,96)
   if property_card:
    a.alpha_composite(facade,(-8,0))
    art=icon.resize((22,22),0)
    a.alpha_composite(art,(23,48))
   else:
    a.alpha_composite(facade.resize((33,33),0),(-5,25))
    art=icon.resize((40,40),0)
    a.paste(ink,(6,28,46,68),art.getchannel('A'))
    a.alpha_composite(art,(4,25))
   a=Image.blend(a,Image.new('RGBA',a.size,'#6c3937'),.11)
  save(index%20*48,2628+index//20*72)
 else:
  kind={'C14':'ticket','C24':'clock','C30':'coin','C01':'die'}.get(code)
  if kind:
   icon=Image.open('Art/native/'+('die-example' if kind=='die' else 'consumable-'+kind)+'.png').convert('RGBA')
   icon.thumbnail((32,32),0)
  start()
  a.alpha_composite(icon,((32-icon.width)//2,(32-icon.height)//2))
  save((slot%20)*32,2988+slot//20*32)
 start()
 # Foil borders, halftone field and offset print shadow.
 license=code.startswith('L')
 d.rounded_rectangle((1,0,30,31),radius=4,fill=ink)
 d.rounded_rectangle((2,1,29,29),radius=3,fill=cream if license else sun)
 r(4,3,24,25,c)
 for y in range(4,27):
  for x in range(4,28):
   if ((x+y*(1+slot%3)+slot)%11<3 if license else (x//4+y//4)%2):
    r(x,y,1,1,navy)
 icon=icon.resize((27,27),0)
 a.paste(ink,(3,4,30,31),icon.getchannel('A'))
 a.alpha_composite(icon,(2,2))
 r(2,2,6,1,snow);r(3,1,2,5,snow)
 save(slot%32*32,928+slot//32*32)
# Horizontal promenade. The clear inlay picks up the runtime district colour.
start(68,132)
r(0,20,68,102,ink)
for row in range(4):
 for x in range(-8*(row%2),68,17):
  r(x,21+row*5,16,5,'#cf826c')
  r(x,21+row*5,16,4,'#ffcc94')
r(0,23,68,16,navy)
for x in range(0,68,17):r(x,30,10,2,cream)
r(0,42,68,2,cream)
r(1,45,66,10,(0,0,0,0))
r(1,56,66,20,cream)
r(0,76,68,3,'#e09371')
for x in (4,38):
 r(x,81,26,38,'#633556')
 r(x+2,82,22,35,'#ae5252')
 r(x+4,83,18,36,ink)
 for k in range(3):r(x+2+k*8,82,7,2,sun)
 r(x+1,86,2,25,'#ed9265')
r(0,113,68,15,navy)
for x in range(0,68,17):r(x,114+x%3,11,1,sea)
save(800,120)
icons=Image.open('Art/icons.png').convert('RGBA')
for i,j in enumerate([7,2,5,8,*range(10)]):
 start()
 mask=icons.crop((24*j,0,24*j+24,24)).getchannel('A')
 a.paste(ink,(4,7,28,31),mask)
 a.paste(red,(4,6,28,30),mask)
 a.paste([sun,cream,mint][j%3],(4,4,28,28),mask)
 save(i%12*32,844 if i<12 else 876)
# The market stall uses the same awning and foil stock as the offers.
start(160,82)
r(6,12,148,68,ink);r(10,16,140,58,navy)
for k in range(10):
 c=cream if k%2 else red
 r(k*16,0,16,14,c);ball(k*16+8,14,8,c)
for k in range(4):a.alpha_composite(sheet.crop((32*k,992,32*k+32,1024)),(8+k*37,33))
r(0,67,160,9,rose);r(0,67,160,3,sun)
save(800,260)

# Restrict hand-painted sprites to the same print inks. Keep binary alpha.
palette=Image.new('P',(1,1))
from PIL import ImageColor
inks=[ink,cream,snow,sun,red,rose,sea,navy,mint,plum,*colors,
 '#472841','#684456','#ac6562','#ff9673','#ffcf93','#9cdfff',
 '#157478','#1e323f','#635a96','#b6bab7','#dccaac','#6741ac','#ffd74b']
palette.putpalette([v for c in inks for v in ImageColor.getrgb(c)])
for rect in [(400,520,976,904),(0,780,384,844),(800,1088,1024,1344),(800,0,896,252)]:
 art=sheet.crop(rect)
 printart=art.convert('RGB').quantize(palette=palette,dither=0).convert('RGBA')
 printart.putalpha(art.getchannel('A'))
 sheet.paste(printart,rect)
# A slanted, seamless plan in parcel coordinates. The transform repeats
# every 320 x 240 pixels and keeps both edges aligned during panning.
start(320,240)
for y in range(240):
 for x in range(320):
  u,v=(3*x-y)%120,(x+3*y)%80
  col=('#152d3e','#193644','#18313f','#19313a')[(u//60+2*(v//40))%4]
  if u<7 or v<7:col='#224153'
  elif u<10 or v<10:col='#284657'
  elif u%30<3 or v%20<3:col='#1d3947'
  elif u%30>24:col='#142c3b'
  if (x+3*y)%80<3:col='#2a4959'
  if (3*x-y)%240<4:col='#295053'
  a.putpixel((x,y),ImageColor.getrgb(col)+(255,))
save(0,2388)

# Approved portrait cards, occupation backgrounds and full-height figures.
import math
def tint(c,f):
 return tuple(int(v*(1+f)) for v in ImageColor.getrgb(c))
palettes=[('#dc9b4c','#935332','#f1c96f'),('#67c3db','#285874','#a9e7e6'),('#e27657','#8b373c','#ffad86'),('#d3ab64','#80523b','#f2d79d'),('#9c8ad2','#514475','#d3b9f9'),('#54b6a2','#25635f','#a6ded3'),('#548bc7','#334b82','#a2c5f2'),('#b494cb','#623e80','#e4b5ef'),('#c7a14f','#6c602e','#f6e29d'),('#64a78b','#345c54','#b4dec1'),('#e788a0','#853e68','#ffc4d2'),('#7592ca','#3e4b78','#c6d6f5')]
for i in range(12):
    base,deep,hi=palettes[i]
    # Individual backdrop design: building silhouettes, architectural marks, motion bands, coin ripples,
    # columns, rails, water, clouds, schematic circuitry, ledger lines, stars, brickwork.
    area=Image.new('RGB',(66,51),deep);q=ImageDraw.Draw(area);accent=tint(base,-.25);light=tint(base,.16)
    if i==0:
      for k in range(7):
       sx=k*11;h=[14,21,12,29,24,18,27][k];q.rectangle((sx,45-h,sx+8,50),fill=tint(base,-.38));q.line((sx,45-h,sx+8,45-h),fill=accent)
      q.ellipse((17,3,49,35),fill=accent)
    elif i==1:
      for u in range(0,66,8):q.line((u,0,u,50),fill=accent)
      for v in range(0,51,8):q.line((0,v,65,v),fill=accent)
      q.rectangle((9,9,56,41),outline=light)
    elif i==2:
      for k in range(-2,6):q.polygon([(k*19,0),(k*19+8,0),(k*19-31,51),(k*19-40,51)],fill=accent)
    elif i==3:
      for u,v,r in [(10,10,11),(53,15,10),(17,42,11),(48,41,12)]:q.ellipse((u-r,v-r,u+r,v+r),outline=accent,width=2);q.ellipse((u-r+4,v-r+4,u+r-4,v+r-4),outline=light)
    elif i==4:
      for u in (5,16,47,58):q.rectangle((u,0,u+4,50),fill=accent)
      q.rectangle((7,5,58,45),outline=light)
    elif i==5:
      for u in (7,55):q.line((u,0,u,50),fill=accent,width=3)
      for v in range(3,51,8):q.line((4,v,61,v),fill=accent,width=2)
    elif i==6:
      for v in range(5,51,8):q.line([(u,v+round(2*math.sin(u*.2))) for u in range(66)],fill=accent,width=2)
    elif i==7:
      for u,v in [(10,11),(47,7),(54,34),(7,40)]:q.ellipse((u,v,u+15,v+7),fill=accent)
      q.line((0,46,65,12),fill=light)
    elif i==8:
      for k in range(8):
       u=(k*13)%66;v=(k*17)%51;q.line((u,0,u,v,65,v),fill=accent);q.rectangle((u-1,v-1,u+1,v+1),fill=light)
    elif i==9:
      for v in range(6,50,7):q.line((0,v,65,v),fill=accent)
      for u in (9,32,52):q.line((u,0,u,50),fill=accent)
    elif i==10:
      for u,v in [(7,8),(50,8),(13,38),(58,29),(36,4),(55,46)]:q.line((u-3,v,u+3,v),fill=light);q.line((u,v-3,u,v+3),fill=light)
    else:
      for v in range(0,51,9):
       q.line((0,v,65,v),fill=accent)
       for u in range((v//9%2)*9,66,18):q.line((u,v,u,v+9),fill=accent)
    sheet.paste(area,(320+i%10*66,2388+i//10*51))
    sp=Image.open(f'Art/native/figure-{i+1:02}.png').convert('RGBA')
    start(34,46)
    a.alpha_composite(sp,((34-sp.width)//2,46-sp.height))
    save(320+i*34,2490)
    sp.thumbnail((32,32),0)
    start()
    a.alpha_composite(sp,((32-sp.width)//2,32-sp.height))
    save(i*32,780)
for row in range(3,720,4):sheet.putpixel((980,row),(0,0,0,39))
exec(open("Art/districts.py").read())
sheet.save('Game/Harbor.png')

def verify(x,y,w,h,columns,count):
 seen={}
 for i in range(count):
  u=x+i%columns*w
  v=y+i//columns*h
  sprite=sheet.crop((u,v,u+w,v+h))
  assert sprite.getbbox(),(x,y,i)
  pixels=sprite.tobytes()
  assert pixels not in seen,(x,y,i,seen.get(pixels))
  seen[pixels]=i

verify(0,928,32,32,32,140)
verify(0,780,32,32,12,12)
verify(0,812,32,32,8,8)
verify(400,520,64,64,9,52)
verify(0,0,400,260,2,5)

verify(0,2628,48,72,20,100)
verify(320,2490,34,46,12,12)
verify(0,3060,48,36,20,40)
