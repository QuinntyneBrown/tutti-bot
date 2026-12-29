"""Approved narration contract for journeys 01 through 60."""
import json
import re


def journey(folder):
    return bool(re.match(r'^(0[1-9]|[1-5][0-9]|60)-', folder.name))


def check(ok, message):
    if not ok:
        raise ValueError(message)


def apply_direction(folder, script, scenes):
    if not journey(folder):
        return
    direction = json.loads((folder/'direction.json').read_text('utf8'))
    check(direction['approved'] is True and direction['scriptMd'].replace('\r\n','\n').strip() == script,
          'Unapproved narration or script drift')
    check(scenes[0].get('captions') is False, 'Journey captions must be false')
    check(any(s['kind']=='terminal' for s in scenes), 'Include a source code shot')
    check(any(s['kind']=='screen' and s.get('click') is True and
              nxt['kind']=='screen' and s['image'] != nxt['image']
              for s, nxt in zip(scenes, scenes[1:])), 'Show a click followed by a different result screen')
    lines = direction['segments']
    check(len(lines)==sum(len(s['cues']) for s in scenes), 'One segment per spoken line')
    check(len({r['id'] for r in lines})==len(lines), 'Duplicate segment ID')
    cursor = 0
    for index, scene in enumerate(scenes, 1):
        scene['directions'] = lines[cursor:cursor+len(scene['cues'])]
        cursor += len(scene['cues'])
        for number, (text, row) in enumerate(zip(scene['cues'], scene['directions']), 1):
            tag = str(row['id'])
            check((row['shot'],row['line'],row['text'])==(index,number,text), tag+' cue drift')
            check(110 <= row['pacing']['wpm'] <= 190 and row['pacing']['style'], tag+' pacing')
            check(row['emphasis'] == 'neutral' or (row['emphasis'] and row['emphasis'] in text), tag+' emphasis')
            check(all(type(row['pauses'][key]) is int and 0 <= row['pauses'][key] <= 3000
                      for key in ('beforeMs','afterMs')), tag+' pauses')
            check(row['visualCue'].strip(), tag+' missing visual cue')
            effect = row['transition']
            check(effect == {'effect':'hold','durationMs':0} or
                  (number==1 and index>1 and effect['effect']=='wipe' and
                   100<=effect['durationMs']<=400), tag+' transition')
        scene['wipe'] = scene['directions'][0]['transition']['durationMs']/1000
