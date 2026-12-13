"""Convierte los adjuntos de equipo a las mallas facetadas de Fuego Claro."""
from pathlib import Path
import struct
import sys

import bpy
from mathutils import Vector

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from exportar_modelos_blender import exportar


def helicoptero(origen, textura, destino):
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    bpy.ops.import_scene.fbx(filepath=str(origen))
    imagen = bpy.data.images.load(str(textura), check_existing=True)
    pixeles = list(imagen.pixels)
    ancho, alto = imagen.size
    eje = bpy.data.objects["Propeller_2"].matrix_world.translation
    eje_cola = bpy.data.objects["Cylinder"].matrix_world.translation

    def convertir(v):
        return ((v.y-eje.y)*.282, (v.z+9.915)*.282, (eje.x-v.x)*.282)

    for archivo, nombres, pivote in (
        ("Helicoptero", ("Copter", "Legs", "Tail_part"), (0, 0, 0)),
        ("RotorPrincipal", ("Propeller_2",), convertir(eje)),
        ("RotorCola", ("Propeller", "Cylinder"), convertir(eje_cola)),
    ):
        caras = []
        for nombre in nombres:
            obj = bpy.data.objects[nombre]
            malla = obj.data
            malla.calc_loop_triangles()
            uv = malla.uv_layers.active.data
            for cara in malla.loop_triangles:
                centro = sum((Vector(uv[i].uv) for i in cara.loops), Vector((0, 0))) / 3
                x = min(ancho - 1, max(0, int(centro.x * ancho)))
                y = min(alto - 1, max(0, int(centro.y * alto)))
                pos = (y * ancho + x) * 4
                color = pixeles[pos:pos + 3]
                vertices = [tuple(c-d for c,d in zip(convertir(obj.matrix_world @ malla.vertices[i].co), pivote))
                            for i in reversed(cara.vertices)]
                caras.append((color, vertices))
        with (destino / f"{archivo}.bytes").open("wb") as out:
            out.write(struct.pack("<i", len(caras)))
            for color, vertices in caras:
                out.write(struct.pack("<3f", *color))
                for vertice in vertices:
                    out.write(struct.pack("<3f", *vertice))
        print(archivo, len(caras), pivote)


destino, helic, tex = map(Path, sys.argv[sys.argv.index("--") + 1:])
destino.mkdir(parents=True, exist_ok=True)
for nombre, archivo in (("Pá", "Pala"), ("Enxada", "Azadon"),
                         ("Ancinho", "Rastrillo"), ("Carrinho de mao", "Carretilla")):
    objeto = next(obj for obj in bpy.data.objects if obj.name.strip() == nombre)
    exportar(objeto, destino / f"{archivo}.bytes")
helicoptero(helic, tex, destino)
