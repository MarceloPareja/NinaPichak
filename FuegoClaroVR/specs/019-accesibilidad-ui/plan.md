# Plan de implementación: Accesibilidad visual y escalado de elementos informativos de la UI

**Branch**: `019-accesibilidad-ui` | **Date**: 2026-12-13 | **Spec**: [spec.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/spec.md)

**Input**: Feature specification from `/specs/019-accesibilidad-ui/spec.md`

## Summary

Aumentar la legibilidad y accesibilidad de todos los elementos informativos de la interfaz de usuario y rótulos del entorno en FuegoClaro VR, tanto en modo escritorio (PC) como en realidad virtual (RV). El enfoque técnico centraliza los factores de escala y métricas de diseño en un perfil de accesibilidad compartido (`PerfilEscalaUI`), eleva el tamaño base de tipografía y contenedores entre +20 % y +25 % (garantizando pisos de 16 px para cuerpo y 14 px para leyendas en escritorio), refuerza el modo de texto grande entre +35 % y +45 %, expone el selector de texto grande en la central de riesgos (PC y consola RV) además de la guía operativa en terreno, y adapta dinámicamente los márgenes, saltos de línea, desplazamiento vertical y soportes 3D de paneles RV para evitar recortes o superposiciones.

## Technical Context

**Language/Version**: C# (.NET / Unity Scripting) sobre Unity `6000.6.4f1` (`12bfff696524`)

**Primary Dependencies**: Unity Engine (`UnityEngine`, `UnityEngine.UI` / IMGUI `GUI`/`GUILayout`, `TextMesh` integrado con `LegacyRuntime.ttf`, `UnityEngine.InputSystem`, `UnityEngine.XR`)

**Storage**: `PlayerPrefs` local (`TextoOperativoGrande` para persistencia de preferencia de texto grande entre escenas y sesiones; sin base de datos)

**Testing**: Validación manual interactiva en Unity Editor (`Assets/Central/CentralEcuador.unity`) en modo escritorio (1280×720, 1920×1080 y ventana estrecha <800 px) y visor RV; compilación de scripts C# en Unity sin errores ni advertencias nuevas (no existen suites de pruebas automatizadas `*Test*.cs` en `unity/Assets`)

**Target Platform**: Windows PC (escritorio) y PC VR (OpenXR / XR `InputDevice`)

**Project Type**: Aplicación interactiva 3D/VR en Unity (clases parciales sobre `GuardiaFC` y componentes de escena en `unity/Assets/Central/`)

**Performance Goals**: Mantener fluidez de renderizado en escritorio y en el visor RV objetivo (evitando asignaciones repetidas de `GUIStyle`, texturas o materiales por cuadro al recalcular dimensiones)

**Constraints**: Preservar al menos el 60 % del área central libre de interacción; sin superposición entre panel de estado, minimapa y barra inferior o entre panel del atlas, barra de vista y ficha; conservar íntegros los datos de procedencia, fecha, sensor y confianza; mantener toda la UI y documentación en español

**Scale/Scope**: 10 scripts C# principales en `unity/Assets/Central/` (`InterfazOperativaFC.cs`, `PanelAtlas.cs`, `FichaFoco.cs`, `MinimapaEscenarioFC.cs`, `GuiaMisionGuiadaFC.cs`, `InformeMisionGuiadaFC.cs`, `ReporteEjercicioFC.cs`, `SalaFC.cs`, `BaseIntervencionFC.cs`, `RescateFaunaFC.cs`, `DetallesPaisaje.cs`, más `GuardiaFC.cs` si requiere enlace de comandos)

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

1. **Procedencia y fecha de cada detección**: CUMPLE. Los contenedores ampliados de `PanelAtlas.cs`, `FichaFoco.cs`, `SalaFC.cs` (`sala.fuente`, `sala.lectura`) y reportes preservan íntegramente fechas, sensores, procedencia y confianza mediante ajuste de línea y contenedores proporcionales sin truncamiento.
2. **Etiquetado de muestras y datos de entrenamiento**: CUMPLE / NO APLICA. No se modifican conjuntos de datos, muestras ni artefactos de entrenamiento.
3. **Compartir selección y consulta entre PC y RV**: CUMPLE. El perfil de escala (`TextoOperativoGrande`), el selector de texto grande en la central de riesgos y el escalado proporcional se comparten entre la interfaz de escritorio (IMGUI) y los paneles/consolas en RV (`TextMesh` y soportes).
4. **Medición de rendimiento en el visor elegido antes de certificar**: CUMPLE (Gate de verificación). `quickstart.md` incluye la comprobación de rendimiento y confort visual en visor RV antes de certificar la versión, y el diseño evita asignaciones por cuadro en `OnGUI` y actualizaciones de `TextMesh`.
5. **Contexto de iteraciones en español**: CUMPLE. Toda la documentación, etiquetas y comentarios nuevos permanecen en español.

## Project Structure

### Documentation (this feature)

```text
specs/019-accesibilidad-ui/
├── plan.md              # Este archivo (/speckit-plan)
├── research.md          # Fase 0: decisiones de diseño y análisis del estado actual
├── data-model.md        # Fase 1: entidades de escala y superficies informativas
├── quickstart.md        # Fase 1: guía de validación en escritorio y RV
├── contracts/           # Fase 1: contrato de escalado y layout accesible
│   └── ui-accessibility-contract.md
└── tasks.md             # Fase 2 (/speckit-tasks - no creado por /speckit-plan)
```

### Source Code (repository root)

```text
unity/Assets/Central/
├── GuardiaFC.cs                # Orquestación principal, comandos y estado compartido
├── InterfazOperativaFC.cs      # HUD operativo PC/RV, teléfono, guía de controles, estilos y preferencia TextoOperativoGrande
├── PanelAtlas.cs               # Central de riesgos PC (panel, catálogo, barra inferior) y consola atlas RV
├── FichaFoco.cs                # Ficha de detección/riesgo PC y panel de ficha RV
├── MinimapaEscenarioFC.cs      # Minimapa PC con leyenda y minimapa/estado RV
├── GuiaMisionGuiadaFC.cs       # Guía de objetivo activo de misión en PC y RV
├── InformeMisionGuiadaFC.cs    # Reporte de misión guiada en PC y RV
├── ReporteEjercicioFC.cs       # Reporte general del ejercicio en PC y RV
├── SalaFC.cs                   # Rótulos de lectura y fuente en la sala central
├── BaseIntervencionFC.cs       # Rótulos operativos en la base de equipamiento
├── RescateFaunaFC.cs           # Rótulo de zona segura del refugio
└── DetallesPaisaje.cs          # Rótulo de punto de interés en sendero
```

**Structure Decision**: Se mantiene la arquitectura existente basada en clases parciales de `GuardiaFC` y componentes ligeros en `unity/Assets/Central/`. Se introduce una estructura/ayudante centralizada de métricas de accesibilidad dentro de `InterfazOperativaFC.cs` (o archivo parcial dedicado en `unity/Assets/Central/`) consumida por todas las vistas PC, paneles RV y rótulos de escena, evitando duplicar fórmulas de escalado y garantizando coherencia inmediata al alternar el modo de texto grande.

## Complexity Tracking

No hay violaciones a la constitución que requieran justificación.
