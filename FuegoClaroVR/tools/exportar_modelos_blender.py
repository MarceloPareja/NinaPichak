"""Exporta mallas originales y su color de material desde Mapa.blend para Unity."""
import struct
import sys
from pathlib import Path

import bpy

NOMBRES = {"tree": "ArbolBlender", "pine": "PinoBlender", "House": "CasaBlender",
           "Well": "PozoBlender", "Barrel": "BarrilBlender"}

def rgb(material):
    if material is None:
        return (.5, .5, .5)
    if material.use_nodes:
        nodo = next((n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
        if nodo:
            return tuple(nodo.inputs["Base Color"].default_value)[:3]
    return tuple(material.diffuse_color)[:3]

def exportar(objeto, archivo):
    deps = bpy.context.evaluated_depsgraph_get()
    fuente = objeto.evaluated_get(deps)
    malla = fuente.to_mesh()
    malla.calc_loop_triangles()
    puntos = [fuente.matrix_world @ vert.co for vert in malla.vertices]
    minimos = [min(p[i] for p in puntos) for i in range(3)]
    maximos = [max(p[i] for p in puntos) for i in range(3)]
    cx, cy = [(a + b) / 2 for a, b in zip(minimos[:2], maximos[:2])]
    base = minimos[2]
    altura = maximos[2] - base
    assert altura > 0
    with archivo.open("wb") as out:
        out.write(struct.pack("<i", len(malla.loop_triangles)))
        for t in malla.loop_triangles:
            color = rgb(malla.materials[t.material_index] if malla.materials else None)
            out.write(struct.pack("<3f", *color))
            for i in reversed(t.vertices):
                x, y, z = puntos[i]
                out.write(struct.pack("<3f", (x - cx) / altura, (z - base) / altura, (y - cy) / altura))
    fuente.to_mesh_clear()
    print(archivo.name, len(puntos))

if __name__ == "__main__":
    destino = Path(sys.argv[sys.argv.index("--") + 1])
    destino.mkdir(parents=True, exist_ok=True)
    for fuente, destino_nombre in NOMBRES.items():
        exportar(bpy.data.objects[fuente], destino / (destino_nombre + ".bytes"))
