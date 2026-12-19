# Fuego Claro · Atlas de guardia
Abrir el proyecto unity en Unity 6000.6.4f1 y reproducir Assets/Central/CentralEcuador.unity. La copia del editor conectado por MCP está en C:/Users/USER/FuegoClaro.

## Atlas
Seleccionar una región o pulsar sobre el país. En PC, usar la rueda para ampliar, arrastrar con el botón derecho para girar e inclinar y con el central para desplazar. Centrar recupera la vista regional. El menú permite recorrer la sala con WASD y regresar con Esc. En PC VR, apuntar a la botonera con el mando derecho y pulsar el gatillo. La palanca izquierda mueve al participante y la derecha gira su orientación.

Detecciones muestra todos los registros cargados para la región y el sensor seleccionados, agrupados por cercanía. Acercar el mapa separa los grupos y pulsar una baliza repetidamente recorre sus registros. El atlas consulta la API de Fuego Claro al iniciar y también desde Actualizar datos. El archivo local de NASA FIRMS está disponible mientras carga la API y cuando la API falla o solo ofrece datos de muestra. Predicción ofrece 0, 1, 3 y 7 días. Pulsar sobre el terreno consulta la probabilidad de la celda. Gris indica falta de datos.

## Terrenos
Elegir Costa, Sierra, Oriente o Insular y pulsar Mapa original. Cada región tiene un terreno circular de radio 205 m, con colisión del suelo y zona llana de práctica en el centro. WASD mueve y Shift acelera. Al cerrar el ejercicio se puede repetir, generar otra variante o volver al atlas desde el reporte.

## Datos y atribuciones
Focos MODIS y VIIRS de NASA FIRMS procesados por FuegoClaro. El archivo incluido guarda 1.500 por región. Predicción histórica inicial del 1 de diciembre de 2026, procedente de los GeoJSON del modelo FuegoClaro. Los escenarios son recreaciones regionales.

Relieve nacional elaborado con Mapzen Terrain Tiles, consultado el 2 de diciembre de 2026 en https://registry.opendata.aws/terrain-tiles/. Datos globales GMTED2010 y SRTM cortesía del U.S. Geological Survey, y ETOPO1 de la NOAA. Créditos del conjunto en https://github.com/tilezen/joerd/blob/master/docs/attribution.md. La malla de 0,03 grados sirve para el atlas nacional. Para regenerarla, instalar Pillow en Python y ejecutar tools/atlas.py con el repositorio FuegoClaro como carpeta hermana.

## Controles del atlas y entrada desde un foco
En escritorio, rueda para zoom, arrastre derecho para girar e inclinar, arrastre central para desplazar e Inicio para centrar. Cenital muestra el mapa desde arriba. La ficha se abre al seleccionar un foco en el mapa o en la lista. Entrar al nivel utiliza la región del foco. Volver al atlas desde el reporte recupera la vista de trabajo. En VR, la ficha aparece sobre la botonera y se opera con el gatillo.

## Consultas y recorrido
Pulsa Consultar datos en la mesa o usa Tab en PC. El panel contiene controles, detecciones, predicción y el acceso a la plataforma web. Al seleccionar un foco puedes seguir entrando al terreno correspondiente. Usa WASD para caminar y Shift para correr. Las balizas indican el sendero hacia el puesto de la región.


## Versión con modelos Blender
Los terrenos jugables usan elevación local y una disposición generada por semilla, con 205 m de radio. El mapa nacional conserva los datos de elevación de Mapzen Terrarium y comprime solo su representación vertical. Los árboles, el pino, la casa, los barriles y el pozo de Mapa.blend se exportan con sus materiales mediante tools/exportar_modelos_blender.py. La cámara se balancea al caminar en PC.



## Relieve por foco
Seleccionar un foco abre el recorte local del DEM centrado en sus coordenadas. Incluye 6.000 focos sin conexión y cuatro referencias regionales. Los focos nuevos solicitan teselas Mapzen. Si fallan, la pantalla identifica el relieve aproximado del atlas. Otra variante conserva el foco seleccionado. Los edificios y la vegetación se generan para el ejercicio. La elevación que aparece en el HUD se toma del DEM. La altura visible del terreno está comprimida.

Los recortes se regeneran con tools/relieve_local.py. Fuente Mapzen Terrain Tiles Terrarium con atribución en https://github.com/tilezen/joerd/blob/master/docs/attribution.md.

## Paisaje vivo

Pulsa M para mostrar u ocultar el minimapa en escritorio. En realidad virtual, mantén pulsado el agarre izquierdo para consultar el plano. El mapa indica la posición, el poblado, el sendero, el puente de Oriente y el agua.

Las crestas se modelan sobre el relieve DEM y las pendientes se adaptan para caminar. Oriente incorpora un río escénico con puente. En los focos costeros interiores se añade una bahía escénica. La pantalla identifica estos elementos y conserva la elevación original del foco.

## Bosques y fuego animado

La vegetación combina los modelos de Blender con copas, ramas, palmas, cactus y pastos generados para cada región. Los focos insulares se presentan en islas escénicas e incluyen el dato de elevación del foco. El símbolo naranja del minimapa señala el fuego de práctica. Las llamas, las brasas y el humo se animan durante el recorrido.

## Incendio dinámico y recorrido

En PC, pulsa **T** para alternar entre día, tarde y noche, **C** para cambiar el clima y **F** para encender la linterna. En realidad virtual usa el botón primario derecho para la linterna, el secundario derecho para la hora y el secundario izquierdo para el clima. Los dedos de los guantes reaccionan al gatillo y al agarre. El agarre izquierdo muestra el mapa.

El mapa indica en naranja el frente activo y sombrea los sectores consumidos. El agua y los edificios interrumpen la propagación. El ejercicio utiliza un reloj acelerado. El clima reciente se consulta en Open-Meteo a partir de las coordenadas del área, con un perfil regional cuando no hay conexión. En los edificios de varias plantas está habilitada la planta baja.

## Paisajes por foco

**Mapa original** abre la referencia de la región. Selecciona una detección y pulsa **Explorar este foco** para ver su relieve local dentro de los 205 m jugables y un panorama de hasta 48 km. El relieve intermedio puede esconder una cumbre. La vista inicial se orienta hacia un nevado cuando se distingue en el horizonte. El sendero y el poblado se generan por foco.

Los paisajes de focos toman sus colores y la densidad de vegetación de la cobertura terrestre. El hielo y la nieve se dibujan a partir de la clase cartografiada. El litoral cercano se basa en la elevación del foco y los paisajes originales conservan su ambientación de práctica. El río y el puente de Oriente siguen siendo escénicos.

El panorama está empaquetado en una rejilla de 0,003° y funciona sin conexión. Para reconstruirla ejecuta `python tools/geografia_focos.py` con NumPy, Pillow y `gdal_translate` disponibles. Elevación de [Mapzen Terrain Tiles](https://registry.opendata.aws/terrain-tiles/) y cobertura de [ESA WorldCover 2021 v200](https://doi.org/10.5281/zenodo.7254221), derivados remuestreados para Unity. © ESA WorldCover project 2021, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Créditos de elevación en [Tilezen](https://github.com/tilezen/joerd/blob/master/docs/attribution.md).

## Control del incendio

En PC, pulsa **1** para la manguera o **2** para la pala. Apunta y mantén pulsado el clic izquierdo. En realidad virtual, usa el agarre derecho para cambiar de herramienta y el gatillo derecho para usarla. El agarre izquierdo abre el mapa. Las líneas celestes del minimapa son zanjas.

Con la pala, apunta al suelo cerca de ti y mantén pulsado hasta completar el tramo previsualizado. Construye en tierra firme libre de construcciones, senderos y llamas. Puedes unir tramos por sus extremos. El agua enfría las celdas activas y deja humedad temporal.

El reporte aparece cuando se completan el control del frente y los rescates, o al pulsar **E** o **Esc** en PC y **X** en RV. Puedes repetir el mismo ejercicio desde el reporte. **R** abre el reporte y permite iniciar otra variante.

## Rescate animal

Los puntos amarillos del minimapa indican los animales y el rombo verde indica el refugio. Acércate, apunta hacia un animal y pulsa **Q** en escritorio o el **gatillo izquierdo** en RV para recogerlo. Lleva un animal a la vez y usa el mismo control dentro del refugio para entregarlo. Las herramientas esperan hasta que tengas las manos libres.

Los animales caminan y emiten sonidos posicionales. Huyen cuando detectan el frente de incendio. En PC verás los brazos sosteniendo al animal. En RV lo sostienes junto al guante izquierdo y puedes acercar el derecho para apoyarlo. El reporte cuenta la entrega cuando el animal toca suelo dentro del refugio.

### Operación de respuesta

- **G** interactúa con el equipo al apuntar desde cerca. Dentro de la base se recoge la pala, se coloca la mascarilla y se bebe agua. La manguera se conecta en la toma exterior. **1** y **2** cambian de herramienta y el clic sostenido la usa.
- **P** abre el teléfono. **Enter** confirma el aviso simulado al 911. El helicóptero demora en llegar y vuelve a recargar si quedan sectores activos.
- **H** abre la guía y sus ajustes. **V** cambia el tamaño del texto y **K** reduce el movimiento de cámara. **M** muestra u oculta el mapa. **E** abre el reporte.
- En RV, pulsa la palanca derecha para usar un suministro y la izquierda para abrir el teléfono. El gatillo derecho confirma el aviso. El agarre izquierdo abre el mapa y el estado.

Los medidores de salud, oxígeno, quemaduras, hidratación y temperatura local pertenecen a la simulación. La base usa modelos exportados de `Ferramentas de fazenda.blend` y el helicóptero se exportó de `low-poly-helicopter.zip` con su paleta original.

### Misiones guiadas

Desde la central, abre **Misiones** o pulsa **J**. En RV, apunta a **Misiones** en la consola y usa el gatillo para elegir un ejercicio. Costa trabaja el control del acceso con la manguera. Sierra combina preparación y rescate. Oriente incorpora el cortafuego. Galápagos incluye un mirador y el rescate prioritario de la tortuga.

El rombo del minimapa sigue el destino activo. En RV, mantén el agarre izquierdo para abrir el mapa. El reporte resume los objetivos, las entregas y la exposición, y propone una mejora para el siguiente intento. **E** o **Esc** en escritorio y **X** en RV permiten cerrar antes con un reporte parcial.

En **Atlas**, elige región y capa, y pulsa una baliza para abrir su ficha. En PC, usa la rueda para acercar y arrastra con el botón derecho para girar. La barra con **Cenital** y **Centrar** permite recuperar el encuadre con un clic.

De los 100 puntos del ejercicio, el rescate aporta hasta 20 por entregas y 5 por traslados con escasa exposición directa al frente. El resto se distribuye entre control del fuego (40), uso del agua (15) y zanjas (20).
