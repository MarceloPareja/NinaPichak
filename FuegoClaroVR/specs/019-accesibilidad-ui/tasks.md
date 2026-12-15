# Tareas: Accesibilidad visual y escalado de elementos informativos de la UI

**Input**: Documentos de diseño en `/specs/019-accesibilidad-ui/`
**Prerequisites**: [plan.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/plan.md), [spec.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/spec.md), [research.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/research.md), [data-model.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/data-model.md), [ui-accessibility-contract.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/contracts/ui-accessibility-contract.md)

**Tests**: No se solicitaron pruebas unitarias automatizadas en la especificación; la verificación se realiza mediante compilación en Unity y los escenarios de [quickstart.md](file:///c:/Users/marpa/Documents/NinaPichak/FuegoClaroVR/specs/019-accesibilidad-ui/quickstart.md).

**Organization**: Tareas agrupadas por historia de usuario para permitir implementación y validación independientes.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Puede ejecutarse en paralelo (archivos distintos, sin dependencias incompletas)
- **[Story]**: Historia de usuario asociada (`US1`, `US2`, `US3`)
- Todas las tareas incluyen rutas exactas de archivo

---

## Phase 1: Setup (Infraestructura compartida)

**Purpose**: Verificar estado inicial del proyecto Unity antes de aplicar cambios.

- [X] T001 Verificar compilación inicial sin errores y apertura de `unity/Assets/Central/CentralEcuador.unity` en Unity `6000.6.4f1`

---

## Phase 2: Foundational (Prerrequisitos bloqueantes)

**Purpose**: Definir el perfil centralizado de escala y la persistencia compartida antes de modificar cualquier superficie de UI.

**⚠️ CRITICAL**: Ninguna historia de usuario debe implementarse hasta completar esta fase.

- [X] T002 Implementar `PerfilEscalaUI` (`factorTipografia` entre `1.20` y `1.25` en estándar ampliado y `1.35`–`1.45` en texto grande, `factorContenedor`, `pisoCuerpoPC >= 16` px, `pisoLeyendaPC >= 14` px, ayudantes `TallaUI`, `EscalaTextoVR` y caché de `GUIStyle`) en `unity/Assets/Central/InterfazOperativaFC.cs`
- [X] T003 Conectar lectura/escritura de `PlayerPrefs("TextoOperativoGrande")` (`0` o `1`) y el disparador compartido de actualización inmediata entre escritorio y RV en `unity/Assets/Central/InterfazOperativaFC.cs` y `unity/Assets/Central/GuardiaFC.cs`

**Checkpoint**: Base de escalado y persistencia lista para las historias de usuario.

---

## Phase 3: User Story 1 - Lectura cómoda en escritorio y RV en todos los paneles informativos (Priority: P1) 🎯 MVP

**Goal**: Elevar el tamaño base de letras y contenedores en todas las superficies informativas (PC y RV) y rótulos de escena entre `+20 %` y `+25 %` (con pisos de `16 px` cuerpo y `14 px` leyenda en escritorio) sin recortes.

**Independent Test**: Recorrer central de riesgos, ficha de foco/riesgo, terreno operativo (estado, minimapa, guía inferior, teléfono, controles) y reportes finales en PC y RV en modo estándar ampliado, comprobando legibilidad superior sin textos truncados.

- [X] T004 [P] [US1] Ampliar tipografía base (`+20 % a +25 %`, pisos `>= 16 px` cuerpo y `>= 14 px` leyenda), dimensiones de `MarcoAtlasPC`, `BarraAtlasPC`, catálogo de misiones y escala base de `Consola del atlas RV` (`consola`, `controlesVR`, `selectorMisionesVR`, `estadoDatosVR`) en `unity/Assets/Central/PanelAtlas.cs`
- [X] T005 [P] [US1] Ampliar tipografía base (`+20 % a +25 %`), dimensiones de `RectFicha` y escala de `fichaVR` (`textoFichaVR`, `accesoFichaVR` y soporte físico) manteniendo íntegros provincia, sensor, fecha/hora local, confianza y coordenadas en `unity/Assets/Central/FichaFoco.cs`
- [X] T006 [P] [US1] Ampliar tipografía base (`+20 % a +25 %`), alturas de fila, barras de estado, `pie` inferior, pantallas de teléfono y controles y `panelOperativoVR` en `unity/Assets/Central/InterfazOperativaFC.cs`
- [X] T007 [P] [US1] Ampliar tipografía base de la leyenda del minimapa (`>= 14 px` en escritorio), dimensiones proporcionales de `marco` y escala de `estadoMapaVR` / `planoVR` en `unity/Assets/Central/MinimapaEscenarioFC.cs`
- [X] T008 [P] [US1] Ampliar tipografía base (`+20 % a +25 %`) y soporte físico 3D de `guiaMisionVR` (`textoMisionVR`) en `unity/Assets/Central/GuiaMisionGuiadaFC.cs`
- [X] T009 [P] [US1] Ampliar tipografía base (`+20 % a +25 %`), contenedores PC y paneles RV (`panelInformeVR`) preservando calificación, métricas, logros y mejoras en `unity/Assets/Central/ReporteEjercicioFC.cs` y `unity/Assets/Central/InformeMisionGuiadaFC.cs`
- [X] T010 [US1] Ampliar en `+20 % a +25 %` los rótulos de lectura y fuente de la sala central (`sala.lectura`, `sala.fuente`) en `unity/Assets/Central/PanelAtlas.cs` y `unity/Assets/Central/SalaFC.cs` (depende de T004)
- [X] T011 [P] [US1] Ampliar en `+20 % a +25 %` los rótulos operativos de la base (`RotuloOperativo`, `TOMA DE MANGUERA`) en `unity/Assets/Central/BaseIntervencionFC.cs`
- [X] T012 [P] [US1] Ampliar en `+20 % a +25 %` el letrero de `ZONA SEGURA` en `unity/Assets/Central/RescateFaunaFC.cs`
- [X] T013 [P] [US1] Ampliar en `+20 % a +25 %` la señal de punto de interés del sendero (`Señal del sendero`) en `unity/Assets/Central/DetallesPaisaje.cs`

**Checkpoint**: User Story 1 completa y verificable de forma independiente (MVP funcional).

---

## Phase 4: User Story 2 - Modo de texto grande reforzado y coherente en toda la experiencia (Priority: P2)

**Goal**: Extender el modo de texto grande (`+35 % a +45 %`, pisos `>= 19 px` cuerpo / `>= 16 px` leyenda) a todas las vistas PC y RV, exponiendo su selector en la central de riesgos (PC y consola RV) además de la pantalla de controles en terreno.

**Independent Test**: Activar/desactivar `Texto grande` desde la central (PC o consola RV) y desde la guía en terreno (`H`/`V`), verificando persistencia y reescalado inmediato en todas las vistas y reportes sin reiniciar escena.

- [X] T014 [US2] Exponer el selector `Texto grande` en el panel PC de la central de riesgos y el botón `Orden_TEXTO_GRANDE` en la consola RV conectando el comando en `unity/Assets/Central/PanelAtlas.cs` y `unity/Assets/Central/GuardiaFC.cs`
- [X] T015 [US2] Aplicar el factor de texto grande reforzado (`+35 % a +45 %`, pisos `>= 19 px` cuerpo / `>= 16 px` leyenda) y reescalado proporcional de contenedores y soportes RV en `unity/Assets/Central/PanelAtlas.cs` y `unity/Assets/Central/FichaFoco.cs` (depende de T014)
- [X] T016 [P] [US2] Aplicar el factor de texto grande reforzado (`+35 % a +45 %`) y reescalado proporcional en `unity/Assets/Central/InterfazOperativaFC.cs`, `unity/Assets/Central/MinimapaEscenarioFC.cs` y `unity/Assets/Central/GuiaMisionGuiadaFC.cs`
- [X] T017 [P] [US2] Aplicar el factor de texto grande reforzado (`+35 % a +45 %`) en `unity/Assets/Central/ReporteEjercicioFC.cs` y `unity/Assets/Central/InformeMisionGuiadaFC.cs`
- [X] T018 [US2] Implementar actualización inmediata en vivo de paneles RV (`consola`, `fichaVR`, `panelOperativoVR`, `guiaMisionVR`, `panelInformeVR`, `planoVR`) y rótulos de sala al alternar `letrasGrandes` en `unity/Assets/Central/GuardiaFC.cs` y `unity/Assets/Central/InterfazOperativaFC.cs` (depende de T014, T015, T016, T017)

**Checkpoint**: User Stories 1 y 2 operativas de forma coherente en PC y RV.

---

## Phase 5: User Story 3 - Preservación del área visual y legibilidad en resoluciones estrechas o distancias de RV (Priority: P3)

**Goal**: Evitar superposiciones, recortes o invasión del centro de visión en resoluciones estrechas (`< 800 px`), `1280×720`, `1920×1080` y visor RV, manteniendo al menos el `60 %` del área central libre.

**Independent Test**: Probar ambos modos (estándar ampliado y texto grande) en `1920×1080`, `1280×720`, ventana estrecha (`~760×680`) y visor RV, comprobando `0` solapamientos, `0` textos recortados y centro despejado.

- [X] T019 [P] [US3] Implementar ajuste dinámico de altura (`CalcHeight`), `wordWrap` y desplazamiento vertical (`ScrollView`) en `MarcoAtlasPC` y `RectFicha` evitando solapamiento con `BarraAtlasPC` en `unity/Assets/Central/PanelAtlas.cs` y `unity/Assets/Central/FichaFoco.cs`
- [X] T020 [P] [US3] Implementar detección de colisión entre panel de estado y minimapa (`panel.xMax + 16 > marco.x` → `yMapa = panel.yMax + 10`) y altura adaptable del `pie` inferior preservando `>= 60 %` de área central libre en `unity/Assets/Central/InterfazOperativaFC.cs` y `unity/Assets/Central/MinimapaEscenarioFC.cs`
- [X] T021 [P] [US3] Ajustar salto de línea (`PartirInformeVR`), espaciado vertical y escala/distancia relativa de los paneles RV para mantener todo el contenido dentro de sus soportes sin obstruir las manos virtuales en `unity/Assets/Central/InformeMisionGuiadaFC.cs`, `unity/Assets/Central/ReporteEjercicioFC.cs` y `unity/Assets/Central/GuiaMisionGuiadaFC.cs`

**Checkpoint**: Todas las historias de usuario cumplen los criterios de no solapamiento y legibilidad.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Optimización y validación integral previa a certificación.

- [X] T022 Revisar que no existan asignaciones por cuadro de `GUIStyle`, texturas o materiales en `OnGUI` ni en actualización de paneles RV en `unity/Assets/Central/PanelAtlas.cs` y `unity/Assets/Central/InterfazOperativaFC.cs`
- [ ] T023 Ejecutar la validación completa de `specs/019-accesibilidad-ui/quickstart.md` en PC (`1920×1080`, `1280×720`, ventana estrecha) y en visor RV midiendo rendimiento antes de certificar *(pendiente de ejecución interactiva en Unity Editor / visor RV)*

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Sin dependencias; inicia de inmediato.
- **Foundational (Phase 2)**: Depende de Phase 1; bloquea las fases `US1`, `US2` y `US3`.
- **User Story 1 (Phase 3)**: Depende de Phase 2.
- **User Story 2 (Phase 4)**: Depende de Phase 2 (y se apoya en la estructura base de US1).
- **User Story 3 (Phase 5)**: Depende de US1 y US2 para ajustar límites finales sobre las tallas definitivas.
- **Polish (Phase 6)**: Depende de completar las historias de usuario deseadas.

### Parallel Opportunities

- **US1**: `T004`, `T005`, `T006`, `T007`, `T008`, `T009`, `T011`, `T012`, `T013` operan en archivos distintos y pueden ejecutarse en paralelo tras `T003`.
- **US2**: `T016` y `T017` pueden ejecutarse en paralelo tras `T014`.
- **US3**: `T019`, `T020` y `T021` operan en grupos de archivos disjuntos y pueden ejecutarse en paralelo.

---

## Parallel Example: User Story 1

```text
# Lanzar en paralelo los ajustes de superficies principales tras T003:
T004 [P] [US1] PanelAtlas.cs
T005 [P] [US1] FichaFoco.cs
T006 [P] [US1] InterfazOperativaFC.cs
T007 [P] [US1] MinimapaEscenarioFC.cs
T008 [P] [US1] GuiaMisionGuiadaFC.cs
T009 [P] [US1] ReporteEjercicioFC.cs + InformeMisionGuiadaFC.cs
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Completar Phase 1 (Setup) y Phase 2 (Foundational: `T002`–`T003`).
2. Completar Phase 3 (User Story 1: `T004`–`T013`).
3. **Validar MVP**: Verificar legibilidad base ampliada en central, foco, terreno, minimapa, reportes y rótulos 3D en PC y RV.

### Incremental Delivery

1. Setup + Foundational → Perfil de escala compartido listo.
2. Añadir US1 → Legibilidad base ampliada en toda la UI (MVP).
3. Añadir US2 → Modo de texto grande reforzado y selector accesible en Central (PC/RV) y Terreno.
4. Añadir US3 → Garantía de cero solapamientos en resoluciones estrechas y confort visual en RV.
5. Polish → Auditoría de estilos/rendimiento y validación final con `quickstart.md`.

---

## Phase 7: Convergence

- [X] T024 Escalar el aviso de carga `cargandoTerreno` (`mensajeTerreno`) en `unity/Assets/Central/PanelAtlas.cs` usando `TallaCuerpoUI` y `EscalaContenedorUI` para cumplir pisos y ampliación de tipografía y contenedor per FR-001 y FR-003 (partial)
- [X] T025 Calcular dinámicamente con `CalcHeight` la altura de cada línea de la barra inferior `pie` en `unity/Assets/Central/InterfazOperativaFC.cs` cuando el texto se ajuste a varias líneas en ventanas estrechas o con texto grande per FR-007 y FR-008 (partial)
