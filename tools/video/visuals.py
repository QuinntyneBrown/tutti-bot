import io
import json
import math
import subprocess
import sys
from functools import lru_cache
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont
from audio import WORK

sys.path.insert(0, str(WORK/'lib'))
import resvg_py
from fontTools.ttLib import TTFont

night, paper, red = '#0e0d12', '#f6f3ee', '#e8432a'
surface, rule, muted = '#15141a', '#29272f', '#cbc5ba'
size = (1920, 1080)


@lru_cache(128)
def font(px, weight):
    name = 'jetbrains-mono-latin-500-normal' if weight == 0 else 'inter-latin-wght-normal'
    path = WORK/(name+'.ttf')
    if not path.exists():
        face = TTFont(Path('docs/mocks/assets/fonts')/(name+'.woff2'))
        face.flavor = None
        face.save(path)
    face = ImageFont.truetype(str(path), px)
    if weight:
        face.set_variation_by_axes([weight])
    return face


def label(d, x, y, s, px=32, color=paper, weight=600, width=1600, anchor='lm'):
    while font(px, weight).getlength(s) > width:
        px -= 1
        if px < 24:
            raise ValueError('Shorten label: '+s)
    d.text((x, y), s, font=font(px, weight), fill=color, anchor=anchor)


def ease(t):
    t = max(0, min(1, t))
    return t*t*(3-2*t)


@lru_cache(4)
def logo(w):
    source = Path('src/tutti-bot-web/projects/components/src/lib/lockup/lockup.html').read_text()
    letters = source[source.index('<svg x="96"'):source.rindex('</svg>')]
    letters = letters.replace('class="lockup__letters"', f'fill="none" stroke="{paper}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"')
    letters = letters.replace('class="lockup__dot"', f'fill="{red}"')
    svg = f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{round(w*76/460)}" viewBox="0 0 460 76">'
    svg += f'<circle cx="36" cy="38" r="22.5" fill="none" stroke="{paper}" stroke-width="5.625"/>'
    for i in range(5):
        a = i*math.tau/5
        svg += f'<circle cx="{36+22.5*math.sin(a)}" cy="{38-22.5*math.cos(a)}" r="8.4375" fill="{red}" stroke="{night}" stroke-width="3.375"/>'
    return Image.open(io.BytesIO(resvg_py.svg_to_bytes(svg_string=svg+letters+'</svg>'))).convert('RGBA')


def brand(im, x, y, w, amount=1):
    mark = logo(w)
    if amount > 0:
        part = mark.crop((0, 0, max(1, round(w*amount)), mark.height))
        im.paste(part, (x, y), part)


def jobs(titles):
    rows = json.loads(subprocess.check_output(['node','tools/video/jobs.mjs',*titles]))
    im = Image.new('RGB', (2880,1620), night)
    d = ImageDraw.Draw(im)
    brand(im, 180, 92, 360)
    d.line((0,250,2880,250), rule, 3)
    label(d,320,385,'Jobs',96)
    label(d,320,510,'Work sent to Tutti by your bots',48,muted,400)
    for x, name in zip([320,520,960], ['All','Unfinished','Done']):
        label(d,x,680,name,46)
    d.line((320,735,395,735),red,8)
    d.rounded_rectangle((320,790,2560,790+230*len(rows)),32,surface,rule,4)
    for i, row in enumerate(rows):
        y = 790+230*i
        if i:
            d.line((325,y,2555,y),rule,3)
        label(d,400,y+80,row['title'],56,width=1580)
        label(d,400,y+156,'Mira · Ended just now',42,muted,400)
        label(d,2460,y+115,row['status'],46,'#46b884',anchor='rm')
    return im


def orbit(d,x,y,r,t):
    for k in range(4):
        a = r+k*86
        d.ellipse((x-a,y-a,x+a,y+a),outline=rule,width=3)
    d.arc((x-r,y-r,x+r,y+r),-90, -90+max(1,359*ease(t)),paper,8)
    for k in range(5):
        a = math.tau*k/5 + (1-ease(t))*1.5
        pos = (x+r*math.sin(a), y-r*math.cos(a))
        d.circle(pos, 42, night)
        d.circle(pos, 30*ease(2*t-.15*k), red)


def frame(scene, number, index, t, p, caption, screen):
    im = Image.new('RGB', size, night)
    d = ImageDraw.Draw(im)
    kind, title = scene['kind'], scene['title']
    enter = ease(t*1.55)
    if kind == 'title':
        orbit(d,1560,526,round(312+180*(1-enter)+35*p),t)
        brand(im,118,160,450,ease(1.5*t))
        label(d,120,380,scene.get('series','JOURNEY   /   '+number+'   /   60'),28,muted,0)
        for i, line in enumerate(title.split('|')):
            u = ease((t-.18-i*.13)*1.9)
            if u:
                label(d,115,round(536+i*145+60*(1-u)),line,130,paper,720,1040)
        d.line((120,832,120+650*enter,832),red,8)
    elif kind == 'end':
        orbit(d,960,465,round(655-110*p),1)
        brand(im,580,299,760,enter)
        label(d,960,590+40*(1-enter),title,72,width=960,anchor='mm')
        label(d,960,730,scene.get('series','JOURNEY   /   '+number),28,muted,0,anchor='mm')
    else:
        brand(im,106,66,268)
        label(d,1808,90,number+'   /   '+scene['chapter'].upper(),27,muted,0,1150,'rm')
        d.line((108,153,1812,153),rule,2)
        d.line((108,153,108+1704*p,153),red,4)
        label(d,106,243+30*(1-enter),title,78,width=1700)
        if screen:
            # Zoom into a normalized point, clamping the camera to the image.
            x,y,z = scene['focus']
            scale = 1+(z-1)*ease((p-.1)*1.7)
            w,h = screen.size
            a,b = w/scale,h/scale
            l = min(w-a,max(0,w*x-a/2))
            top = min(h-b,max(0,h*y-b/2))
            crop = screen.resize((1056,594),Image.Resampling.BILINEAR,box=(l,top,l+a,top+b))
            im.paste(crop,(108,318))
            d.rounded_rectangle((106,316,1166,914),12,outline=rule,width=4)
            cx,cy = 108+(x*w-l)*1056/a,318+(y*h-top)*594/b
            if scene.get('click'):
                u = ease((p-.58)*3)
                mx, my = cx+180*(1-u), cy+112*(1-u)
                if p>.52:
                    d.polygon([(mx,my),(mx+9,my+40),(mx+17,my+29),(mx+28,my+45),(mx+36,my+40),(mx+25,my+24),(mx+39,my+23)],paper,night,3)
                if p>.88:
                    d.circle((cx,cy),12+(p-.88)*260,outline=red,width=5)
            elif p > .35:
                d.circle((cx,cy),16+14*math.sin(5*p)**2,outline=red,width=4)
            label(d,1240,490,scene.get('source','SYNTHETIC VIEW'),26,muted,0)
            for i,line in enumerate(scene['note'].split('|')):
                label(d,1240,575+76*i,line,58,width=560)
        elif kind == 'flow':
            nodes = scene['nodes']
            gap = 1440/(len(nodes)-1)
            d.line((240,590,1680,590),rule,6)
            tip = 240+1440*ease(p*1.35)
            d.line((240,590,tip,590),red,7)
            for i,(name,role) in enumerate(nodes):
                x = 240+i*gap
                active = x <= tip+1
                d.circle((x,590),72,night,red if active else rule,5)
                label(d,x,590,f'{i+1:02}',38,paper if active else muted,0,anchor='mm')
                label(d,x,436,name,48,paper if active else muted,650,430,'mm')
                if active:
                    label(d,x,742,role,34,muted,450,430,'mm')
            if min(abs(tip-240-i*gap) for i in range(len(nodes))) > 74:
                d.circle((tip,590),11,red)
        else:
            for i,line in enumerate(scene['lines']):
                u = ease((p*1.45-i*.2)*4)
                if u:
                    y = 423+i*147
                    x = int(125+90*(1-u)+(190 if i%2 else 0))
                    d.rounded_rectangle((x,y-58,x+1450,y+58),22,surface,rule,2)
                    label(d,x+40,y,f'{i+1:02}',32,muted,0)
                    d.line((x+125,y-22,x+125,y+22),red,5)
                    label(d,x+170,y,line,44,weight=0 if kind=='terminal' else 550,width=1230)
    if caption:
        width = font(43,550).getlength(caption)+76
        d.rounded_rectangle((960-width/2,942,960+width/2,1028),18,surface,rule,2)
        label(d,960,984,caption,43,paper,550,1740,'mm')
    if index and t < scene.get('wipe', .32):
        edge = round(1920*ease(t/scene.get('wipe', .32)))
        d.rectangle((edge,0,1920,1080),night)
        d.rectangle((edge,0,edge+48,1080),red)
    if kind=='end' and p>.88:
        im = Image.blend(im,Image.new('RGB',size,night),ease((p-.88)/.12))
    return im
