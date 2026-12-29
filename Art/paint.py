"""Build the runtime atlas with Pillow. All coordinates are native pixels."""
from PIL import Image, ImageDraw
from math import sin,pi
import json
sheet=Image.new('RGBA',(1024,2388))
ink='#171938'; cream='#ffedcd'; snow='#fff9eb'; sun='#ffbd43'; red='#ed4654'; rose='#a82d52'; sea='#328dec'; navy='#29437c'; mint='#49c896'; plum='#9951c5'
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
 for y,c in [(0,sky),(24,mid),(50,haze),(87,water),(150,deep),(211,ink)]:r(0,y,400,260-y,c)
 ball(248,44,20,cream);ball(248,44,17,snow)
 for x,y in [(16,28),(120,15),(197,49),(326,23)]:
  for i,t in enumerate([4,8,13,9,5,3]):ball(x+i*10,y-t//2,t,snow)
  r(x-12,y+2,84,4,haze)
 for i in range(95):r((i*67)%400,89+i*19%170,4+i%15,1,[mid,deep,water][i%3])
 preview=a.copy()
 def layer(j):
  # Stack city, trees and pier beside the sky. Ignore only fully transparent rows.
  x,offset,top,bottom=[(0,0,0,260),(400,180,200,260),(400,0,0,120),(400,120,60,120)][j]
  bounds=a.getbbox()
  assert bounds and top<=bounds[1] and bounds[3]<=bottom
  sheet.paste(a.crop((0,top,400,bottom)),(x,1088+n*260+offset))
  preview.alpha_composite(a)
 layer(0)
 start(400,120)
 if n==2:
  for x,y,t in [(45,102,67),(149,110,57),(322,103,74),(228,105,43)]:ball(x,y,t,lit)
 for x,h in [(0,32),(17,41),(34,22),(51,64),(68,55),(85,26),(102,42),(119,45),(136,24),(302,28),(319,47),(336,34),(353,59),(370,43),(387,24)]:
  if n==2:h=h//3
  if n==3:h+=14
  r(x,87-h,16,h,shadow);r(x,87-h,11,h,lit);r(x,87-h,16,2,cream)
  for y in range(91-h,84,6):
   for j in range(3):r(x+1+j*4,y,2,3,sun if n>=3 and (x+y+j)%5==0 else shadow)
  if n==2:p(rose,x-2,87-h,x+8,78-h,x+17,87-h)
  if n==3:line(cream,x+8,87-h,x+8,80-h);ball(x+8,80-h,1,red)
 if n==0:
  for x in [148,284]:
   r(x,40,12,48,shadow);r(x+1,41,7,44,'#d99680')
   p(navy,x-3,41,x+6,21,x+15,41);ball(x+5,49,4,cream,navy)
  for i in range(126):
   y=int(40+22*sin(i*pi/125))
   r(159+i,y,1,3,shadow)
   if i%6==0:r(159+i,y,1,74-y,shadow)
  r(121,73,195,4,shadow)
 if n==1:
  for x,y in [(155,21),(213,38)]:
   r(x,y,6,67-y,shadow);r(x-11,y,63,4,sun,shadow)
   line(shadow,x-9,y,x+2,y-12,x+49,y,x+2,y+8)
   line(shadow,x+42,y,x+42,y+25);r(x+34,y+25,17,9,red,shadow)
  p(navy,127,74,276,74,261,87,141,87)
  for j in range(6):r(147+j*17,64,17,10,colors[j],shadow)
 if n==2:
  r(201,47,18,40,cream,shadow);p(rose,199,48,210,21,221,48);ball(210,56,5,snow,shadow)
  for x in [156,180,238,266]:
   r(x,71,23,16,cream,shadow);p(red,x-2,71,x+11,60,x+24,71)
 if n==3:
  r(218,14,6,73,shadow);line(snow,221,4,221,23)
  for y in [24,30,36]:r(206,y,30,5,shadow);r(208,y+1,26,1,sun)
 if n==4:
  for x in [160,189,254,283]:r(x,59,6,28,shadow)
  r(128,58,183,5,shadow)
  for x in [154,185,216,247]:
   r(x,46,31,12,cream,shadow);r(x+2,48,27,5,shadow);r(x+1,55,29,2,red)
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

 line(snow,4,9,16,3,28,9,w=2)
 for x,y in [(6,15),(12,23)]+([(20,19),(26,21)] if i==0 else []):ball(x,y,1,ink)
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
 save(slot%32*32,928+slot//32*32)
# Continuous diagonal quay, open band for the district tint
start(68,132)
for x in range(68):
 y=44-x*18//68
 r(x,y-25,1,26,ink)
 r(x,y-23,1,22,'#b67c78' if x%17==0 else '#eab795')
 r(x,y-7,1,2,cream)
 r(x,y,1,71,ink)
 if x>1:
  r(x,y+2,1,11,(0,0,0,0))
  r(x,y+13,1,41,cream)
  r(x,y+56,1,4,'#d0937f')
  r(x,y+61,1,8,navy)
  if x%17:r(x,y+62,1,5,'#555483')
r(9,102,9,29,ink);r(10,103,7,25,'#90465a');r(11,104,2,20,'#d47754');r(10,103,7,3,sun)
save(800,120)
# HUD glyphs
for i in range(4):
 start()
 if i==0:
  for x,h in [(5,11),(13,22),(21,17)]:r(x,28-h,6,h,cream)
 if i==1:
  for x in (3,17):r(x,6,12,19,cream);r(x+2,9,8,2,sun);r(x+2,14,7,1,rose)
 if i==2:
  for j in range(8):
   x=int(12*sin(j*pi/4));y=int(12*sin((j+2)*pi/4));r(13+x,13+y,6,6,cream)
  ball(16,16,11,cream);ball(16,16,5,ink)
 if i==3:
  for y in (6,14,22):r(3,y,26,4,cream)
 save(i*32,844)
assert not sheet.crop((0,910,1024,917)).getbbox()  # Reserved for the runtime font and fill pixel.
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
