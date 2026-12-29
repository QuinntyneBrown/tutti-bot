import hashlib
import subprocess
from pathlib import Path
from functools import cache
import numpy as np
import soundfile as sf

WORK = Path('tools/video/.cache')
RATE = 24000
FPS = 24


@cache
def engine(voice):
    from kokoro_onnx import Kokoro
    hub = Path.home()/'.cache/huggingface/hub/models--onnx-community--Kokoro-82M-v1.0-ONNX/snapshots'
    model = next(p for p in hub.glob('*/onnx/model.onnx')
                 if (p.parents[1]/'voices'/f'{voice}.bin').exists())
    bank = WORK/f'{voice}.npz'
    weights = np.fromfile(model.parents[1]/'voices'/f'{voice}.bin', np.float32)
    np.savez(bank, **{voice: weights.reshape(-1, 1, 256)})
    return Kokoro(str(model), str(bank))


def speech(line, voice='af_heart', speed=1.0):
    key = hashlib.sha256((voice+'-'+str(speed)+'-'+line).encode()).hexdigest()
    wav = WORK/(key+'.wav')
    if not wav.exists():
        samples, rate = engine(voice).create(line, voice=voice, speed=speed, lang='en-us')
        if rate != RATE or np.max(abs(samples)) < .01:
            raise ValueError(line)
        sf.write(wav, samples, rate)
    return sf.read(wav, dtype='float32')[0]


def encode(wav, seconds, target):
    budget = min(6500, int(740000/seconds)-192)
    if budget < 600:
        raise ValueError('Shorten the script')
    mix = ('[1:a]aresample=48000,pan=stereo|c0=c0|c1=c0,asplit[v][key];'
           '[2:a]aresample=48000,volume=0.14,afade=in:d=0.7,'
           f'afade=out:st={seconds-1.3}:d=1.3[bed];'
           '[bed][key]sidechaincompress=threshold=0.022:ratio=5:attack=15:release=360[m];'
           '[v][m]amix=duration=first:normalize=0,alimiter=limit=0.93:level=false[a]')
    return subprocess.Popen([
        'ffmpeg','-loglevel','error','-y','-f','rawvideo','-pix_fmt','rgb24',
        '-s','1920x1080','-r',str(FPS),'-i','pipe:0','-i',str(wav),'-stream_loop','-1',
        '-i','docs/video/assets/port-of-spain.mp3','-filter_complex',mix,
        '-map','0:v','-map','[a]','-t',str(seconds),'-c:v','libx264','-preset','veryfast',
        '-crf','18','-maxrate',f'{budget}k','-bufsize',f'{budget*2}k','-pix_fmt','yuv420p',
        '-c:a','aac','-b:a','160k','-movflags','+faststart',str(target)], stdin=subprocess.PIPE)
