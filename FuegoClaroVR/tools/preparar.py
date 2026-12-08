import csv,json,math
from pathlib import Path
root=Path(__file__).resolve().parents[1]
src=root.parent/'FuegoClaro/Hackaton/data'
out=root/'unity/Assets/Central/Resources'
def pos(lon,lat):
    if lon < -85: return ((lon+90.2)*.38-1.4,(lat+.6)*.38+.12)
    return ((lon+78.4)*.36+.40,(lat+1.8)*.36)
shapes=[]
for f in json.loads((src/'regions/ecuador_provinces.geojson').read_text(encoding='utf8'))['features']:
    geom=f['geometry']
    for poly in geom['coordinates'] if geom['type']=='MultiPolygon' else [geom['coordinates']]:
        # Corte en franjas horizontales. Cada par de cruces delimita tierra, incluso con huecos.
        edges=[(pos(*a[:2]),pos(*b[:2])) for ring in poly for a,b in zip(ring,ring[1:]) if a[1]!=b[1]]
        if not edges: continue
        levels=sorted({round(v[1],7) for e in edges for v in e})
        vals=[]
        for lo,hi in zip(levels,levels[1:]):
            mid=(lo+hi)/2
            cross=[]
            for (x,y),(u,v) in edges:
                if min(y,v)<mid<max(y,v):
                    k=(u-x)/(v-y)
                    cross.append((x+k*(mid-y),x+k*(lo-y),x+k*(hi-y)))
            cross.sort()
            for a,b in zip(cross[::2],cross[1::2]):
                vals.extend(round(n,6) for n in (a[1],lo,a[2],hi,b[2],hi,b[1],lo))
        if vals: shapes.append(dict(region=f['properties']['region_id'],vertices=vals))
seen=set(); dots=[]
with (src/'processed/detections.csv').open(encoding='utf-8-sig') as h:
    for r in csv.DictReader(h):
        lon,lat=float(r['longitude']),float(r['latitude'])
        key=(round(lon*4),round(lat*4))
        if key in seen: continue
        seen.add(key)
        dots.append(dict(id=r['id'],province=r['province'],sensor=r['sensor'],region_id=r['region_id'],acq_date=r['acq_date'],longitude=lon,latitude=lat,confidence_level=r['confidence_level']))
(out/'territorio.json').write_text(json.dumps(dict(shapes=shapes),separators=(',',':')),encoding='utf8')
(out/'archivo.json').write_text(json.dumps(dict(data=dots),ensure_ascii=False),encoding='utf8')
print(len(shapes),'polígonos;',len(dots),'detecciones espaciales')
