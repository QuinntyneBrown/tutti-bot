import argparse
import html
import hashlib
import json
import re
import subprocess
from pathlib import Path

import numpy as np
import soundfile as sf
from PIL import Image
from audio import WORK, FPS, RATE, speech, encode
from direction import journey, apply_direction
from visuals import frame, jobs, font


def require(ok, why):
    if not ok:
        raise ValueError(why)


def stamp(seconds):
    minute, ms = divmod(round(seconds*1000),60000)
    return f'{minute//60:02}:{minute%60:02}:{ms//1000:02},{ms%1000:03}'


def read(folder):
    require(folder.name=='61-tutti-timing' or re.fullmatch(r'(0[0-9]|[1-5][0-9]|60)-[a-z0-9-]+',folder.name), 'Use NN-slug')
    require((folder/'README.md').read_text('utf8').strip(), 'Missing outline')
    script = (folder/'script.md').read_text('utf8').strip()
    scenes = json.loads((folder/'slides.json').read_text('utf8'))
    parts = re.split(r'^## ',script,flags=re.M)
    require(parts.pop(0).strip().startswith('# ') and len(parts)==len(scenes)>=3,'Match sections to shots')
    require(scenes[0]['kind']=='title' and scenes[-1]['kind']=='end','Missing bookends')
    for i,(part,s) in enumerate(zip(parts,scenes)):
        chapter,*lines = [x.strip() for x in part.splitlines() if x.strip()]
        require(lines and all(len(x)<=68 and font(43,550).getlength(x)<1720 for x in lines),chapter+' caption length')
        require(script.count(lines[0])==1, 'First cue must be unique')
        s.update(chapter=chapter, cues=lines)
        k = s['kind']
        require(k in ('title','end','flow','screen','jobs','terminal','exchange'),k)
        require(s['title'].strip() and len(s['title'].split('|')) <= (2 if k=='title' else 1),'Title')
        if k=='flow':
            require(2<=len(s['nodes'])<=4 and all(len(n)==2 and all(n) for n in s['nodes']),'Node pairs')
        if k in ('terminal','exchange','jobs'):
            require(1<=len(s['lines'])<=3 and all(s['lines']),'Use one to three rows')
        if k in ('jobs','screen'):
            x,y,z = s['focus']
            require(0<=x<=1 and 0<=y<=1 and 1<=z<=3 and len(s['note'].split('|'))<=4,'Camera or note')
        screen = capture(folder,s)
        frame(s,folder.name[:2],i,3,.85,lines[0],screen)
    apply_direction(folder, script, scenes)
    print(folder.name,len(scenes),'shots, approx',round(len(script.split())/2.5),'spoken seconds')
    return scenes


def capture(folder,s):
    if s['kind']=='jobs':
        return jobs(s['lines'])
    if s['kind']=='screen':
        require(re.fullmatch('[a-z0-9-]+[.]png',s['image']),'Local PNG only')
        im = Image.open(folder/s['image']).convert('RGB')
        require(im.width>=1920 and im.width*9==im.height*16,'Need 16:9 HD')
        return im


def fingerprint(folder):
    paths = ['script.md','slides.json','timing.json','thumbnail.jpg',
             'slides.html','run-sheet.md',folder.name+'.mp4',folder.name+'.mp3']
    for i, scene in enumerate(json.loads((folder/'slides.json').read_text('utf8'))):
        paths.append(f'frames/{i:02}.jpg')
        if scene['kind']=='screen':
            paths.append(scene['image'])
    result = {}
    if journey(folder):
        paths.append('direction.json')
        require(not (folder/'captions.srt').exists(), 'No journey subtitles')
    if (folder/'captions.srt').exists():
        paths.append('captions.srt')
    for path in paths:
        if Path(path).suffix in {'.md','.json','.srt','.html'}:
            result[path] = hashlib.sha256((folder/path).read_text('utf8').encode()).hexdigest()
            continue
        with (folder/path).open('rb') as stream:
            result[path] = hashlib.file_digest(stream,'sha256').hexdigest()
    return result


def verify(folder, fresh=False):
    manifest = folder/'checksums.json'
    hashes = fingerprint(folder)
    if not fresh:
        require(json.loads(manifest.read_text('utf8'))==hashes,'Stale output, render again')
    movie = folder/(folder.name+'.mp4')
    require(0<movie.stat().st_size<95*1024**2,'Size limit')
    probe = json.loads(subprocess.check_output(['ffprobe','-v','error','-show_streams','-of','json',movie]))
    v,a = probe['streams']
    require((v['codec_name'],v['width'],v['height'],a['codec_name'])==('h264',1920,1080,'aac'),'Format')
    sheet = json.loads((folder/'timing.json').read_text('utf8'))
    for track in (v,a):
        require(abs(float(track['duration'])-sheet[-1]['out'])<.1,'Duration')
    result = subprocess.run(['ffmpeg','-xerror','-i',movie,'-af','volumedetect','-f','null','-'],
                            capture_output=True,check=True)
    levels = re.findall(rb'(?:mean|max)_volume: ([-.0-9]+) dB',result.stderr)
    require(len(levels)==2 and -40<float(levels[0])<-8 and float(levels[1])<0,'Audio levels '+str(levels))
    if fresh:
        manifest.write_text(json.dumps(hashes,indent=2)+'\n','utf8')
    print(movie, movie.stat().st_size, v['duration'], 'seconds, mean/peak dB', *map(float,levels))


def build(folder,mode,voice):
    scenes = read(folder)
    if mode=='check':
        return
    if mode=='verify':
        return verify(folder)
    work = WORK/folder.name
    work.mkdir(parents=True,exist_ok=True)
    number = folder.name[:2]
    sheet,subs,clips,deck = [],[],[],[]
    cursor = 0
    for i,s in enumerate(scenes):
        start = cursor
        cursor += 16800 if i==0 else 10500
        cues = []
        for line_no, line in enumerate(s['cues']):
            direction = s['directions'][line_no] if 'directions' in s else None
            if direction:
                cursor += direction['pauses']['beforeMs'] * RATE // 1000
                samples = speech(line,voice,round(direction['pacing']['wpm']/150,3))
                if direction['emphasis'] != 'neutral':
                    samples = samples * 1.12
                end = cursor+len(samples)
            else:
                samples = speech(line,voice)
                end = cursor+max(len(samples)+2400,int(RATE*len(line)/22))
            clips.append((cursor,samples))
            cues.append((cursor/RATE,end/RATE,line))
            subs.append(f'{len(subs)+1}\n{stamp(cursor/RATE)} --> {stamp(end/RATE)}\n{line}\n')
            cursor = end+(direction['pauses']['afterMs'] * RATE // 1000 if direction else 3600)
        cursor += 33600 if i==len(scenes)-1 else 7200
        cursor = max(start+4*RATE,((cursor+999)//1000)*1000)
        require(cursor-start<=90*RATE,'Split long scene')
        sheet.append(dict(chapter=s['chapter'],start=start/RATE,out=cursor/RATE,cues=cues))
    total = cursor/RATE
    voiceover = np.zeros(cursor,dtype='float32')
    for pos,data in clips:
        voiceover[pos:pos+len(data)] = data
    wav = work/'voice.wav'
    sf.write(wav,voiceover*(.84/np.max(abs(voiceover))),RATE)
    (folder/'timing.json').write_text(json.dumps(sheet,indent=2,ensure_ascii=False)+'\n','utf8')
    captions = not journey(folder) and scenes[0].get('captions', True)
    if not captions:
        (folder/'captions.srt').unlink(missing_ok=True)
    else:
        (folder/'captions.srt').write_text('\n'.join(subs),'utf8')
    rows = ['| In | Out | Chapter | Visual |','|---|---|---|---|']
    slides = folder/'frames'
    slides.mkdir(exist_ok=True)
    for i,(s,row) in enumerate(zip(scenes,sheet)):
        row['screen'] = capture(folder,s)
        name = f'frames/{i:02}.jpg'
        still = frame(s,number,i,3,.81,'',row['screen'])
        still.save(folder/name,quality=94)
        if not i:
            still.resize((1280,720)).save(folder/'thumbnail.jpg',quality=95)
        rows.append(f'| {stamp(row["start"])} | {stamp(row["out"])} | {s["chapter"]} | [{s["kind"]}]({name}) |')
        deck.append(f'<section id="s{i}" data-part="{i}" data-cue="{html.escape(s["cues"][0])}"><img src="{name}" alt="{html.escape(s["title"])}"></section>')
    (folder/'run-sheet.md').write_text('\n'.join(rows)+'\n','utf8')
    (folder/'slides.html').write_text("""<!doctype html><meta charset="utf-8"><title>Tutti Bot</title>
<style>body{background:#0e0d12;margin:0}section{display:none}section:target{display:block}img{width:100%;height:100vh;object-fit:contain}</style>
""" + '\n'.join(deck) + """
<script>
if(!location.hash) location.hash='s0';
onkeydown=e=>{let n=Number(location.hash.slice(2))+(e.key==='ArrowRight'?1:e.key==='ArrowLeft'?-1:0);
if(document.getElementById('s'+n))location.hash='s'+n}
</script>
""",'utf8')
    if mode=='slides':
        return
    subprocess.run(['ffmpeg','-loglevel','error','-y','-i',wav,'-b:a','128k',folder/(folder.name+'.mp3')],check=True)
    tmp = work/'render.mp4'
    with encode(wav,total,tmp) as process:
        for i,(s,row) in enumerate(zip(scenes,sheet)):
            count = round((row['out']-row['start'])*FPS)
            for j in range(count):
                t = j/FPS
                caption = next((line for a,b,line in row['cues'] if a<=row['start']+t<b),'')
                im = frame(s,number,i,t,j/count,caption if captions else '',row['screen'])
                process.stdin.write(im.tobytes())
    require(process.returncode==0,'Encoder failed')
    require(tmp.stat().st_size<95*1024**2,'Size limit')
    tmp.replace(folder/(folder.name+'.mp4'))
    verify(folder, fresh=True)


if __name__=='__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('mode',choices=['check','slides','render','verify'])
    parser.add_argument('folders',type=Path,nargs='+')
    parser.add_argument('--voice',choices=['af_heart','af_bella'],default='af_heart')
    args = parser.parse_args()
    WORK.mkdir(exist_ok=True)
    for folder in args.folders:
        build(folder,args.mode,args.voice)
