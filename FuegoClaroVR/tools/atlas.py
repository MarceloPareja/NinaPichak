"""Construye un atlas sin conexión con Terrarium, polígonos y predicciones de FuegoClaro."""
import csv, json, math, struct, urllib.request
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from PIL import Image, ImageDraw
root=Path(__file__).resolve().parents[1]
data=root.parent/'FuegoClaro/Hackaton/data'
out=root/'unity/Assets/Central/Resources'
cache=root/'.cache/atlas'
cache.mkdir(exist_ok=True,parents=True)
ids=['costa','sierra','amazonia','galapagos']
geo=json.loads((data/'regions/ecuador_provinces.geojson').read_text('utf8'))
def tile(x,y):
    a=(x+180)/360*32768
    b=(1-math.asinh(math.tan(math.radians(y)))/math.pi)*16384
    return int(a),int(b)
def load(key):
    x,y=key
    path=cache/f'{x}-{y}.png'
    if not path.exists():
        raw=urllib.request.urlopen(f'https://s3.amazonaws.com/elevation-tiles-prod/terrarium/7/{x}/{y}.png',timeout=25).read()
        path.write_bytes(raw)
    return key,Image.open(path).convert('RGB')
for name,west,south,w,h in [('continente',-81.2,-5.2,225,234),('islas',-92.15,-1.65,118,118)]:
    step=.03
    mask=Image.new('L',(w,h))
    draw=ImageDraw.Draw(mask)
    for f in geo['features']:
        prop=f['properties']
        if (prop['region_id']=='galapagos')!=(name=='islas'): continue
        g=f['geometry']
        for poly in g['coordinates'] if g['type']=='MultiPolygon' else [g['coordinates']]:
            for i,ring in enumerate(poly):
                draw.polygon([((x-west)/step,(y-south)/step) for x,y in ring],fill=0 if i else ids.index(prop['region_id'])+1)
    samples=[tile(west+x*step,south+y*step) for y in range(h) for x in range(w)]
    keys={(a//256,b//256) for a,b in samples}
    with ThreadPoolExecutor(5) as pool: images=dict(pool.map(load,keys))
    with (out/(name+'.bytes')).open('wb') as dst:
        dst.write(struct.pack('<iifff',w,h,west,south,step))
        for i,(a,b) in enumerate(samples):
            r,g,blue=images[(a//256,b//256)].getpixel((a%256,b%256))
            dst.write(struct.pack('<hB',max(0,round(r*256+g+blue/256-32768)),mask.getpixel((i%w,i//w))))
    print(name,len(keys),flush=True)
pred=[]
for days in [0,1,3,7]:
    raw=json.loads((data/f'processed/susceptibility/latest-h{days}.geojson').read_text('utf8'))
    pred.append(dict(days=days,cells=[dict(lon=p['longitude'],lat=p['latitude'],p=p['probability'],level=p['risk_level'],province=p['province']) for f in raw['features'] if (p:=f['properties'])['probability'] is not None],date=raw['features'][0]['properties']['prediction_date'],version=raw['features'][0]['properties']['model_version']))
(out/'predicciones.json').write_text(json.dumps(dict(layers=pred),separators=(',',':'),ensure_ascii=False),'utf8')
rows={k:[] for k in ids}
with (data/'processed/detections.csv').open(encoding='utf-8-sig') as fp:
    for d in csv.DictReader(fp):
        k=d['region_id']
        if k not in rows:continue
        rows[k].append({n:d[n] for n in ['id','province','sensor','region_id','acq_date','confidence_level','acq_time_local','frp']}|{n:float(d[n]) for n in ['longitude','latitude']})
records=[v for group in rows.values() for v in sorted(group,key=lambda d:(d['acq_date'],d['acq_time_local'],d['id']),reverse=True)[:1500]]
(out/'atlasFocos.json').write_text(json.dumps(dict(data=records),ensure_ascii=False,separators=(',',':')),'utf8')
print(len(records),[len(s['cells']) for s in pred])
