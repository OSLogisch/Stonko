# Hand-drawn spot illustrations on 48x36 stock. Coordinates are native pixels.
from PIL import Image,ImageDraw,ImageOps
ink='#241932'; brass='#b36235'; gold='#ffbd49'; paper='#ffe9bb'; red='#d84542'
teal='#3fa8a5'; blue='#365179'; glass='#97d9eb'; plum='#85304c'; wood='#955338'
def illustration(code):
 a=Image.new('RGBA',(48,36)); d=ImageDraw.Draw(a)
 def box(x,y,w,h,c,b=ink): d.rectangle((x,y,x+w-1,y+h-1),c,b)
 def poly(c,*v):d.polygon(v,c,ink)
 def oval(x,y,w,h,c,b=ink):d.ellipse((x-w,y-h,x+w,y+h),c,b)
 def stroke(c,w,*v):d.line(v,c,w)
 def rod(c,w,*v):
  stroke(ink,w+2,*v);stroke(c,w,*v)
 def coin(x,y):
  oval(x,y,6,4,brass);oval(x,y-2,6,3,gold);stroke(paper,1,x-3,y-3,x+2,y-3)
 def page(x,y,w,h):
  box(x-2,y+2,w,h,wood);box(x,y,w,h,paper)
  for j in range(y+4,y+h-2,4):stroke(brass,1,x+3,j,x+w-4,j)
 def seal(x,y):
  poly(plum,x-4,y,x-6,y+10,x,y+7,x+5,y+11,x+3,y)
  oval(x,y,6,6,red);oval(x,y,4,4,plum,gold);stroke(paper,1,x-2,y-2,x+1,y-2)
 def home(x,y):
  box(x,y,17,13,paper);box(x+3,y+3,5,6,teal);box(x+10,y+4,5,9,wood)
  poly(red,x-3,y+1,x+8,y-8,x+19,y+1);stroke(gold,1,x+1,y-1,x+8,y-6)
 def arrow(x,y,c):
  poly(c,x,y-3,x+11,y-3,x+11,y-7,x+20,y,x+11,y+7,x+11,y+3,x,y+3)
 def case(x,y,c):
  box(x+7,y-4,11,6,brass);box(x+10,y-2,5,4,ink)
  box(x,y,26,17,c);box(x,y,26,8,wood);box(x+10,y+5,6,6,gold)
  for u in [x+3,x+21]:box(u,y+1,2,15,gold,brass)
 def hammer(x,y):
  rod(wood,4,x-12,y+17,x+2,y-1);stroke(gold,1,x-12,y+15,x,y)
  poly(blue,x-7,y-4,x-2,y-8,x+11,y+2,x+7,y+8)
  stroke(glass,2,x-3,y-6,x+9,y+3);stroke(paper,2,x+6,y+6,x+10,y+2)
 def signal(x,y,c):
  oval(x,y,7,7,ink,gold);oval(x,y,5,5,c);box(x-2,y-3,3,2,paper,None)
 if code in (2,3,37):
  rod(wood,4,23,5,23,31)
  if code==37:
   box(7,5,33,23,teal);box(9,7,29,19,'#245350');arrow(13,16,paper)
   rod(paper,2,28,30,38,24)
  else:
   arrow(17,12,teal if code==2 else red);box(9,17,21,11,wood)
   stroke(paper,3,13,22,25,22)
   if code==2:stroke(paper,3,19,18,19,26)
   else:a=ImageOps.mirror(a)
 elif code in (4,9,19,27,28):
  page(12,6,24,22)
  if code==4:arrow(15,17,red);a=ImageOps.mirror(a)
  if code==9:hammer(31,13)
  if code==19:
   coin(14,25);coin(32,13);rod(red,3,15,10,32,28)
  if code==27:seal(29,19)
  if code==28:home(19,16);box(13,6,9,4,red)
 elif code==5:
  oval(23,18,13,13,red);oval(23,18,6,6,ink)
  box(10,6,8,13,red);box(29,6,8,13,red);box(18,4,11,15,(0,0,0,0),None)
  for x in (10,29):box(x,5,8,7,glass);stroke(paper,1,x+1,6,x+1,10)
  a=a.rotate(-29)
 elif code==6:
  seal(25,20);oval(24,12,6,9,wood);box(13,16,22,5,gold);box(11,20,26,4,wood)
  stroke(paper,2,21,7,21,12)
 elif code in (7,29):
  poly(red if code==7 else teal,10,9,22,9,27,18,38,21,41,28,9,28)
  box(9,26,33,4,paper);box(10,10,12,4,paper)
  for k in range(3):stroke(gold,2,18+k*4,23,23+k*4,18)
  if code==7:
   for k in range(3):stroke(paper,2,4+k*3,18-k*4,16+k*3,18-k*4)
  else:coin(33,12)
 elif code in (8,18,21):
  if code==8:
   poly(blue,5,30,19,5,29,5,42,30)
   for y in (9,16,23):box(23,y,2,4,paper,None)
   rod(gold,3,12,27,12,15,27,15,27,9);poly(gold,20,11,27,4,34,11)
  elif code==18:
   home(6,15);home(26,18);arrow(19,8,gold)
  else:
   oval(23,17,13,12,brass);oval(23,17,9,8,teal);arrow(10,15,paper);a=ImageOps.mirror(a)
 elif code in (10,17,32):
  if code==10:box(10,23,26,6,red);hammer(25,12)
  if code==17:home(8,16);hammer(31,13)
  if code==32:
   for y in (25,19,13):
    for x in range(7+(y%4)*2,33,11):box(x,y,11,6,red);stroke(gold,1,x+1,y+1,x+8,y+1)
   poly(gold,28,3,19,17,25,17,22,29,36,11,30,11)
 elif code in (11,31):
  if code==11:rod(brass,4,21,17,14,31);oval(26,14,11,11,gold);oval(26,14,8,8,glass);stroke(paper,2,22,13,27,8)
  else:home(22,15);rod(gold,4,14,24,31,7);oval(13,24,7,7,gold);oval(13,24,3,3,ink);rod(gold,3,27,11,32,16)
 elif code in (12,25):
  if code==12:
   box(9,6,29,23,paper);box(11,8,25,19,plum)
   for x in (12,32):box(x,29,3,4,wood)
  rod(wood,4,20,17,23,29);poly(gold,12,14,20,14,34,6,34,26,20,19,12,19)
  oval(34,16,4,10,red);oval(34,16,2,6,plum)
  if code==25:
   for y in (9,16,23):stroke(paper,2,40,16+(y-16)//2,44,y)
 elif code==13:
  for x,y,c in [(15,14,red),(31,14,teal),(24,10,gold)]:
   stroke(paper,1,x,y,23,31);oval(x,y,6,8,c);box(x-3,y-4,2,3,paper,None)
  box(17,26,13,6,red);box(22,26,3,6,gold)
 elif code==15:
  box(14,10,19,21,blue);box(16,12,15,9,glass);signal(24,25,red)
  rod(gold,2,19,10,14,4)
  for r in (6,10):d.arc((24-r,9-r,24+r,9+r),282,352,paper,2)
 elif code in (16,26,40):
  if code==16:
   box(6,8,24,17,brass);box(30,14,10,11,red);box(31,15,7,5,glass);arrow(8,16,paper)
   for x in (13,33):oval(x,26,4,4,ink);oval(x,26,2,2,glass)
  if code==26:case(10,12,teal);coin(34,26)
  if code==40:
   box(10,16,28,15,wood);box(10,6,28,9,brass);box(11,14,26,6,ink);coin(20,16);coin(29,15);box(21,21,6,6,gold)
 elif code in (20,34):
  page(9,9,26,21)
  if code==20:
   rod(brass,4,26,19,39,29);oval(22,14,10,10,gold);oval(22,14,7,7,glass);stroke(paper,2,18,14,22,10)
  else:
   poly(red,14,21,28,6,40,15,26,30);poly(paper,14,21,20,14,32,23,26,30)
 elif code==22:
  oval(24,18,15,14,red);oval(24,18,8,7,ink)
  for x,y in [(9,15),(33,15),(20,4),(20,25)]:box(x,y,6,6,paper)
  coin(24,19)
 elif code==23:
  poly(gold,10,8,24,4,38,8,36,21,24,32,12,21)
  poly(teal,13,10,24,7,35,10,33,20,24,28,15,20);stroke(paper,3,17,16,22,21,31,12)
 elif code==33:
  rod(glass,4,23,31,23,19);stroke(ink,8,15,5,15,17,23,23,31,17,31,5);stroke(gold,5,15,5,15,17,23,23,31,17,31,5)
  for x in [8,39]:stroke(paper,2,x,7,x,14)
 elif code==35:
  oval(24,18,14,13,brass);oval(24,17,13,12,gold);oval(24,17,10,9,plum)
  for x in (19,26):box(x,11,4,13,paper)
 elif code==36:
  for i in range(3):coin(14,27-i*4)
  arrow(18,11,teal);coin(32,26)
 elif code==38:
  home(15,15)
  for y in (19,25):rod(wood,3,12,y,35,y-3)
 elif code==39:
  oval(35,9,6,6,gold);oval(38,7,5,5,ink)
  box(6,11,34,16,blue);box(7,21,32,4,gold)
  for x in (8,16,24,32):box(x,13,7,7,glass)
  for x in (13,33):oval(x,27,4,4,ink);oval(x,27,2,2,gold)
 else:raise ValueError(code)
 return a

def portrait(code,sheet):
 # Architecture plates use actual facade sprites. Other prints depict the
 # object itself, on the same jewel grounds as the approved keys and seal.
 n=int(code[1:])
 a=Image.new('RGBA',(48,72));d=ImageDraw.Draw(a)
 palette=['#4c898d','#7c3541','#315473','#595088','#30655b','#964e43','#684261']
 bg=palette[(n+n//7)%7]
 a.paste(bg,(0,0,48,72))
 def rect(x,y,w,h,c,b=ink):d.rectangle((x,y,x+w-1,y+h-1),c,b)
 def line(c,w,*v):d.line(v,c,w)
 def oval(x,y,w,h,c,b=ink):d.ellipse((x-w,y-h,x+w,y+h),c,b)
 def paste(im,x,y):
  a.paste(ink,(x+1,y+2,x+1+im.width,y+2+im.height),im.getchannel('A'))
  a.alpha_composite(im,(x,y))
 def roof(x,y,w,h):
  d.polygon([x,y,x+w//2,y-h,x+w,y],red,ink)
  line(gold,1,x+3,y-1,x+w//2,y-h+2)
 def facade(i,x,y,w):
  u,v=400+i%9*64,520+i//9*64
  a.alpha_composite(sheet.crop((u,v,u+64,v+64)).resize((w,w),0),(x,y))
 def skyline():
  a.paste(sheet.crop((0,3554,400,3632)).resize((185,44),0).crop((n%117,0,n%117+48,44)),(0,0))
 def foil(x,y):
  oval(x,y,8,4,brass);oval(x,y-2,8,4,gold);oval(x,y-2,5,2,gold,brass)
  line(paper,1,x-4,y-4,x+1,y-4)
 if n in (4,24,49,74,76,77,79,93,22,63,68,86,90,95):
  if n==4:
   skyline()
   for j in range(3):facade(j+1,j*16-14,24-j*6,42)
  elif n==24:
   skyline()
   d.polygon([22,6,26,6,29,25,47,39,47,44,28,38,27,53,34,60,32,64,24,61,15,64,14,60,21,53,19,38,1,44,1,39,19,25],paper,ink)
   rect(21,16,6,5,blue)
  elif n==22:
   for y in range(31,72,8):rect(3,y,42,4,wood)
   for x in [10,34]:rect(x,25,4,47,glass)
   rect(6,12,36,39,red);rect(8,16,32,15,blue)
   for x in [10,29]:rect(x,18,9,10,glass);oval(x+4,40,4,4,gold)
   rect(20,14,7,36,brass)
  elif n==68:
   skyline()
   oval(24,35,14,14,paper);rect(10,34,29,29,paper,paper)
   rect(10,41,29,7,red);rect(5,61,38,6,wood)
  elif n==86:
   for j in range(4):
    rect(4+j*10,10+j*4,10,50-j*4,wood)
    rect(6+j*10,12+j*4,4,46-j*4,brass,None)
   for k in (7,13,19):d.arc((2-k,29-k,2+k,29+k),280,80,paper,2)
  elif n==90:
   skyline()
   a=Image.blend(a,Image.new('RGBA',a.size,ink),.48)
   d=ImageDraw.Draw(a);oval(34,14,9,9,gold);oval(30,11,7,7,blue)
   facade(0,-5,16,58)
  elif n in (74,63,77):
   for j in [1,0]:
    rect(6+j*8,13+j*8,29,36,red if j else paper)
    for y in range(18,45,6):line(brass,1,9,y,30,y)
   if n==74:line(red,5,6,45,32,15);foil(29,44)
   if n==63:
    for y in range(17,44,7):oval(6,y,2,2,bg)
    rect(15,18,12,7,teal)
   if n==77:
    for x in (14,26):
     for y in (21,33):oval(x,y,5,5,red,gold)
  elif n==95:
   rect(5,8,38,54,brass);rect(8,12,32,45,blue)
   for y in range(18,55,8):
    line(gold,1,9,y,38,y)
    for j in range(4):oval(12+j*5+y%7,y,2,3,red if j==2 else paper)
  else:
   if n==49:facade(6,1,3,46)
   if n==79:paste(illustration(40),0,8)
   if n==76:paste(illustration(36),0,12)
   if n==93:
    for j in range(2):
     arrow=illustration(2).crop((16,5,39,20))
     paste(arrow if j==0 else ImageOps.mirror(arrow),11,13+j*16)
   for j in range(3):
    for k in range(1+(n+j)%4):foil(10+j*14,62-k*4)
  return a
 if n in [5,9,10,11,48,52,54,55,57,61,72,81,82,88,97]:
  skyline()
  rect(0,58,48,14,wood)
  for y in (63,67):line(brass,1,0,y,48,y)
  if n==9:
   rect(4,26,40,38,paper);roof(0,27,47,16)
   oval(23,21,4,4,gold)
   for x in (6,16,26,36):
    rect(x,29,6,29,brass);rect(x,30,4,27,paper,None)
    rect(x-1,28,8,3,gold);rect(x-1,56,8,4,gold)
   for j in range(3):rect(4-j*2,60+j*3,40+j*4,4,paper)
  elif n in (10,61,72,88):
   for j in range(3):
    x=2+j*14;y=9+(j+n)%3*9
    rect(x,y,16,64-y,blue);rect(x+2,y,9,62-y,teal,None)
    for v in range(y+4,59,7):
     for u in range(x+2,x+14,5):rect(u,v,4,5,paper if (v+u)%4 else glass)
   if n==72:facade(21,-5,11,58)
   if n==88:
    for x in range(3,48,13):rect(x,15,3,49,gold)
    for y in range(18,60,10):rect(0,y,47,3,wood)
  else:
   facade(n%48,-18,10,52);facade(n%48 if n==48 else (n+9)%48,19,4,58)
   if n!=55:facade((n*7)%48,4,24,43)
   if n==81:
    for x in (10,21,32):oval(x,23,8,9,teal)
   if n==97:a=Image.blend(a,Image.new('RGBA',a.size,ink),.45)
 elif n in (17,18,35,45,47,89,100):
  if n in (47,100):
   rect(4,51,40,10,wood);rect(1,57,46,6,brass);line(gold,2,4,52,42,52)
   line(ink,8,13,25,41,44);line(wood,5,13,25,41,44)
   for k in range(3):
    line(ink,11,11+k*6,14+k*4,2+k*6,29+k*4)
    line(gold if k!=1 else wood,8,11+k*6,14+k*4,2+k*6,29+k*4)
   if n==100:foil(32,54)
  elif n==89:
   rect(6,11,35,49,brass);rect(8,9,31,48,paper)
   for y in (15,20,25,30,35,40,45):line(wood,1,12,y,33,y)
   line(ink,7,28,38,43,57);line(brass,4,28,38,43,57)
   oval(20,28,14,14,gold);oval(20,28,11,11,glass)
   line(paper,3,13,27,18,20);oval(22,29,4,4,ink);rect(20,31,5,6,ink)
  elif n==45:
   for j in range(3):
    x=3+j*13;y=8+11*j
    rect(x,y,14,31,paper);line(ink,1,x,y+15,x+13,y+15)
    for k in range(1+j):oval(x+4+k*3,y+4+k*3,1,1,ink)
    oval(x+7,y+23,2,2,red)
  else:
   for j in range(2):
    rect(5+j*14,10+j*24,24,24,paper)
    for x,y in ([(11,16),(23,28),(17,22)] if j==0 or n==17 else [(11,16),(23,28),(11,28),(23,16)]):
     oval(x+j*14,y+j*24,2,2,red if n==35 else ink)
 elif n in (29,30,31,33,34,36,37,38,49,53,74,76,77,78,79,93):
  if n in (29,31,36,37,78):
   rect(4,11,40,42,wood);rect(6,13,36,37,blue)
   oval(24,31,14,14,ink,gold);oval(24,31,10,10,blue,glass)
   for x,y in [(12,31),(36,31),(24,19),(24,43)]:line(gold,3,24,31,x,y)
   oval(24,31,4,4,brass,gold)
  else:
   for j in range(3):
    x=3+j*12;y=37-j*10
    rect(x,y,11,20+j*10,teal)
    line(glass,2,x+2,y+2,x+2,54)
   line(gold,3,5,29,18,15,25,20,38,6)
   line(gold,3,29,6,38,6,38,14)
  for j in range(3):
   for k in range(1+(n+j*3)%5):foil(10+j*14,61-k*3)
 else:
  motifs={6:9,7:10,8:17,12:27,13:7,14:8,15:3,19:37,20:28,21:16,22:39,23:16,25:15,26:39,27:19,28:26,32:32,39:36,40:21,41:40,42:38,43:23,44:20,46:18,50:37,51:31,56:11,58:28,59:32,60:17,62:29,63:4,64:39,65:2,66:8,67:3,68:37,69:15,70:26,71:21,73:36,75:40,80:27,83:20,84:35,85:7,86:25,87:28,90:12,91:34,92:21,94:18,95:19,96:18,98:11,99:4}
  if n not in motifs:return None
  art=illustration(motifs[n])
  art=art.crop(art.getbbox())
  if n%3:art=art.rotate(12 if n%3==1 else -12,expand=True)
  art.thumbnail((42,48),0)
  if n in (13,14,19,50,62,65,66,67,68,69,85,92,99):
   skyline()
   d.polygon([17,32,31,32,54,72,-6,72],blue,ink)
   for y in (42,53,65):rect(22,y,3,7,paper,None)
  else:
   for j in range(3):
    x=8+j*14;y=14+(j+n)%3*3
    line(gold,1,x-2,y,x+2,y);line(paper,1,x,y-2,x,y+2)
   for y in (58,61):line(brass,1,8,y,39,y)
  paste(art,(48-art.width)//2,(76-art.height)//2)
 return a
