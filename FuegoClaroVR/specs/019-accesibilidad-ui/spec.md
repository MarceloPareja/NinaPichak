# Especificación de funcionalidad: Accesibilidad visual y escalado de elementos informativos de la UI

**Feature Branch**: `019-accesibilidad-ui`

**Created**: 2026-12-13

**Status**: Draft

**Input**: User description: "Modifica los elementos informativos de la UI para aumentar el nivel de accesibilidad, aumentando el tamaño de letras y el de contenidos."

## Clarifications

### Session 2026-12-13

- Q: ¿Qué elementos informativos deben incluirse dentro del alcance de ampliación de la interfaz (UI)? → A: Paneles y pantallas de interfaz (central/atlas, ficha, estado operativo, minimapa, teléfono, guía, reportes y consolas/paneles equivalentes en RV) más los rótulos informativos del entorno (lectura/estado en sala central, señales de zona segura, base de equipamiento y puntos de interés).
- Q: ¿Qué nivel de ampliación de tamaño se espera para la tipografía y sus contenedores en el modo estándar y en el modo de texto grande? → A: Aumento moderado en base (+20 % a +25 %, mínimo 16 px en cuerpo y 14 px en leyendas en escritorio) y reforzado en texto grande (+35 % a +45 %), con crecimiento proporcional de paneles.
- Q: ¿Desde qué vistas debe poder activarse o desactivarse el modo de texto grande? → A: Exponer el selector en la central de riesgos (escritorio y consola RV) además de la pantalla de controles en terreno.

## Escenarios de usuario y pruebas *(obligatorio)*

### Historia de usuario 1 - Lectura cómoda en escritorio y RV en todos los paneles informativos (Prioridad: P1)

Como participante en escritorio o realidad virtual, necesito que todos los textos y contenedores informativos de la central de riesgos y del recorrido operativo tengan un tamaño mayor y mejor espaciado desde el primer momento, para leer instrucciones, métricas, alertas y datos de cada detección sin forzar la vista ni acercarme en exceso a la pantalla o a los paneles virtuales.

**Por qué esta prioridad**: Aumentar la legibilidad base en toda la interfaz resuelve la barrera principal de accesibilidad para cualquier usuario, tanto en pantalla de escritorio como en visor de realidad virtual, y habilita el uso inmediato de la aplicación sin configuraciones previas.

**Prueba independiente**: Puede comprobarse de forma independiente recorriendo la central de riesgos (atlas, catálogo de misiones, ficha de foco y barra de control) y entrando a un ejercicio operativo (panel de estado, minimapa, guía inferior, teléfono, guía de controles y reporte final) en escritorio y en RV, verificando que todas las tipografías y sus contenedores son visiblemente más amplios y legibles sin recortes.

**Escenarios de aceptación**:

1. **Dado que** el participante abre la central de riesgos en escritorio o en realidad virtual, **Cuando** observa el panel principal del atlas, el catálogo de misiones, la barra de navegación y la ficha de un foco o de riesgo estimado, **Entonces** los títulos, textos descriptivos, datos de procedencia y botones se muestran con tipografía ampliada y dentro de contenedores dimensionados para contener todo el texto sin cortes ni superposiciones.
2. **Dado que** el participante se encuentra dentro de un terreno en escritorio o realidad virtual, **Cuando** consulta el estado del ejercicio, la guía de objetivo activo, las alertas de riesgo y la leyenda del minimapa, **Entonces** cada cifra, barra de estado, icono de leyenda y mensaje operativo resulta legible de un vistazo y sus bloques informativos cuentan con márgenes internos y dimensiones ampliadas proporcionalmente.
3. **Dado que** el participante finaliza o cierra un ejercicio, **Cuando** se muestra el reporte del ejercicio o el reporte de misión guiada en escritorio o RV, **Entonces** el puntaje, las métricas de desempeño, los logros, las mejoras sugeridas y los controles de cierre se presentan en un contenedor ampliado con tipografía clara y separación suficiente entre secciones.

---

### Historia de usuario 2 - Modo de texto grande reforzado y coherente en toda la experiencia (Prioridad: P2)

Como usuario con necesidades mayores de accesibilidad visual, necesito que al activar la opción de texto grande, el aumento de tamaño de letra y de contenedores se aplique de forma consistente no solo en la operación en terreno, sino también en las vistas informativas principales y de reporte, tanto en escritorio como en realidad virtual.

**Por qué esta prioridad**: Actualmente el ajuste de accesibilidad de texto afecta principalmente a una parte de las vistas operativas en escritorio; extenderlo y reforzarlo de forma homogénea garantiza una experiencia inclusiva continua de principio a fin y cumple el principio de paridad entre PC y RV.

**Prueba independiente**: Puede probarse activando la preferencia de texto grande desde la central de riesgos (escritorio o consola RV) o desde los controles de accesibilidad en terreno, navegando por la central, el terreno y los reportes en PC y RV, y comprobando que la preferencia se conserva entre vistas y que el incremento de tamaño se refleja de manera uniforme en textos y contenedores.

**Escenarios de aceptación**:

1. **Dado que** el participante activa el modo de texto grande desde la central de riesgos (escritorio o consola RV) o desde la pantalla de controles y accesibilidad en terreno, **Cuando** permanece en la central, regresa al ejercicio, abre el minimapa, consulta el teléfono simulado o accede al reporte final, **Entonces** todos los textos informativos y sus paneles correspondientes crecen de forma coordinada, evitando que los textos se salgan del borde o invadan otras áreas de la pantalla.
2. **Dado que** el participante cambia entre la central de riesgos y el terreno operativo, o entre sesiones de escritorio y RV, **Cuando** la preferencia de texto grande está activa, **Entonces** la configuración persiste y se aplica de manera uniforme en todas las pantallas informativas disponibles en el modo activo.

---

### Historia de usuario 3 - Preservación del área visual y legibilidad en resoluciones estrechas o distancias de RV (Prioridad: P3)

Como participante que usa pantallas compactas, ventanas reducidas o visor de realidad virtual, necesito que el crecimiento de los paneles y textos respete los márgenes de pantalla y mantenga despejado el centro de visión, para seguir identificando focos en el mapa y actuar sobre el incendio sin obstrucciones.

**Por qué esta prioridad**: Ampliar textos y contenidos sin controlar proporciones y límites provocaría solapamientos en ventanas pequeñas o bloqueo del campo visual en RV; mantener el equilibrio visual asegura que la accesibilidad no degrade la usabilidad operativa.

**Prueba independiente**: Puede verificarse probando la interfaz en una resolución de ventana estrecha en escritorio y en posición estándar de lectura en RV, comprobando que los paneles no se superponen entre sí, mantienen desplazamiento cuando el contenido excede el alto disponible y dejan libre la zona central de interacción.

**Escenarios de aceptación**:

1. **Dado que** el usuario ejecuta la aplicación en una ventana de escritorio de ancho o alto reducido, **Cuando** los paneles informativos están visibles con tamaño estándar ampliado o con texto grande, **Entonces** los contenedores se ajustan dentro de los límites visibles de la pantalla, reorganizan o habilitan desplazamiento vertical cuando es necesario y no se superponen entre panel de estado, minimapa y barra inferior.
2. **Dado que** el usuario consulta un panel informativo en realidad virtual (consola del atlas, ficha del foco, panel operativo, minimapa o reporte), **Cuando** el texto y el panel crecen para mejorar la legibilidad, **Entonces** el contenido se mantiene íntegramente dentro de la superficie del panel virtual y conserva una distancia y escala que permiten leer sin obstruir el entorno de acción.

---

### Casos límite

- ¿Qué ocurre cuando un nombre de provincia, un mensaje de estado de datos o una recomendación de mejora del reporte es más largo de lo habitual al usar tipografía ampliada? El contenido debe ajustarse mediante salto de línea automático o desplazamiento dentro de su contenedor sin truncar información crítica (como fecha, sensor, confianza o calificación).
- ¿Qué ocurre cuando el minimapa y el panel de estado coinciden en una pantalla de escritorio estrecha con texto grande? El diseño debe evitar que el minimapa cubra el panel de estado o la barra inferior, desplazando o ajustando las posiciones y tamaños límite de forma segura.
- ¿Qué ocurre cuando el usuario alterna repetidamente entre tamaño estándar ampliado y texto grande durante una misma sesión? Todos los estilos y dimensiones dependientes deben actualizarse de inmediato sin requerir reiniciar el nivel ni dejar paneles desalineados.
- ¿Qué ocurre con los rótulos informativos breves sobre el entorno (por ejemplo, indicadores de zona segura, puntos de interés o lecturas de sala)? Su tamaño debe ser suficiente para leerse a la distancia prevista de uso sin distorsionar el entorno escénico.

## Requisitos *(obligatorio)*

### Requisitos funcionales

- **FR-001**: El sistema DEBE incrementar el tamaño base de la tipografía entre un +20 % y un +25 % respecto a la configuración previa en todos los elementos informativos de la interfaz (encabezados, etiquetas secundarias, valores numéricos, leyendas, alertas, descripciones, botones y textos de ayuda) y en los rótulos informativos del entorno (lectura/estado en sala central, señales de zona segura, base de equipamiento y puntos de interés), priorizando la legibilidad en escritorio y realidad virtual.
- **FR-002**: El sistema DEBE incrementar proporcionalmente las dimensiones de los contenedores asociados a los elementos informativos (paneles del atlas, ficha de foco/riesgo, panel de estado del ejercicio, barra inferior de guía, minimapa, pantallas de teléfono y controles, reportes de ejercicio y misión, y paneles equivalentes en RV), acompañando el escalado base (+20 % a +25 %) y el escalado de texto grande (+35 % a +45 %) en relleno interno, altura de fila y espaciado entre líneas.
- **FR-003**: El sistema DEBE garantizar en escritorio un tamaño mínimo de 16 px para textos principales/cuerpo y de 14 px para leyendas o notas secundarias en modo estándar ampliado, manteniendo clara la jerarquía visual entre títulos, datos principales y notas secundarias.
- **FR-004**: El sistema DEBE garantizar que todos los paneles en realidad virtual amplíen la escala efectiva de su tipografía y la superficie de sus soportes físicos virtuales en proporción, evitando desbordamientos respecto a los bordes del panel.
- **FR-005**: El sistema DEBE extender y reforzar el modo de texto grande existente para alcanzar un incremento de entre +35 % y +45 % respecto a la configuración previa, exponiendo su selector tanto en la central de riesgos (escritorio y consola RV) como en la pantalla de controles en terreno, y aplicándolo de manera consistente a todas las vistas informativas en escritorio y realidad virtual (central/atlas, ficha de foco, operación en terreno, minimapa, pantallas modales y reportes).
- **FR-006**: El sistema DEBE conservar la persistencia de la preferencia de texto grande entre cambios de escena, repeticiones de ejercicio y sesiones consecutivas.
- **FR-007**: El sistema DEBE adaptar automáticamente los contenedores cuando el contenido textual exceda el área disponible, mediante ajuste de línea, crecimiento controlado dentro de los límites de pantalla o desplazamiento vertical accesible.
- **FR-008**: El sistema DEBE mantener libres de superposición los distintos bloques informativos simultáneos en pantalla (por ejemplo, panel de estado, minimapa y barra inferior durante el ejercicio; o panel del atlas, barra de vista y ficha de foco en la central), incluso en resoluciones estrechas o con el modo de texto grande activo.
- **FR-009**: El sistema DEBE conservar intactos todos los datos informativos exigidos por el dominio (procedencia y fecha de detecciones, sensor, coordenadas, nivel de confianza, métricas de evaluación, logros y recomendaciones) sin omitir ni abreviar información relevante para ganar espacio.
- **FR-010**: El sistema DEBE mantener la paridad funcional e informativa entre el modo de escritorio y el modo de realidad virtual al aplicar los nuevos tamaños de texto y contenido.

### Entidades clave

- **Superficie informativa de interfaz**: Cada bloque o panel dedicado a presentar información al participante (paneles de la central, ficha de detección/riesgo, panel de estado operativo, guía de misión, minimapa con leyenda, pantallas de teléfono y guía de controles, y reportes finales), definido por su jerarquía de textos, área contenedora, márgenes y comportamiento ante contenido extenso.
- **Perfil de escala de accesibilidad**: Configuración visual activa (estándar ampliado o texto grande reforzado) que determina simultáneamente la escala tipográfica y el factor de crecimiento de contenedores en escritorio y realidad virtual.

## Criterios de éxito *(obligatorio)*

### Resultados medibles

- **SC-001**: El 100 % de los elementos informativos de texto de la interfaz en escritorio y RV cumplen el incremento objetivo (+20 % a +25 % en modo estándar con pisos de 16 px cuerpo / 14 px leyenda en escritorio, y +35 % a +45 % en modo de texto grande) sin presentar ningún texto recortado, truncado ni superpuesto en pruebas de recorrido completo (central, foco, terreno, minimapa, teléfono, guía y reportes).
- **SC-002**: Ningún contenedor informativo presenta desbordamiento de texto fuera de sus bordes ni colisión visual con otro panel activo en resoluciones estándar de escritorio (1280×720 y 1920×1080) ni en la vista de visor RV, tanto en modo estándar ampliado como en modo de texto grande.
- **SC-003**: El área central de interacción (visor del mapa en la central y retícula/campo visual central durante el recorrido en terreno) permanece libre de obstrucción en al menos un 60 % de la superficie útil de pantalla cuando los paneles operativos están visibles.
- **SC-004**: El usuario puede activar o desactivar el modo de texto grande en una única interacción desde la central de riesgos (escritorio y consola RV) o desde la pantalla de controles en terreno y comprobar el cambio reflejado de forma inmediata en el 100 % de los paneles informativos visibles tras cerrar o navegar entre vistas.
- **SC-005**: Los usuarios de prueba identifican sin dificultad datos clave (nivel de confianza, fecha de detección, porcentaje de salud/oxígeno/hidratación, objetivo activo y calificación final) a distancia normal de lectura en escritorio y en visor RV, alcanzando al menos un 90 % de lectura correcta al primer vistazo en validación manual.

## Suposiciones

- El incremento se aplica tanto al tamaño base predeterminado de los elementos informativos y sus contenedores como al modo de texto grande ya existente, de modo que ambos niveles ofrezcan mayor accesibilidad visual manteniendo una diferencia clara cuando se activa el modo de texto grande.
- Los textos y contenedores en realidad virtual escalan proporcionalmente en su espacio tridimensional para mantener legibilidad equivalente a la de escritorio sin invadir la zona de maniobra de las manos virtuales.
- El alcance incluye todos los elementos informativos de la interfaz de usuario (textos, etiquetas, leyendas, barras de estado, fichas, botones de navegación/información y paneles contenedores en escritorio y RV) así como los rótulos informativos del entorno (lectura/estado en la sala central, señales de zona segura, base de equipamiento y puntos de interés); no modifica mecánicas de simulación, modelos 3D del escenario ni el flujo de misiones.
- Se mantiene el idioma español en toda la interfaz, etiquetas y documentación conforme a los principios del proyecto.
