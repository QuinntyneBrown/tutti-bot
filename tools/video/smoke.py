"""Offline smoke test with disposable episode inputs. Run from the repo root."""
from pathlib import Path
import json
import shutil
import tempfile
from film import build
from audio import WORK

WORK.mkdir(exist_ok=True)
with tempfile.TemporaryDirectory(dir=WORK) as tmp:
    folder = Path(tmp)/'10-proof'
    folder.mkdir()
    for image in ('10-create-dialog.png','10-profile-duplicate.png'):
        shutil.copyfile(Path('docs/video/assets/screens')/image, folder/image)
    slides = [
        dict(kind='title', title='Bot names', captions=False),
        dict(kind='screen', title='Create', image='10-create-dialog.png',
             focus=[.6,.6,1.1], note='Enter a name', click=True),
        dict(kind='screen', title='Profile', image='10-profile-duplicate.png',
             focus=[.5,.5,1.1], note='Check the name'),
        dict(kind='terminal', title='Render check', lines=['if journey(folder):']),
        dict(kind='end', title='Done')]
    lines = ['Choose a name.', 'Select create.', 'Check the result.', 'Check the code.', 'Done.']
    script = '# Proof\n' + ''.join(f'## Test {i}\n{line}\n' for i,line in enumerate(lines))
    rows = [dict(id=str(i), shot=i, line=1, text=line, emphasis='neutral' if i!=2 else 'create',
                 pacing=dict(wpm=140,style='clear'), pauses=dict(beforeMs=100,afterMs=200),
                 visualCue='Show the step', transition=dict(effect='hold',durationMs=0)
                 if i==1 else dict(effect='wipe',durationMs=300)) for i,line in enumerate(lines,1)]
    for name, content in [('README.md','# Proof'),('script.md',script),
                          ('slides.json',json.dumps(slides)),
                          ('direction.json',json.dumps(dict(approved=True,scriptMd=script,segments=rows)))]:
        (folder/name).write_text(content,encoding='utf8')
    build(folder,'render','af_heart')
    build(folder,'verify','af_heart')
    assert not (folder/'captions.srt').exists()
    timing=json.loads((folder/'timing.json').read_text())
    assert timing[0]['cues'][0][0]==.8
    for key,value in [('captions',True),('click',False)]:
        edited=json.loads(json.dumps(slides))
        edited[int(key=='click')][key]=value
        (folder/'slides.json').write_text(json.dumps(edited))
        try:
            build(folder,'check','af_heart')
        except ValueError as error:
            assert key in str(error), error
        else:
            raise AssertionError(key)
