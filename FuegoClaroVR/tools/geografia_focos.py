"""Empaqueta elevación Mapzen y cobertura ESA WorldCover 2021 para todos los focos de Ecuador.

Requiere NumPy, Pillow y gdal_translate en PATH. Las descargas se guardan en .cache.
"""
from concurrent.futures import ThreadPoolExecutor
from functools import partial
from pathlib import Path
import gzip
import math
import os
import struct
import subprocess
import urllib.error
import urllib.request

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
CACHE = ROOT / ".cache" / "geografia"
RESOURCES = ROOT / "unity" / "Assets" / "Central" / "Resources"
ZOOM = 9
MUNDO = 256 << ZOOM
PASO = 0.003
TESSELAS = 1000
ZONAS = {
    "GeografiaContinente": (-82.05, -6.0, -73.65, 2.7),
    "GeografiaGalapagos": (-93.15, -2.7, -87.3, 2.7),
}
MAPZEN = "https://s3.amazonaws.com/elevation-tiles-prod/terrarium"
WORLDCOVER = "https://esa-worldcover.s3.eu-central-1.amazonaws.com/v200/2021/map"


def descargar_elevacion(llave):
    x, y = llave
    archivo = CACHE / f"dem-{ZOOM}-{x}-{y}.png"
    if not archivo.is_file():
        for intento in range(3):
            try:
                with urllib.request.urlopen(f"{MAPZEN}/{ZOOM}/{x}/{y}.png", timeout=25) as r:
                    datos = r.read()
                archivo.write_bytes(datos)
                break
            except OSError:
                if intento == 2:
                    raise
    with Image.open(archivo) as fuente:
        rgb = np.asarray(fuente.convert("RGB"), dtype=np.int32)
    altura = rgb[:, :, 0] * 256 + rgb[:, :, 1] + (rgb[:, :, 2] >= 128) - 32768
    return llave, altura.astype("<i2")


def descargar_cobertura(llave, gdal):
    lon, lat = llave
    nombre = f"{'N' if lat >= 0 else 'S'}{abs(lat):02d}{'E' if lon >= 0 else 'W'}{abs(lon):03d}"
    archivo = CACHE / f"cobertura-{nombre}.png"
    mar = CACHE / f"cobertura-{nombre}-sin-tierra"
    if mar.exists():
        return llave, None
    url = f"{WORLDCOVER}/ESA_WorldCover_10m_2021_v200_{nombre}_Map.tif"
    if not archivo.is_file():
        try:
            with urllib.request.urlopen(urllib.request.Request(url, method="HEAD"), timeout=25):
                pass
        except urllib.error.HTTPError as error:
            if error.code not in (403, 404):
                raise
            # El inventario de ESA omite las teselas compuestas por océano.
            mar.touch()
            return llave, None
        temporal = archivo.with_stem(archivo.stem + "-parcial")
        entorno = dict(os.environ, GDAL_DISABLE_READDIR_ON_OPEN="EMPTY_DIR",
                       GDAL_HTTP_MAX_RETRY="3", GDAL_HTTP_TIMEOUT="35")
        subprocess.run([gdal, "-q", "-of", "PNG", "-outsize", str(TESSELAS), str(TESSELAS),
                        "/vsicurl/" + url, str(temporal)],
                       env=entorno, check=True, capture_output=True)
        temporal.replace(archivo)
    with Image.open(archivo) as fuente:
        clases = np.asarray(fuente, dtype=np.uint8)
    if clases.shape != (TESSELAS, TESSELAS):
        raise ValueError(f"Cobertura inesperada en {nombre}: {clases.shape}")
    return llave, clases


def grilla(oeste, sur, este, norte):
    x = oeste + np.arange(round((este - oeste) / PASO) + 1) * PASO
    y = sur + np.arange(round((norte - sur) / PASO) + 1) * PASO
    return x, y


def indices_elevacion(x, y):
    px = np.rint((x + 180) / 360 * MUNDO - .5).astype(int)
    py = np.rint((1 - np.arcsinh(np.tan(np.radians(y))) / math.pi) * MUNDO / 2 - .5).astype(int)
    return px, py


def componer(x, y, teselas_dem, teselas_cover):
    px, py = indices_elevacion(x, y)
    alturas = np.zeros((len(y), len(x)), dtype="<i2")
    clases = np.zeros_like(alturas, dtype=np.uint8)
    for tx in np.unique(px // 256):
        cols = np.flatnonzero(px // 256 == tx)
        for ty in np.unique(py // 256):
            filas = np.flatnonzero(py // 256 == ty)
            alturas[np.ix_(filas, cols)] = teselas_dem[(tx, ty)][np.ix_(py[filas] % 256, px[cols] % 256)]
    lon = np.floor(x / 3 + 1e-9).astype(int) * 3
    lat = np.floor(y / 3 + 1e-9).astype(int) * 3
    cx = np.clip(((x - lon) * TESSELAS / 3).astype(int), 0, TESSELAS - 1)
    cy = np.clip(((lat + 3 - y) * TESSELAS / 3).astype(int), 0, TESSELAS - 1)
    for tx in np.unique(lon):
        cols = np.flatnonzero(lon == tx)
        for ty in np.unique(lat):
            imagen = teselas_cover[(tx, ty)]
            if imagen is not None:
                filas = np.flatnonzero(lat == ty)
                clases[np.ix_(filas, cols)] = imagen[np.ix_(cy[filas], cx[cols])]
    return alturas, clases


def main():
    CACHE.mkdir(parents=True, exist_ok=True)
    grillas = {nombre: grilla(*limites) for nombre, limites in ZONAS.items()}
    llaves_dem, llaves_cover = set(), set()
    for x, y in grillas.values():
        px, py = indices_elevacion(x, y)
        llaves_dem.update((a, b) for a in np.unique(px // 256) for b in np.unique(py // 256))
        llaves_cover.update((a, b) for a in range(math.floor(x[0] / 3) * 3, math.floor(x[-1] / 3) * 3 + 1, 3)
                             for b in range(math.floor(y[0] / 3) * 3, math.floor(y[-1] / 3) * 3 + 1, 3))
    print(f"Descargando {len(llaves_dem)} teselas de elevación y consultando {len(llaves_cover)} de cobertura", flush=True)
    with ThreadPoolExecutor(12) as ejecutor, ThreadPoolExecutor(6) as ejecutor_cover:
        peticiones = [ejecutor.submit(descargar_elevacion, llave) for llave in sorted(llaves_dem)]
        coberturas = dict(ejecutor_cover.map(partial(descargar_cobertura, gdal="gdal_translate"), sorted(llaves_cover)))
        alturas = dict(peticion.result() for peticion in peticiones)
    for nombre, (x, y) in grillas.items():
        dem, cover = componer(x, y, alturas, coberturas)
        # El panorama representa la superficie marina, ya que la batimetría no es visible.
        np.maximum(dem, 0, out=dem)
        cabecera = struct.pack("<4sIIfff", b"FCG1", len(x), len(y), x[0], y[0], PASO)
        mapa = cabecera + dem.tobytes(order="C") + cover.tobytes(order="C")
        destino = RESOURCES / f"{nombre}.bytes"
        destino.write_bytes(gzip.compress(mapa, compresslevel=6, mtime=0))
        print(nombre, destino.stat().st_size, "bytes", "clases", np.unique(cover).tolist(), flush=True)


if __name__ == "__main__":
    try:
        main()
    except subprocess.CalledProcessError as error:
        print(error.stderr.decode(errors="replace"), flush=True)
        raise

