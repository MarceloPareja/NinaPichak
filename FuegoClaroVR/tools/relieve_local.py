"""Empaqueta recortes locales del DEM Mapzen Terrarium para las detecciones archivadas."""
import argparse
import json
import math
import struct
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor
from functools import lru_cache
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / 'unity/Assets/Central/Resources'
ZOOM = 12
LADO = 33
RADIO = 340
METROS_TIERRA = 6378137
PIXELS = 256 * 2**ZOOM
CACHE = ROOT / '.cache/relieve-local'
CACHE.mkdir(parents=True, exist_ok=True)
REFERENCIAS = [
    {'id':'region-1','longitude':-80.44,'latitude':-1.19},
    {'id':'region-2','longitude':-78.60,'latitude':-0.57},
    {'id':'region-3','longitude':-77.79,'latitude':-1.53},
    {'id':'region-4','longitude':-90.31,'latitude':-0.747},
]

def pixel(lon, lat, x, z):
    ll = lon + math.degrees(x/(METROS_TIERRA*math.cos(math.radians(lat))))
    la = lat + math.degrees(z/METROS_TIERRA)
    return ((ll+180)/360 * PIXELS-.5, (1-math.asinh(math.tan(math.radians(la)))/math.pi)*PIXELS/2-.5)

def requeridas(p):
    x0,y0 = pixel(p['longitude'],p['latitude'],-RADIO,RADIO)
    x1,y1 = pixel(p['longitude'],p['latitude'],RADIO,-RADIO)
    return [(x,y) for x in range(math.floor(x0/256),math.floor((x1+1)/256)+1)
            for y in range(math.floor(y0/256),math.floor((y1+1)/256)+1)]

def archivo(llave):
    return CACHE / f'{llave[0]}_{llave[1]}.png'

def descargar(llave):
    p = archivo(llave)
    if p.exists():
        return llave
    for _ in range(2):
        try:
            url = f'https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{ZOOM}/{llave[0]}/{llave[1]}.png'
            with urllib.request.urlopen(url, timeout=12) as r:
                data = r.read()
            if not data.startswith(b'\x89PNG'): return None
            p.write_bytes(data)
            return llave
        except (OSError, urllib.error.URLError):
            continue
    return None

@lru_cache(maxsize=190)
def abrir(llave):
    with Image.open(archivo(llave)) as f:
        m = f.convert('RGB')
    return m.load(), m

def elevacion(x, y):
    pixels, _ = abrir((x//256,y//256))
    r,g,b = pixels[x%256,y%256]
    return r*256+g+b/256-32768

def muestra(p, x, z):
    fx,fy = pixel(p['longitude'],p['latitude'],x,z)
    i,j = math.floor(fx),math.floor(fy)
    a,b = fx-i,fy-j
    h = (elevacion(i,j)*(1-a)+elevacion(i+1,j)*a)*(1-b)+(elevacion(i,j+1)*(1-a)+elevacion(i+1,j+1)*a)*b
    return max(-32000,min(32000,round(h)))

def main():
    args = argparse.ArgumentParser()
    args.add_argument('--limite-region', type=int, default=1500)
    n = args.parse_args().limite_region
    archivo_focos = json.loads((ASSETS/'atlasFocos.json').read_text('utf8'))['data']
    focos = REFERENCIAS + [p for region in ('costa','sierra','amazonia','galapagos')
                           for p in [f for f in archivo_focos if f['region_id']==region][:n]]
    plan = [(p,requeridas(p)) for p in focos]
    tiles = sorted({t for _, tiles in plan for t in tiles})
    print(f'{len(focos)} recortes y {len(tiles)} teselas',flush=True)
    with ThreadPoolExecutor(max_workers=14) as pool:
        disponibles = {t for t in pool.map(descargar,tiles) if t is not None}
    print(f'{len(disponibles)} teselas disponibles',flush=True)
    muestras = range(LADO)
    paso = RADIO*2/(LADO-1)
    pack = struct.Struct('<'+'h'*(LADO*LADO))
    nombre = ASSETS/'relieveFocos'
    registros = []
    temporal = nombre.with_suffix('.bytes.tmp')
    with temporal.open('wb') as fp:
        for p,necesarias in sorted(plan,key=lambda item: item[0]['id']):
            if not all(t in disponibles for t in necesarias): continue
            valores = [muestra(p,i*paso-RADIO,j*paso-RADIO) for j in muestras for i in muestras]
            registros.append(p['id'])
            fp.write(pack.pack(*valores))
    temporal.replace(ASSETS/'alturasFocos.bytes')
    nombre.with_suffix('.json').write_text(json.dumps({'ids':registros},separators=(',',':')),'utf8')
    print(f'{len(registros)}/{len(focos)} disponibles sin conexión',flush=True)

if __name__=='__main__':
    main()

