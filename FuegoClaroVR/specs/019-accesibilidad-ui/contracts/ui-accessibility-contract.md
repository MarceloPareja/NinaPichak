# Contrato de interfaz y accesibilidad visual (`019-accesibilidad-ui`)

**Feature**: `019-accesibilidad-ui` | **Date**: 2026-12-13

## 1. Contrato de escalado tipográfico y de contenedores

| Nivel / Rol visual | Modo estándar ampliado (objetivo) | Modo texto grande reforzado (objetivo) |
|--------------------|-------------------------------------|----------------------------------------|
| Piso mínimo de leyenda / nota secundaria (PC) | `>= 14 px` (+20 % a +25 % sobre `12–13 px` previos) | `>= 16 px` (+35 % a +45 % sobre base previa) |
| Piso mínimo de cuerpo / datos / botones (PC) | `>= 16 px` (+20 % a +25 % sobre `14–16 px` previos) | `>= 19–22 px` (+35 % a +45 % sobre base previa) |
| Encabezados de sección / títulos (PC) | `+20 % a +25 %` respecto al valor previo | `+35 % a +45 %` respecto al valor previo |
| Textos informativos 3D en paneles RV (`characterSize`) | `+20 % a +25 %` respecto al valor previo | `+35 % a +45 %` respecto al valor previo |
| Rótulos informativos de entorno (`SalaFC`, `BaseIntervencionFC`, `RescateFaunaFC`, `DetallesPaisaje`) | `+20 % a +25 %` respecto al valor previo | `+35 % a +45 %` respecto al valor previo |
| Contenedores y márgenes (`Rect`, alto de fila, `localScale` de paneles RV) | Crecimiento proporcional (`+20 % a +25 %` y ajuste dinámico por contenido) | Crecimiento proporcional (`+35 % a +45 %` y ajuste dinámico por contenido) |

## 2. Contrato de no superposición y área libre (PC)

- **Central de riesgos**:
  - `MarcoAtlasPC` (izquierda) y `RectFicha` (derecha) nunca deben superponerse ni cubrir `BarraAtlasPC` (centro inferior); si el ancho de pantalla es reducido, `BarraAtlasPC` y los anchos laterales se acotan proporcionalmente manteniendo el centro del mapa visible.
  - `RectFicha` ajusta su alto dinámicamente al contenido (provincia, fecha, sensor, confianza, coordenadas, agrupación o detalle de riesgo) o habilita desplazamiento interno si supera el alto disponible.
- **Operación en terreno**:
  - Panel de estado (`panel`, arriba izquierda) y minimapa (`marco`, arriba derecha): si `panel.xMax + 16 > marco.x`, el minimapa se desplaza automáticamente debajo del panel (`yMapa = panel.yMax + 10`) para evitar colisión.
  - Barra inferior (`pie`) crece verticalmente según el alto real de sus 3 líneas calculadas con la talla activa, manteniendo separación respecto a `panel` y `marco`.
  - El área central de pantalla (`>= 60 %` de la superficie útil) permanece despejada con la retícula centrada.

## 3. Contrato de paneles en Realidad Virtual (RV)

- Todos los paneles RV (`consola`, `fichaVR`, `panelOperativoVR`, `guiaMisionVR`, `panelInformeVR`, `planoVR`) escalan su soporte físico (`Cube`) y separaciones verticales de `TextMesh` al cambiar entre modo estándar ampliado y texto grande.
- Ningún texto puede sobresalir lateral ni verticalmente de su soporte físico oscuro.
- En `panelInformeVR` (ejercicio libre y misión guiada), las cadenas largas (`Logro`, `Mejora`) ajustan su salto de línea según el ancho del panel ampliado.

## 4. Contrato de activación y persistencia

- **Clave de persistencia**: `PlayerPrefs("TextoOperativoGrande")` (`0` = estándar ampliado, `1` = texto grande reforzado).
- **Puntos de activación**:
  1. Central de riesgos (PC): botón visible en el panel de la central (`Texto grande: Activado/Desactivado`).
  2. Central de riesgos (RV): botón interactivo en la consola del atlas (`Orden_TEXTO_GRANDE`).
  3. Terreno operativo (PC): tecla `V` dentro de la guía (`H`) y botón `Texto grande (V)`.
- **Efecto**: El cambio es inmediato, sin recargar la escena, y se refleja en todas las vistas PC y RV.
