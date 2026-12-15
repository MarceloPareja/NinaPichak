# Investigación y decisiones técnicas: Accesibilidad visual de la UI

**Feature**: `019-accesibilidad-ui` | **Date**: 2026-12-13

## Resumen del estado actual observado

A partir de la inspección directa de `unity/Assets/Central/*.cs`:

1. **Preferencia parcial (`letrasGrandes`)**:
   - Actualmente `InterfazOperativaFC.cs` almacena `letrasGrandes` en `PlayerPrefs("TextoOperativoGrande")`.
   - Solo impacta parcialmente el HUD operativo en terreno (`InterfazOperativaFC.cs`), la leyenda del minimapa (`MinimapaEscenarioFC.cs`: `14` vs `12`), y las líneas de cuerpo de `ReporteEjercicioFC.cs` / `InformeMisionGuiadaFC.cs` (`18` vs `15`).
   - No afecta `PanelAtlas.cs` (tamaños fijos `12`–`25`), `FichaFoco.cs` (tamaños fijos `13`–`23`), ni los paneles 3D en realidad virtual (`TextMesh` con `characterSize` fijo).
2. **Tamaños base actuales por debajo del umbral de comodidad**:
   - En escritorio: leyendas de riesgo (`12`), notas/paginación/pie de barra (`13`), etiquetas secundarias (`14`), títulos de sección (`15`).
   - En RV: `textoOperativoVR` (`.0098f`), `estadoMapaVR` (`.0102f`), `textoMisionVR` (`.0104f`), `datosInformeVR` (`.0109f` / `.0097f`), `logroMisionVR`/`mejoraMisionVR` (`.0085f`), `estadoDatosVR` (`.011f`).
   - En escena 3D: `BaseIntervencionFC` (`.015f`), `DetallesPaisaje` (`.048f`), `RescateFaunaFC` (`.065f`), `SalaFC` (`lectura` y `fuente` reducidos en `PanelAtlas.Marco()` por `*.77f` y `*.83f`).
3. **Contenedores con altura o ancho fijo en escritorio y RV**:
   - `PanelAtlas.cs`: `AnchoPanel` entre `239` y `315`, `BarraAtlasPC` de `490×82`, `Etiqueta` crea un `new GUIStyle` por llamada.
   - `FichaFoco.cs`: `RectFicha` con altura fija `278` o `187`, sin scroll ni ajuste dinámico si la provincia o notas hacen salto de línea.
   - `InterfazOperativaFC.cs`: `DibujarOperacion` usa `EscribirOperacion` con `Rect` de altura fija (`29`, `23`, `22`) y `pie` de altura `88`/`96`; si la fuente crece a +35–45 %, las líneas de 22–23 px recortarían el texto verticalmente si no se recalculan alturas y anchuras.
   - `MinimapaEscenarioFC.cs`: `yMapa` cambia a `222` cuando `Screen.width < (letrasGrandes ? 622 : 592)`, pero con paneles más anchos/altos en modo estándar ampliado y texto grande, el umbral debe recalcularse respecto al ancho real del panel de estado + lado del minimapa para evitar colisiones.
   - Paneles RV (`panelOperativoVR`, `fichaVR`, `consola`, `guiaMisionVR`, `panelInformeVR`, `planoVR`): las cajas de fondo (`Cube`) tienen escalas fijas; al crecer `characterSize` en +20–25 % y +35–45 %, las cajas deben escalarse y reposicionar sus hijos verticalmente en proporción.

## Decisiones técnicas

### Decisión 1: Centralizar métricas de escala en `GuardiaFC` (perfil compartido PC/RV)
- **Decision**: Definir propiedades y ayudantes compartidos en la clase parcial `GuardiaFC` (por ejemplo, `EscalaBaseUI`, `FactorTextoGrande`, `TallaUI(int basePrevia)`, `EscalaTextoVR(float basePrevia)`, `MargenPanelUI`) que calculen de forma determinista el tamaño de fuente en escritorio y el `characterSize` en RV a partir del tamaño previo y del estado `letrasGrandes`.
- **Rationale**: Evita constantes dispersas e incoherentes entre los 8 archivos parciales de UI, garantiza que activar/desactivar `letrasGrandes` actualice inmediatamente PC y RV sin reiniciar la escena, y cumple exactamente con los rangos +20 %–25 % (estándar) y +35 %–45 % (texto grande) con pisos de 16 px (cuerpo) y 14 px (leyenda).
- **Alternatives considered**:
  - *Ajustar números mágicos independientemente en cada archivo*: Rechazado por alto riesgo de inconsistencia entre pantallas y dificultad de mantener la relación entre texto y contenedor.
  - *Migrar toda la UI de escritorio a uGUI/UIToolkit*: Rechazado porque rompe la arquitectura ligera existente sin prefabs y excede el alcance de accesibilidad visual.

### Decisión 2: Selector de texto grande accesible desde Central (PC y RV) y Terreno (PC)
- **Decision**: Añadir el botón/comando de alternancia `Texto grande` en `PanelAtlas.cs` tanto en la vista PC (parte inferior del panel de la central) como en la consola RV (`Orden_TEXTO_GRANDE`), manteniendo `Texto grande (V)` en `InterfazOperativaFC.cs` y actualizando el rótulo del botón dinámicamente al cambiar el estado. Al cambiar `letrasGrandes`, recalcular en vivo las escalas de los paneles RV activos (`consola`, `fichaVR`, `panelOperativoVR`, `guiaMisionVR`, `panelInformeVR`, `planoVR`) y de los rótulos de sala/escena.
- **Rationale**: Cumple `FR-005` y la aclaración Q3: el usuario puede configurar accesibilidad antes de entrar a un ejercicio y también en modo RV, manteniendo persistencia vía `PlayerPrefs("TextoOperativoGrande")`.
- **Alternatives considered**:
  - *Solo en pantalla de controles PC*: Descartado por decisión explícita del usuario en `/speckit-clarify`.

### Decisión 3: Crecimiento proporcional y layout sin recorte ni superposición
- **Decision**:
  - En escritorio: recalcular dinámicamente alturas de fila (`fila`), altos de paneles (`panel`, `pie`, `RectFicha`, `MarcoAtlasPC`, `BarraAtlasPC`, `marco` del minimapa, modales y reportes) en función de `TallaUI(...)`; sustituir alturas fijas que puedan envolver texto largo por `GUILayout` con `wordWrap = true` o cálculo explícito de `CalcHeight`, y ajustar el umbral de desplazamiento vertical del minimapa (`yMapa`) en función del ancho real ocupado por el panel de estado (`panel.xMax`) más el ancho del minimapa (`marco.width`).
  - En RV: escalar el soporte de fondo (`localScale`) y espaciado vertical de los `TextMesh` proporcionalmente al factor activo, manteniendo el anclaje relativo a la vista (`sala.vista`) o consola para no invadir el centro de visión ni las manos virtuales.
  - En rótulos 3D del entorno (`SalaFC`, `BaseIntervencionFC`, `RescateFaunaFC`, `DetallesPaisaje`): aplicar el incremento base (+20 %–25 %) de forma directa en su creación y permitir refuerzo cuando `TextoOperativoGrande` esté activo al construir el nivel o actualizar la sala.
- **Rationale**: Garantiza `SC-001`, `SC-002` y `SC-003` (0 recortes, 0 solapamientos en 1280×720 y 1920×1080, ≥60 % de área central libre).
- **Alternatives considered**:
  - *Escalar `GUI.matrix` globalmente*: Descartado porque desenfoca fuentes/bordes, rompe coordenadas de ratón (`SobrePanel`) y puede sacar paneles fuera de pantalla en 1280×720 o ventanas estrechas.

### Decisión 4: Optimización de estilos IMGUI
- **Decision**: Cachear o reutilizar `GUIStyle` por variante (tamaño/color/negrita) en `PanelAtlas`/`InterfazOperativaFC` en lugar de instanciar `new GUIStyle` en cada etiqueta por cuadro, y actualizar `TextMesh.characterSize` solo cuando cambia el perfil o al construir el panel.
- **Rationale**: Cumple la restricción de rendimiento en RV y escritorio sin generar presión sobre el recolector de basura en `OnGUI`.
