# Guía de validación rápida (`quickstart.md`): Accesibilidad visual de la UI

**Feature**: `019-accesibilidad-ui` | **Date**: 2026-12-13

## Prerrequisitos

1. Abrir el proyecto `unity/` en **Unity `6000.6.4f1`**.
2. Abrir la escena principal `Assets/Central/CentralEcuador.unity`.
3. Verificar en la consola de Unity que no existan errores ni advertencias de compilación C#.

## Escenarios de validación en Escritorio (PC)

Ejecutar en modo Play probando las resoluciones **1920×1080**, **1280×720** y una ventana estrecha (**~760×680**):

1. **Central de riesgos (modo estándar ampliado)**:
   - Verificar que títulos, filtros, paginación, leyenda de riesgo (`Bajo/Medio/Alto/Extremo`), fuente de datos, catálogo de misiones y barra inferior son claramente más grandes (cuerpo ≥ 16 px, leyendas ≥ 14 px) y no presentan cortes.
   - Seleccionar un foco y verificar en `FichaFoco` que provincia, sensor, fecha/hora local, confianza y coordenadas caben íntegramente sin superponerse con la barra inferior ni el botón `Explorar el terreno`.
   - Comprobar en la sala central que `sala.lectura` y `sala.fuente` aumentaron de tamaño y siguen legibles.
2. **Alternancia de `Texto grande` desde la Central**:
   - Pulsar el selector `Texto grande` en el panel de la central.
   - Confirmar crecimiento inmediato de textos y contenedores (+35 %–45 % respecto a la línea base original) en panel principal, barra inferior y ficha de foco, manteniendo ≥ 60 % del visor del mapa libre.
3. **Recorrido operativo en terreno (PC)**:
   - Entrar a una misión o terreno y comprobar el panel de estado (salud, oxígeno, hidratación, quemaduras, máscara), la barra inferior de guía y el minimapa con su leyenda.
   - En ventana estrecha (`< 800 px`) con `Texto grande` activo, confirmar que el minimapa no colisiona con el panel de estado ni con la barra inferior.
   - Pulsar `P` (teléfono simulado) y `H` (controles y accesibilidad), alternar `V` (`Texto grande`) y confirmar actualización inmediata y persistencia al repetir o volver al atlas.
   - Verificar en escena los rótulos 3D (`ZONA SEGURA`, `TOMA DE MANGUERA` / base, señal de sendero).
4. **Reportes de cierre (PC)**:
   - Cerrar con `E` o `Esc` (tanto en ejercicio libre como en misión guiada) y comprobar que puntaje, logros, mejoras, métricas y botones caben con desplazamiento accesible si es necesario.

## Escenarios de validación en Realidad Virtual (RV)

Ejecutar con el visor RV conectado (o simulador XR activo) en `CentralEcuador.unity`:

1. **Consola y ficha en RV**:
   - Verificar legibilidad de todos los botones de `Consola del atlas RV` y `Selector de misiones RV`, `estadoDatosVR` y `fichaVR`.
   - Apuntar con el mando derecho y activar `Texto grande` en la consola RV; comprobar que los textos y los soportes 3D crecen proporcionalmente sin desbordar los bordes.
2. **HUD, minimapa, guía y reporte en RV**:
   - Entrar a un terreno en RV, mantener agarre izquierdo para consultar el minimapa y `estadoMapaVR`, abrir el teléfono RV (stick izquierdo) y revisar `guiaMisionVR`.
   - Finalizar con `X` y validar `panelInformeVR` (general y de misión guiada): comprobar lectura cómoda sin acercar la cabeza ni obstruir las manos virtuales.
   - Medir el rendimiento en el visor elegido (sin caídas de cuadros ni tirones al abrir o alternar paneles).
