# Modelo de datos: Accesibilidad visual de la UI

**Feature**: `019-accesibilidad-ui` | **Date**: 2026-12-13

## Entidades

### 1. Perfil de escala de accesibilidad (`PerfilEscalaUI`)

Configuración global compartida entre escritorio (PC) y realidad virtual (RV) que determina la escala tipográfica y dimensional activa.

| Atributo | Tipo / Dominio | Descripción | Regla de validación |
|----------|----------------|-------------|---------------------|
| `letrasGrandes` | Booleano | Indica si el modo de texto grande reforzado está activo. | Persistido en `PlayerPrefs("TextoOperativoGrande")` (`0` o `1`); por defecto `false` (`0`). |
| `factorTipografia` | Flotante | Multiplicador aplicado respecto a la línea base previa (`1.22` en estándar ampliado; `1.40` en texto grande). | Estándar entre `1.20` y `1.25`; texto grande entre `1.35` y `1.45`. |
| `factorContenedor` | Flotante | Multiplicador aplicado a anchos, altos, márgenes internos y espaciado de filas/paneles. | Debe ser `>= factorTipografia` o calculado por contenido para evitar desbordamientos. |
| `pisoCuerpoPC` | Entero (px) | Tamaño mínimo permitido para texto principal/cuerpo en escritorio. | `>= 16` en estándar ampliado; `>= 19` en texto grande. |
| `pisoLeyendaPC` | Entero (px) | Tamaño mínimo permitido para leyendas, notas secundarias y pies en escritorio. | `>= 14` en estándar ampliado; `>= 16` en texto grande. |

**Transiciones de estado**:
- `Estándar ampliado` (`letrasGrandes = false`) ⇄ `Texto grande reforzado` (`letrasGrandes = true`)
  - Disparadores:
    - Tecla `V` o botón `Texto grande (V)` en pantalla de controles en terreno (`InterfazOperativaFC`).
    - Botón `Texto grande` en el panel de la central de riesgos en escritorio (`PanelAtlas`).
    - Botón `Orden_TEXTO_GRANDE` en la consola del atlas en RV (`PanelAtlas`).
  - Efecto inmediato: actualiza `PlayerPrefs`, recalcula estilos/rectángulos en escritorio en el siguiente cuadro `OnGUI` y reescala los paneles RV y rótulos activos sin reiniciar escena.

---

### 2. Superficie informativa de interfaz (`SuperficieInformativaUI`)

Representa cada panel o bloque visual que presenta información al usuario y debe adaptarse al `PerfilEscalaUI`.

| Superficie | Modo PC | Modo RV | Datos críticos protegidos (`FR-009`) |
|------------|---------|---------|--------------------------------------|
| Central de riesgos / Atlas (`PanelAtlas`) | `MarcoAtlasPC`, catálogo de misiones y `BarraAtlasPC` | `Consola del atlas RV` (`consola`, `controlesVR`, `selectorMisionesVR`, `estadoDatosVR`) | Región, capa activa, fecha de predicción/detección, conteo de detecciones, paginación y fuente. |
| Ficha de foco o riesgo (`FichaFoco`) | `RectFicha` | `fichaVR` (`textoFichaVR`, `accesoFichaVR`) | Provincia, sensor, fecha, hora local, nivel de confianza, coordenadas y agrupamiento. |
| Estado operativo en terreno (`InterfazOperativaFC`) | `panel` superior izquierdo + barras + `pie` inferior | `panelOperativoVR` (`textoOperativoVR`) | Región, sectores activos, temperatura local, salud, oxígeno, hidratación, quemaduras, máscara y alertas. |
| Guía de misión activa (`GuiaMisionGuiadaFC`) | Incluida en `pie` inferior | `guiaMisionVR` (`textoMisionVR`) | Título de misión, instrucción actual, rumbo/distancia y estado de objetivo. |
| Minimapa y leyenda (`MinimapaEscenarioFC`) | `marco` superior derecho + leyenda de símbolos | `planoVR` + `estadoMapaVR` | Posición, norte, objetivo, frente activo, zanjas, animales, refugio, base y atajos. |
| Pantallas modales operativas (`InterfazOperativaFC`) | Teléfono simulado (`911`) y Guía de controles/accesibilidad | Integrado en `panelOperativoVR` (modo teléfono) | Estado de apoyo aéreo, instrucciones de control y selectores de accesibilidad. |
| Reportes finales (`ReporteEjercicioFC`, `InformeMisionGuiadaFC`) | `DibujarInforme` / `DibujarInformeMision` | `panelInformeVR` (título, datos, logro, mejora, exposición, pie) | Calificación `/ 100`, estado, tiempo, métricas de control/agua/zanjas/rescate, logro y mejora. |

**Reglas de integridad espacial**:
- Toda superficie PC limita su ancho a `<= Screen.width - margenExterior` y su alto a `<= Screen.height - margenExterior`, habilitando `ScrollView` si el contenido excede el alto máximo disponible.
- El conjunto de superficies activas simultáneamente (`panel` + `marco` minimapa + `pie`; o `MarcoAtlasPC` + `BarraAtlasPC` + `RectFicha`) nunca debe intersecarse (`!a.Overlaps(b)`), reservando `>= 60 %` de la pantalla libre para la zona central de interacción.

---

### 3. Rótulo informativo de entorno (`RotuloEntorno3D`)

Textos tridimensionales ubicados en la sala central o en el escenario operativo que comunican estado o señalización espacial.

| Elemento | Origen en código | Escalado aplicado |
|----------|------------------|-------------------|
| Lectura y fuente de la sala central | `SalaFC.lectura`, `SalaFC.fuente` (ajustados en `PanelAtlas.Marco()`) | Aumenta `characterSize` en +20 %–25 % en base y +35 %–45 % en texto grande sin reducir la lectura por debajo del umbral previo. |
| Señales de base de equipamiento | `BaseIntervencionFC.RotuloOperativo` | Aumenta `characterSize` en proporción al perfil activo al construir la base. |
| Letrero de zona segura | `RescateFaunaFC` (`ZONA SEGURA`) | Aumenta `characterSize` en proporción al perfil activo manteniendo legibilidad a distancia media. |
| Punto de interés en sendero | `DetallesPaisaje` (`PuntoDeInteres`) | Aumenta `characterSize` en proporción al perfil activo sin invadir el paso del sendero. |
