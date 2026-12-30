from prints import illustration,portrait
def r(x,y,w,h,c,b=None):d.rectangle((x,y,x+w-1,y+h-1),c,b)
# Keep the small symbols for the collection. Build larger enamel cards for play.
for i in range(40):
 x,y=i%20*32,2988+i//20*32
 kind={0:'dice',13:'ticket',23:'clock',29:'coin'}.get(i)
 if kind:
  a=Image.open('Art/native/STONKO-Artikel-'+kind+'.png').convert('RGBA')
 else:
  start(48,36)
  shade=Image.blend(Image.new('RGBA',a.size,ink),Image.new('RGBA',a.size,colors[i%12]),.38)
  for j,c in enumerate([ink,cream,sun,ink,shade.getpixel((0,0))]):
   d.rounded_rectangle((j,j,47-j,35-j),max(1,5-j),c)
  icon=illustration(i+1)
  shadow=Image.new("RGBA",a.size,ink)
  shadow.putalpha(icon.getchannel("A"))
  a.alpha_composite(shadow,(1,2))
  a.alpha_composite(icon)
 save(i%20*48,3060+i//20*36)

# Distant landmarks in district order, using the approved waterfront palette.
bay=Image.open('Art/native/panorama-harbor-A.png').convert('RGBA')
for i in range(12):
 start(400,132)
 a.paste(bay.resize((400,78),0))
 dark,light,roof,glass='#34456a','#c2b9a7','#9b4a56','#83bed6'
 if i!=6:
  r(0,11,400,59,'#5faade')
  for k in range(19):
   x=k*22; h=14+(k*17+i*9)%24
   r(x,69-h,22,h,'#498bbb')
   r(x+5,65-h,12,6,'#498bbb')
  for k in range(16):
   x=k*26-8
   h=12+(i*17+k*11)%18
   if i in (7,8):h+=14
   y=69-h
   r(x,y,25,h,light if k%2 else glass,dark)
   if i in (0,1,4,10):
    d.polygon([(x-1,y),(x+12,y-9),(x+25,y)],roof,dark)
   else:r(x,y,25,3,roof)
   for u in range(4,22,6):
    for v in range(y+5,65,7):r(x+u,v,3,4,dark)
  for x in (60,191,325):
   if i in (0,9):
    r(x,23,22,47,light,dark)
    d.polygon([(x-3,24),(x+11,6),(x+25,24)],roof,dark)
    d.ellipse((x+5,28,x+16,39),cream,dark)
    r(x+10,30,2,5,dark)
   elif i in (2,5):
    for j in range(1+i//2):
     r(x+j*12,16+j*7,9,50,roof,dark)
     r(x+j*12,21+j*7,9,4,cream)
   elif i in (1,10):
    for j in range(2+i//2):
     u=x+10*j;r(u,43,4,28,dark)
     d.ellipse((u-9,32-j%3*6,u+10,56),'#548672',dark)
   elif i in (3,11):
    d.ellipse((x-25,14,x+36,75),None,dark,3)
    for j in range(8):
     u,v=x+5+int(30*sin(j*pi/4)),44+int(30*sin((j+2)*pi/4))
     d.line((x+5,44,u,v),dark,2);r(u-3,v-3,7,6,roof,dark)
   else:
    r(x,14,33,55,glass,dark);r(x+15,6,3,10,dark)
    for y in range(19,65,6):r(x+3,y,27,3,cream if i==8 else dark)
  r(0,69,400,4,dark)
 r(0,78,400,54,'#4e9db9')
 a=Image.blend(a,Image.new('RGBA',a.size,colors[i]),.17)
 if i==8:a=Image.blend(a,Image.new('RGBA',a.size,ink),.46)
 save(i%2*400,3140+i//2*138)

# Auction seal, brass corners and stepped dais
start(48,74)
d.rounded_rectangle((0,0,47,73),3,ink,'#b77742',2)
d.rounded_rectangle((3,3,44,70),2,navy,'#d39853')
for x in range(5,43,4):
 for y in range(6,69,4):
  r(x+(y//4%2),y,1,1,'#41607a')
for x,dx in [(5,1),(42,-1)]:
 for y,dy in [(5,1),(68,-1)]:
  for j in range(7):
   r(x+j*dx,y,1,1,sun);r(x,y+j*dy,1,1,sun)
  r(x+dx*3,y+dy*3,2,2,cream)
for j,c in enumerate([ink,sun,'#9c6637',cream,rose,'#68283c']):
 d.ellipse((8+j,17+j,39-j,48-j),c)
save(800,3140)
start(122,20)
for y,c in [(7,ink),(5,'#835036'),(3,sun),(1,'#c58a4e')]:
 d.ellipse((0,y,121,y+12),c)
save(850,3140)
for number in range(1,101):
 if number in (1,2,3,16):continue
 plate=portrait(f'L{number:02}',sheet)
 if plate is not None:sheet.paste(plate,((number-1)%20*48,2628+(number-1)//20*72))
