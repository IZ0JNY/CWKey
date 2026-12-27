# CWKey — Manual del usuario

**Decodificador CW, skimmer y manipulador para SunSDR (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 / IC-7300 (USB), Yaesu FTDX10 (USB) y Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Versión 1.2 · Desarrollado por IZ0JNY con IC8TEM · Decodificación DeepCW de e04 · Soporte de Hermes Lite 2 / Thetis: YO7SY · Licencia GNU GPL 3.0 · <https://www.iz0jny.it/cwkey/> · <https://github.com/IZ0JNY/CWKey>

![CWKey en modo Decodificar](manual/es/v07-decode.png)

<div class="toc" markdown="1">

**Índice**

**Parte 1 — Primeros pasos**

1. Qué es CWKey y novedades de la 1.2
2. Instalación
3. Primer arranque: bienvenida, idioma, contribución
4. Conectar una SunSDR con ExpertSDR3 (TCI)
5. Conectar una SunSDR MB1 (TCI + CAT para el amplificador SPE)
6. Conectar una FlexRadio (SmartSDR)
7. Conectar un Icom IC-7610 o IC-7760 (USB)
8. Conectar un Hermes Lite 2, ANAN o Red Pitaya con Thetis (TCI)
9. La ventana de CWKey de un vistazo

**Parte 2 — Modos de trabajo**

10. Modo Decodificar: escuchar y decodificar una estación
11. Modo Skimmer: toda la banda de un vistazo
12. Modo Pile Up: trabajar un DX en split
13. Modo Contest: Intro, macros de concurso y números de serie
14. DX Alert: aviso cuando aparece un DX
15. Transmitir y macros
16. Log QSO, Log4OM y DX cluster

**Parte 3 — Configuración, radio por radio**

17. Configuración para SunSDR con ExpertSDR3 (TCI)
18. Configuración para SunSDR MB1
19. Configuración para FlexRadio (SmartSDR)
20. Configuración para Icom IC-7610 / IC-7760

**Parte 4 — Más**

21. Ventana transparente, color de fondo y zoom
22. Atajos y ratón
23. Problemas frecuentes
24. Informar de un problema y enviar el archivo de log
25. Contribución voluntaria
26. Conectar un Yaesu FTDX10 (USB, CAT)
27. Conectar un Icom IC-7300 (USB)
28. Varias copias de CWKey en el mismo PC

</div>

<div class="pb"></div>

## El desarrollo de CWKey termina aquí

![El desarrollo de CWKey termina aquí](manual/es/v12-fine.png)

Con la versión 1.2, el desarrollo público de CWKey termina aquí. Las peticiones han sido muchas, pero el tiempo y las contribuciones son pocos.

CWKey ya está completo y funciona, y seguirá funcionando tal como está. El código fuente es libre (GNU GPL 3.0) en GitHub: quien quiera puede tomarlo y continuar el desarrollo.

Quien esté interesado en nuevos desarrollos y soporte puede escribir al autor: ivan@iz0jny.it

Un sincero agradecimiento a los donantes que han contribuido: **Antonio I0NUM · Claudio IK0ZIO · Jabi EA2ARU · Franco I1FQH · Yasu JI0VIF**

73 y buenos DX, Ivan IZ0JNY

*Esta ventana aparece una vez, la primera vez que se abre la 1.2, también a quien actualiza desde la 1.1.*

<div class="pb"></div>

# Parte 1 — Primeros pasos

## 1. Qué es CWKey y novedades de la 1.2

CWKey es un programa ligero para CW. Desde la versión 0.8 es **un solo programa para cuatro tipos de radio**:

- radios **SunSDR** (SunSDR2 DX, PRO, QRP) con **ExpertSDR3**, conectadas por **TCI**;
- la **SunSDR MB1**, conectada por TCI como las demás SunSDR, más un **puerto CAT Kenwood** en un puerto serie para el amplificador (por ejemplo **SPE Expert 1K / 1.5K**);
- **FlexRadio series 6000 y 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 y Aurora) con **SmartSDR v3 o v4**, conectadas por la red con la **API de SmartSDR**;
- los **Icom IC-7610** e **IC-7760**, conectados con **dos cables USB**: **CI-V** para frecuencia, modo y macros, y la toma **IQ** (USB 3.0) para la decodificación y el skimmer.

Hasta la 0.6.5 la MB1 tenía un programa aparte (CWKeyMB1). Ahora basta con elegir la radio en la ventana de bienvenida o en **⚙ › Conexión**.

Sin cables de audio, tarjetas de sonido virtuales ni programas intermedios. En una sola ventana, que puede quedar transparente sobre el panorama de la radio, tienes:

- la **decodificación** de la señal que escuchas, con la red neuronal **DeepCW** o con el decodificador clásico;
- una **cascada horizontal** con las letras bajo las marcas y los indicativos junto a las señales;
- el **skimmer**, que decodifica a la vez todas las señales CW de la banda visible (48, 96 o 192 kHz);
- el **manipulador** con 16 macros normales y 16 macros de concurso;
- tres modos de trabajo que se activan con un botón: **Pile Up**, **Contest** y **DX Alert**;
- **spots** de los indicativos y de los «599» directamente en el panorama de ExpertSDR3 o SmartSDR (con los Icom los spots se quedan solo en CWKey);
- **Log QSO** hacia Log4OM y a un archivo ADIF.

CWKey **nunca cambia por su cuenta tu frecuencia de recepción**: la radio solo se mueve cuando tú lo pides (clic en la cascada o en el skimmer, XIT, AFC).

### Novedades de la 1.2

- **Yaesu FTDX10** con un solo cable USB: CAT, decodificación con el audio de la radio y macros con el keyer de la radio (capítulo 26).
- **Icom IC-7300** con un solo cable USB: CI-V, decodificación con el audio de la radio, panorama del scope de la radio y macros (capítulo 27).
- **Hermes Lite 2 / ANAN / Red Pitaya con Thetis** y **otros programas con servidor TCI** (capítulo 8).
- **Botón SPLIT** junto a XIT y, con el split activado, una **línea roja** bajo la frecuencia con la frecuencia de transmisión y el desplazamiento UP/DOWN (capítulo 12).
- Al conectar, CWKey **pone la radio en CW** por sí solo, una vez, con todas las radios.
- **Tarjeta de sonido** a elegir para FTDX10 e IC-7300: en automático CWKey toma la «USB Audio CODEC» de la radio aunque el PC tenga otras tarjetas «CODEC».
- **Varias copias de CWKey en el mismo PC**, cada una con sus ajustes y su puerto de spots; el puerto de spots puede abrirse **también a los otros PC de la red** (capítulo 28).
- **Icom IC-7610 / IC-7760 en Windows**: si falta el controlador IQ de Icom, una ventana explica qué instalar y abre la página correcta. **En Mac** la biblioteca FTDI para el IQ ya va dentro de CWKey.
- **Log detallado** para pruebas, en ⚙ › Log y actualizaciones (capítulo 24).
- Interfaz y manual también en **rumano** (YO7SY).
- **Yasu JI0VIF** se une a los donantes.

### Novedades de la 1.1

- **Mac**: CWKey ya no se cierra al arrancar en los Mac Apple Silicon con macOS 27. Las ventanas (⚙ Configuración, ©, DX Alert, QSO) se abren delante aunque el 📌 esté activado, y en la barra de menús vuelve a aparecer el nombre «CWKey».
- **SunSDR**: el receptor en ⚙ se numera 1 o 2, como en ExpertSDR3 (antes 0 o 1). Si ya habías elegido un receptor, sigue siendo el mismo.
- **SunSDR MB1**: con «Envío automático» el CAT envía la frecuencia de transmisión continuamente (con split o XIT la del VFO B) (cada medio segundo y enseguida en cada cambio), como espera el amplificador.
- **Licencias**: el archivo THIRD-PARTY-NOTICES.txt incluye el texto completo de las licencias de los componentes, entre ellas la licencia MIT de DeepCW (e04).

### Novedades de la 1.0

| Novedad | Dónde | Capítulo |
|---|---|---|
| **Seis idiomas**: italiano, inglés, español, francés, ruso y alemán, elegidos solos según el idioma del sistema | ⚙ › Estación › Idioma | 3, 16–19 |
| **LED «Conectado»** y **modelo de la radio** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) bajo Conectar / Desconectar | arriba a la izquierda | 8 |
| **SunSDR**: casilla «Permitir que CWKey mueva el centro del panorama»: arrastrando la franja del skimmer se mueve el centro de ExpertSDR3, el VFO no cambia | ⚙ › Skimmer y spots | 16–19 |
| **IC-7610**: el puerto COM se encuentra enseguida, también con las radios que antes perdían respuestas | ⚙ › Conexión | 7 |
| **Donantes** también en la ventana de bienvenida; la lista se actualiza sola desde GitHub, sin nueva versión | ventana de bienvenida, © | 3, 24 |

### Novedades de la 0.9 y la 0.9.1

| Novedad | Dónde | Capítulo |
|---|---|---|
| **Botón 599**: activa o desactiva las flechas del último y penúltimo 599, los spots 599 y el análisis de los 599 | fila bajo la cascada, junto a Contest | 11 |
| **Icom**: con la banda **Sub** seleccionada en la radio la línea verde se queda en Main y la roja sigue a Sub | franja sobre la cascada | 7 |
| **Icom**: el skimmer ya no se vacía al mover el VFO; el panorama se queda quieto mientras el VFO siga dentro | Skimmer | 7 |
| **Icom**: en split la línea roja **B TX** está en la frecuencia de transmisión leída de la radio | franja sobre la cascada | 7 |
| **IC-7760**: se encuentra aunque otra dirección CI-V responda en el mismo puerto COM | ⚙ › Conexión | 7 |
| **Skimmer**: oculta las filas de ruido leídas como letras al azar (muchos `*`, solo E I T S H) | Skimmer | 16–19 |
| **Log**: un archivo por arranque, con indicativo, radio, fecha y hora en el nombre | ⚙ › Log y actualizaciones | 23 |
| **Donantes**: la lista de quienes han contribuido, en los créditos y en la ventana de contribución | © | 24 |

### Novedades de la 0.8

| Novedad | Dónde | Capítulo |
|---|---|---|
| **Icom IC-7610** e **IC-7760**: decodificación, skimmer y macros con dos cables USB, sin HDSDR y sin cables de audio | ⚙ › Conexión › Tipo de radio | 7 |
| CWKey encuentra solo el puerto COM y reconoce el modelo por la dirección CI-V (98h IC-7610, B2h IC-7760) | ⚙ › Conexión › Puerto USB: Automático | 7 |
| **Flex: dos operadores en la misma radio**, cada uno con su CWKey y su canal DAX IQ, sin molestarse | ⚙ › Conexión › Canal DAX | 6 |
| **Flex: Pile Up abre el VFO B** en SmartSDR (slice de transmisión 1 kHz arriba) y lo cierra al apagarlo | botón Pile Up | 6, 11 |
| **Flex: XIT y split con una verdadera slice B de transmisión**, como el botón SPLIT de SmartSDR | botón XIT, Pile Up | 6, 9 |

### Novedades de la 0.7

| Novedad | Dónde | Capítulo |
|---|---|---|
| Un solo programa para SunSDR, MB1 y Flex | ⚙ › Conexión › Tipo de radio | 4, 5, 6 |
| Ventana de bienvenida con indicativo y radio | en el primer arranque, o ⚙ › Log y actualizaciones | 3 |
| Idioma automático, italiano o inglés | ⚙ › Estación | 16–19 |
| Botones **DX Alert**, **Pile Up** y **Contest** en la fila bajo la cascada | fila bajo la cascada | 11, 12, 13 |
| **Pile Up** se activa solo a mano y es rojo | botón Pile Up | 11 |
| **DX Alert**: el indicativo del DX parpadea cuando se decodifica | botón DX Alert | 13 |
| **Macros de concurso** separadas, en la pestaña ⚙ › Contest | ⚙ › Contest | 12, 16–19 |
| Botones **Guardar** y **Cancelar** en la pestaña Macro | pestaña Macro | 14 |
| Botones **48 / 96 / 192 kHz** directamente en el skimmer | barra del skimmer | 10 |
| Flechas **⌃ ⌄** en XIT y WPM | arriba (XIT) y abajo (WPM) | 9, 14 |
| La insignia XIT ya no se mueve | arriba | 9 |
| Elección del **color de fondo**, negro de serie | ⚙ › Visualización | 16–19, 20 |
| Los colores elegidos en ⚙ se ven enseguida | ⚙ › Visualización | 16–19 |
| Líneas de ruido y balizas ocultas en el skimmer | automático | 10 |
| Cascada y panorama más limpios (solo gráficos) | automático | 9, 10 |
| Ventana de contribución voluntaria | tras un tiempo de uso, o ⚙ › Log y actualizaciones | 24 |

### Cómo decodifica DeepCW

![Cómo funciona DeepCW](manual/es/ill-deepcw.png)

DeepCW (de e04) no mide la duración de puntos y rayas como los decodificadores clásicos: convierte el audio en una imagen (espectrograma) y una red neuronal la «lee». Por eso se equivoca mucho menos con ruido, QSB, manipulación manual irregular y estaciones cercanas. El precio es un retardo de unos **2 segundos**: las últimas letras aparecen primero en gris y se vuelven blancas cuando son seguras. Si prefieres una respuesta inmediata, pasa al motor **clásico** en ⚙ › Decodificación.

## 2. Instalación

Todos los archivos están en la página **Releases**: <https://github.com/IZ0JNY/CWKey/releases/latest>

| Sistema | Archivo a descargar |
|---|---|
| Windows 10 y 11 (64 bits) | **CWKey-1.2-Setup.exe** |
| Linux (x86_64) | **CWKey-1.2-x86_64.AppImage** |
| Mac con chip Apple (M1, M2, M3, M4) | **CWKey-1.2-macOS-AppleSilicon.zip** |
| Mac con procesador Intel | **CWKey-1.2-macOS-Intel.zip** |
| Manual | **CWKey-Manual-ES.pdf** (español), **CWKey-Manual.pdf** (inglés), **CWKey-Manuale.pdf** (italiano), **CWKey-Manual-FR.pdf** (francés), **CWKey-Manual-DE.pdf** (alemán), **CWKey-Manual-RU.pdf** (ruso) |

La base de datos de indicativos (**MASTER.SCP**) y la lista de prefijos (**cty.dat**) ya están dentro del programa: no hay que descargar nada más.

### Windows 10 y 11

1. Descarga **CWKey-1.2-Setup.exe** y haz doble clic.
2. El instalador pregunta el idioma (italiano o inglés). Con el idioma «Automático» CWKey usa el del sistema si es uno de los seis; si no, el elegido aquí.
3. Sigue los pasos: el instalador crea el icono en el menú Inicio y, si quieres, en el escritorio, e instala también este manual.
4. El programa no está firmado digitalmente, así que Windows SmartScreen puede decir «Windows protegió su PC». Pulsa **Más información** y luego **Ejecutar de todas formas**.

**Si tenías CWKey 0.6 o SunKey**: el instalador lo sustituye. Configuración, macros y log ADIF se quedan como estaban y los encuentras en el primer arranque.

**Si tenías CWKeyMB1** (el programa aparte para la MB1, hasta la 0.6.5): en el primer arranque CWKey toma solo su configuración y sus macros, con la radio ya puesta en **SunSDR MB1** y el puerto CAT activado. Cuando hayas comprobado que todo funciona puedes desinstalar CWKeyMB1.

### Linux

1. Descarga **CWKey-1.2-x86_64.AppImage**.
2. Hazlo ejecutable: clic derecho › Propiedades › Permisos › «Permitir ejecutar», o en un terminal `chmod +x CWKey-1.2-x86_64.AppImage`.
3. Haz doble clic.

### macOS

1. Descarga el zip adecuado para tu Mac. Si no estás seguro: menú Apple › **Acerca de este Mac**, en «Chip» (Apple M…) o «Procesador» (Intel).
2. Descomprímelo y arrastra **CWKey** a la carpeta **Aplicaciones**.
3. La app no está firmada por Apple, así que la primera vez macOS puede decir que está «dañada». No lo está: es la cuarentena de macOS. Abre **Terminal** (Aplicaciones › Utilidades › Terminal), escribe este comando y pulsa Intro:
    `xattr -cr /Applications/CWKey.app`
4. Arranca CWKey. Si aún aparece un aviso, ve a **Ajustes del Sistema › Privacidad y seguridad** y abajo pulsa **Abrir igualmente**.

ExpertSDR3 y SmartSDR funcionan en Windows. En Linux y macOS CWKey se conecta por la red: al PC Windows con ExpertSDR3 (capítulo 4) o directamente a la FlexRadio (capítulo 6).

## 3. Primer arranque: bienvenida, idioma, contribución

### La ventana de bienvenida

![Ventana de bienvenida](manual/es/v07-firstrun.png)

La primera vez que abres CWKey aparece la ventana **Bienvenido a CWKey**. Solo pide dos cosas:

1. **Tu indicativo**. Mientras escribes, debajo aparecen tu país y tus **zonas CQ e ITU**, reconocidas por el prefijo: no tienes que escribirlas.
2. **Tu radio**: elige **SunSDR con ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** o **Icom IC-7610 / IC-7760 (USB)**. Dos líneas debajo dicen qué hacer en la radio, y aparece el campo que hace falta:
    - SunSDR y MB1: el **puerto TCI** (de serie **40001**, debe ser el mismo que en ExpertSDR3);
    - MB1: el puerto TCI como arriba; además CWKey activa el puerto CAT para el amplificador en **COM1 a 4800 baudios** (puerto y velocidad se cambian en ⚙ › Conexión);
    - Flex: nada que escribir, CWKey encuentra solo la radio en la red (puerto 4992);
    - Icom: nada que escribir, CWKey encuentra solo el puerto COM del cable USB (capítulo 7).
3. Pulsa **Empezar**.

Al pie de la ventana encuentras los nombres de los **donantes** que apoyan CWKey.

Todo lo que eliges aquí se puede cambiar después con el botón **⚙**. Para ver de nuevo esta ventana: **⚙ › Log y actualizaciones › Configuración inicial…**

### Idioma

CWKey habla **italiano, inglés, español, francés, ruso y alemán**. En **⚙ › Estación › Idioma** elige:

- **Automático**: el idioma del sistema si es uno de los seis; si no, el elegido en el instalador (inglés si no hay ninguno).
- **Italiano**, **English**, **Español**, **Français**, **Русский** o **Deutsch**: siempre ese idioma.

El manual está disponible en los mismos seis idiomas.

El nuevo idioma vale **desde el próximo arranque** de CWKey.

### La ventana de contribución

![Ventana de contribución](manual/es/v07-support.png)

CWKey es gratuito. Después de usarlo un tiempo (más de 5 usos del botón Contest, o un mes) aparece una vez la ventana de **contribución voluntaria**: si te gusta CWKey puedes enviar una pequeña contribución con el botón **Contribuir con PayPal (lo que quieras)**, o simplemente cerrarla. Con **No volver a mostrar** no vuelve. No bloquea nada y el programa funciona entero en cualquier caso. Se puede abrir de nuevo desde **⚙ › Log y actualizaciones › Ventana de contribución…** (capítulo 25).

## 4. Conectar una SunSDR con ExpertSDR3 (TCI)

![Conexiones con una SunSDR](manual/es/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, puerto 40001)**: el único enlace realmente necesario. Lleva el audio de recepción, el flujo IQ para el skimmer, frecuencia, modo y pitch. En sentido contrario CWKey envía el CW a transmitir, el split (XIT) y los spots a dibujar en el panorama.
- **CWKey → Log4OM (UDP 2237)**: opcional. El indicativo que estás trabajando y los QSO registrados.
- **Log4OM → CWKey (telnet 7373)**: opcional. Spots del DX cluster en la cascada.
- **CWKey → otros programas (telnet localhost:7300)**: opcional. CWKey hace de pequeño DX cluster con las estaciones del skimmer.

### Paso 1 — Activar TCI en ExpertSDR3

1. En ExpertSDR3 abre **Options › TCI**.
2. Marca **Enable**. El puerto de serie es **40001**: déjalo, o apunta el que aparece.
3. Si CWKey funciona en otro ordenador, apunta la dirección IP del PC con ExpertSDR3 (por ejemplo `192.168.1.20`).

### Paso 2 — Poner la radio en CW

Elige el modo **CW** (CWU o CWL) y un filtro CW normal. CWKey lee solo frecuencia, modo y **pitch**; el pitch sale del centro del filtro de recepción.

### Paso 3 — Elegir la radio en CWKey

En la ventana de bienvenida (o en **⚙ › Conexión**) elige **SunSDR con ExpertSDR3 (TCI)**. Si ExpertSDR3 funciona en el mismo PC deja la dirección en `127.0.0.1`; si no, escribe la IP del paso 1. El puerto debe coincidir con ExpertSDR3. Pulsa **Guardar**.

### Paso 4 — Mirar el punto

El **punto** arriba a la izquierda muestra el estado de la conexión:

| Punto | Significado | Qué hacer |
|---|---|---|
| **verde** | radio conectada y en CW | nada, todo bien |
| **naranja** | conectada, pero no en CW (o aún esperando) | pon la radio en CW |
| **rojo** | estás transmitiendo | — |
| **gris** | no conectada | comprueba TCI, dirección y puerto; con dos PC también el cortafuegos |

Cuando no está conectada, una frase junto al punto dice qué comprobar. **Pasa el ratón por encima** para ver la ayuda completa.

### Paso 5 — Probar a decodificar y transmitir

1. Sintoniza una estación CW y llévala a la **línea azul** de la cascada (mando de ExpertSDR3, o clic en su traza en la cascada de CWKey). Tras un par de segundos aparece el texto.
2. Pon poca potencia o una carga ficticia. Escribe `TEST` en la línea de abajo y pulsa **Intro**: la radio transmite y el texto avanza en naranja. **Esc** o **Stop** paran enseguida.
3. Si el amplificador o el relé de antena conmutan tarde, aumenta **Retardo PTT → CW** en ⚙ › Conexión (de serie 30 ms).

## 5. Conectar una SunSDR MB1 (TCI + CAT para el amplificador SPE)

La **MB1** se conecta a CWKey exactamente como las demás SunSDR, por el **TCI** de ExpertSDR3 (capítulo 4, pasos 1–5). Además CWKey tiene un **puerto CAT** que emula una radio **Kenwood** en un puerto **COM** serie de la parte trasera de la MB1. Sirve para los aparatos que leen frecuencia y modo por un cable serie, sobre todo **amplificadores** como el **SPE Expert 1K o 1.5K**, que así cambian de banda solos cuando cambias de banda en ExpertSDR3. La frecuencia llega de ExpertSDR3 por TCI y CWKey la pasa al puerto COM: no hace falta ningún otro programa.

![Conexión con la MB1](manual/es/v07-set-mb1.png)

### Paso 1 — El cable

Conecta un puerto COM de la parte trasera de la MB1 a la toma **CAT** del amplificador con un **cable serie**. Para encontrar el número del puerto en Windows: clic derecho en **Inicio › Administrador de dispositivos › Puertos (COM y LPT)**.

### Paso 2 — La configuración en CWKey

1. Abre **⚙ › Conexión** y en **Tipo de radio** elige **SunSDR MB1**.
2. Bajo la conexión TCI aparece la sección **CAT Kenwood en puerto COM (amplificador, solo MB1)**:

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Puerto CAT** | marca **activado (emula una radio Kenwood)** para abrir el puerto | activado si elegiste la MB1 en la bienvenida |
| **Puerto COM** | el puerto del cable: COM1…COM4 y los demás encontrados en el PC | COM1 |
| **Velocidad (baudios)** | de 1200 a 115200; siempre 8 bits, sin paridad, 1 bit de parada (8N1), sin control de flujo | 4800 |
| **Radio emulada** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) o TS-590SG (ID023): elige la que espera el aparato | TS-2000 |
| **Envío automático** | envía la frecuencia de transmisión (comando `IF;`; con split o XIT la del VFO B) continuamente: cada medio segundo y enseguida en cada cambio de frecuencia, modo o banda, para los aparatos que escuchan sin preguntar | activado |

3. Pulsa **Guardar**: el puerto se abre enseguida.

### Paso 3 — El amplificador

En el menú del amplificador, para el puerto CAT que has conectado, elige **KENWOOD** y la **misma velocidad** que en CWKey (por ejemplo 4800). Luego cambia de banda en ExpertSDR3: el amplificador debe seguirla.

### Qué entiende el puerto CAT

CWKey responde a los comandos Kenwood más usados: **FA** y **FB** (frecuencia VFO A y B), **IF** (estado completo), **MD** (modo), **ID** (modelo), **TX**/**RX**, **FT**/**FR** (VFO de transmisión y recepción), **AI** (información automática), **KS** (velocidad CW), **KY** (texto CW), **SM** (S-meter) y **PS** (encendido).

### Si no funciona

- **El amplificador no cambia de banda**: comprueba que el puerto CAT está activado y que puerto COM y velocidad coinciden con el amplificador, puesto en KENWOOD. El punto de arriba debe estar verde: sin TCI no llega ninguna frecuencia.
- **El puerto no se abre**: otro programa lo está usando: ciérralo, o elige otro COM.
- **El número COM no está en la lista**: comprueba en el Administrador de dispositivos que Windows lo ve; un adaptador USB-serie aparece con su número una vez enchufado.
- **ExpertSDR3 muestra SDR/PC/SPK en gris** (sin audio en la MB1): es un problema del controlador de audio del PC, no de CWKey. En placas Realtek instala el controlador clásico Realtek HD y desactiva el audio Intel del monitor (Intel Display Audio).

## 6. Conectar una FlexRadio (SmartSDR)

CWKey se conecta a las radios **FlexRadio series 6000 y 8000** con **SmartSDR v3 o v4**, por la red, con la **API de SmartSDR** (puerto 4992). Todo lo demás de este manual vale también para la Flex; aquí están la puesta en marcha y las diferencias. Los procedimientos se han probado en una **FLEX-8600** con **SmartSDR v4.2**.

![Cómo se conecta CWKey a una FlexRadio](manual/es/ill-schema-flex.png)

### Paso 1 — Preparar SmartSDR

1. Enciende la radio y abre **SmartSDR** (o usa el **Maestro**). Debe quedar abierto: CWKey trabaja sobre sus slices.
2. Pon en **CW** la slice que quieres usar, normalmente la que tiene **TX** (etiqueta TX roja).
3. Activa el **break-in** (QSK o semi break-in) en el panel CW: CWKey transmite con el **CWX** de la radio, y sin break-in CWX no transmite.
4. Ajusta tu **pitch CW** preferido en SmartSDR: CWKey lo lee de ahí.

El programa **SmartSDR DAX** no hace falta: CWKey pide audio e IQ directamente a la radio por la red. Si SmartSDR DAX está abierto puede ocupar el **canal DAX 1**: ciérralo, o elige el canal **2** en ⚙.

### Paso 2 — Permitir CWKey en el cortafuegos de Windows (obligatorio)

El audio y el IQ de la Flex llegan por **UDP**. Con la red de Windows en **Pública** el cortafuegos los bloquea: el punto se pone verde pero cascada y skimmer se quedan vacíos.

![Permitir CWKey en el cortafuegos de Windows (simulada)](manual/es/ill-firewall.png)

1. Busca **CWKey.exe**: clic derecho en el icono de CWKey › **Abrir ubicación del archivo**.
2. Pulsa **Inicio**, escribe **Permitir una aplicación a través del Firewall de Windows** y ábrelo.
3. Pulsa **Cambiar la configuración**.
4. Pulsa **Permitir otra aplicación…** › **Examinar…**, elige **CWKey.exe** y pulsa **Agregar**.
5. En la lista marca **las dos** casillas de **CWKey**: **Privada** y **Pública**.
6. Pulsa **Aceptar** y **reinicia CWKey**.

Si Windows muestra por su cuenta «Firewall de Windows Defender bloqueó algunas características», marca redes privadas **y** públicas y pulsa **Permitir acceso**.

### Paso 3 — Elegir la radio en CWKey

![Conexión con una FlexRadio](manual/es/v07-set-flex.png)

Abre **⚙ › Conexión** y en **Tipo de radio** elige **FlexRadio (SmartSDR)**:

| Ajuste | Para qué sirve |
|---|---|
| **Dirección de la radio** | Déjala **vacía**: CWKey encuentra la radio en la red de casa. Escribe la IP solo si la radio está en otra red o no se encuentra. |
| **Puerto** | **4992**, el puerto de la API de SmartSDR. No lo cambies. |
| **Slice** | **Automática (slice TX)** sigue la slice con TX. O elige una slice fija de la A a la H. |
| **Canal DAX** | El canal para el audio. El skimmer usa DAX IQ con el mismo número (1–4). Si el canal 1 está ocupado, usa el **2**. Con **dos operadores** en la misma radio cada uno elige **su** número (ver más abajo). |

Pulsa **Guardar**.

### Paso 4 — Mirar el punto y probar

| Punto | Con una Flex | Qué hacer |
|---|---|---|
| **gris** | radio no encontrada o SmartSDR no accesible | ¿SmartSDR abierto? ¿dirección en ⚙? ¿cortafuegos (paso 2)? |
| **naranja** | conectada, pero la slice no está en CW | pon la slice en CW |
| **verde** | conectada y slice en CW | todo bien |
| **rojo** | estás transmitiendo | — |

1. Sintoniza una estación CW: aparece en la cascada con el texto debajo.
2. Abre el **Skimmer**: usa **DAX IQ** y está centrado en el **centro del panorama de SmartSDR**, no en la frecuencia de la slice.
3. Prueba a transmitir con poca potencia: si no transmite comprueba el **break-in**, la slice con la **TX roja**, en **Settings › Radio Setup › TX** que **TX Inhibit** esté desactivado y que el interlock (**TX REQ**) no bloquee, y que la potencia RF no esté a cero. El retardo entre PTT y el primer elemento se ajusta en SmartSDR: **Settings › Radio Setup › TX › TX Delay**.

### Dos operadores en la misma radio (multioperador)

Desde la 0.8 dos operadores pueden usar **la misma Flex**, cada uno con su PC, su SmartSDR y su CWKey (por ejemplo una estación multioperador con dos puestos, izquierdo y derecho), sin que un CWKey le quite el IQ al otro.

1. En cada PC abre **SmartSDR** y conéctalo a la radio: cada puesto tiene su panadapter y su slice.
2. En SmartSDR da a cada panadapter un **DAX IQ distinto**: por ejemplo **1** al puesto izquierdo y **2** al derecho.
3. En CWKey, en cada PC, abre **⚙ › Conexión** y pon **Canal DAX** al **mismo número** que el DAX IQ de tu puesto (izquierdo **1**, derecho **2**). Deja **Slice: Automática**.
4. Pulsa **Guardar**.

Qué hace CWKey:

- se une a la estación SmartSDR **de su propio PC** (la reconoce por el nombre del ordenador), no a la del otro operador;
- con **Slice: Automática** sigue la slice del panadapter que ya tiene **tu** DAX IQ;
- **nunca mueve** un panadapter que otro programa ya está recibiendo: el skimmer del otro operador sigue decodificando.

Si un CWKey toma el canal equivocado, comprueba que los dos números DAX en ⚙ sean distintos y coincidan con los de los panadapters en SmartSDR.

### Pile Up y split con la Flex

Con la Flex el split es una **verdadera slice B de transmisión** en el mismo panadapter, como cuando pulsas **SPLIT** en SmartSDR:

- **Pile Up activado**: CWKey abre el **VFO B** (slice B, en CW, con TX) **1 kHz por encima** de la slice A. Luego lo mueves con un clic en la línea Pile Up o con clic derecho en el panorama (capítulo 12).
- **Pile Up desactivado**: CWKey cierra la slice B y la transmisión vuelve a la slice A, salvo que el **XIT** esté activado.
- **XIT**: usa la misma slice B, a pocos Hz de A. Si apagas el XIT con Pile Up activado, la slice B se queda y vuelve 1 kHz arriba.

Con SunSDR y MB1 Pile Up funciona como antes (VFO B y SPLIT de ExpertSDR3 cuando haces clic en la línea).

### Qué cambia con una Flex

| Función | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Conexión | TCI, puerto 40001 | API de SmartSDR, puerto 4992, radio encontrada automáticamente |
| Audio del decodificador | flujo de audio TCI | flujo DAX por la red |
| Skimmer | flujo IQ TCI | DAX IQ del panorama (48, 96 o 192 kHz) |
| Transmisión | manipulador de ExpertSDR3 | **CWX** de la radio, con break-in activado |
| Pitch | del filtro de recepción | del pitch CW de SmartSDR |
| XIT / split | VFO B = VFO A + desplazamiento, SPLIT activado | **slice B de transmisión** en el mismo panadapter |
| Pile Up activado | VFO B solo cuando haces clic en la línea | abre enseguida la **slice B** 1 kHz arriba |
| Dos operadores | — | cada uno con su DAX IQ |
| Retardo PTT → CW | en ⚙ de CWKey | en SmartSDR: TX Delay |
| Prosignos unidos | todos (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | solo `\|AR\|` y `\|BT\|` |
| Spots y 599 | en el panorama de ExpertSDR3 | en el panadapter de SmartSDR |
| Puerto CAT para el amplificador | solo MB1 | no |

## 7. Conectar un Icom IC-7610 o IC-7760 (USB)

CWKey se conecta al **IC-7610** y al **IC-7760** con **dos cables USB**, sin cables de audio, tarjetas de sonido virtuales ni HDSDR:

- el **cable CI-V** lleva frecuencia, modo, split, velocidad CW y pitch, y las **macros**, que la radio envía con su propio manipulador;
- el **cable IQ (USB 3.0)** lleva la señal IQ de la radio (1,92 MHz): con ella CWKey produce **el audio del decodificador** y el **skimmer** a 48, 96 o 192 kHz.

![Cómo se conecta CWKey a un Icom IC-7610 o IC-7760](manual/es/ill-schema-icom.png)

### Tomas y cables

| | IC-7610 | IC-7760 |
|---|---|---|
| **Cable CI-V** (frecuencia, modo, macros) | toma **[USB 1]** trasera, cable USB A-B | toma **[USB B]** trasera del **controlador**, cable USB A-B |
| **Cable IQ** (decodificación y skimmer) | toma **[USB 2]** trasera, **cable USB 3.0** | toma **[USB]** trasera del **módulo RF**, **cable USB 3.0** |
| **Puerto del PC para IQ** | **USB 3.0** (normalmente azul), sin hub | **USB 3.0**, sin hub |
| **Dirección CI-V de fábrica** | 98h | B2h |
| **Controladores Icom** | «USB Driver» + «IC-7610 USB I/Q Package for HDSDR» | «USB Driver» + «IC-7760 USB I/Q Package for HDSDR» |

El cable IQ debe ser **USB 3.0** e ir a un **puerto USB 3.0** del PC: por USB 2.0 el IQ de 1,92 MHz no pasa. Icom desaconseja los **hubs USB**: usa un puerto del PC y un cable corto.

### Paso 1 — Instalar los controladores Icom (antes de conectar los cables)

1. Desde la web de Icom (Support › Downloads, busca tu radio) descarga e instala **USB Driver**: crea el puerto COM del CI-V.
2. Descarga e instala el **USB I/Q Package for HDSDR** de tu radio (**IC-7610** o **IC-7760**): contiene el controlador **FTDI D3XX** de la toma IQ. CWKey **no usa HDSDR**: el paquete solo hace falta por el controlador. Si el instalador pide HDSDR, instálalo antes (es gratuito).
3. Conecta los cables **solo cuando la instalación haya terminado**, como pide Icom. En el IC-7760 **apaga el controlador** antes de conectar o desconectar el cable USB.
4. En el **Administrador de dispositivos**, en **Puertos (COM y LPT)**, aparece el puerto COM de la radio (en el IC-7760 es «IC-7760 Serial Port A (CI-V)»).

### Paso 2 — Preparar la radio

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: deja la de fábrica (**98h** IC-7610, **B2h** IC-7760). Si la cambiaste, CWKey la encuentra igualmente;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Pon la radio en **CW**.
3. Activa el **break-in**: botón **BK-IN** en **SEMI** o **FULL**. Sin break-in la radio no pasa sola a transmisión con las macros.
4. El retardo entre PTT y el primer elemento y el pitch se ajustan **en la radio** (BK-IN Delay, CW Pitch): CWKey lee de la radio el pitch y la velocidad del manipulador.

### Paso 3 — Elegir la radio en CWKey

![⚙ › Conexión con un Icom](manual/es/v08-set-icom.png)

En la ventana de bienvenida, o en **⚙ › Conexión › Tipo de radio**, elige **Icom IC-7610 / IC-7760 (USB)**:

| Ajuste | Para qué sirve |
|---|---|
| **Puerto USB** | Deja **Automático (lo busco yo)**: CWKey prueba los puertos COM y las velocidades y usa el que responde la radio. Por la dirección CI-V reconoce también el modelo (98h IC-7610, B2h IC-7760). Elige un puerto COM a mano solo si quieres fijarlo. |

Pulsa **Guardar**.

### Paso 4 — Comprobar y probar

| Punto | Con un Icom | Qué hacer |
|---|---|---|
| **gris** | radio no encontrada en los puertos COM | ¿cable CI-V en la toma correcta? ¿«USB Driver» instalado? ¿puerto usado por otro programa? |
| **naranja** | conectada, pero la radio no está en CW | pon la radio en CW |
| **verde** | conectada y en CW | todo bien |
| **rojo** | estás transmitiendo | — |

Pasa el ratón sobre la frecuencia de arriba: muestra el modelo encontrado y el puerto, por ejemplo «IC-7610 via CI-V COM5 115200».

1. Sintoniza una estación CW: aparece en la cascada con el texto debajo. **El audio del decodificador llega por el cable IQ**: sin el cable USB 3.0 CWKey controla la radio y envía las macros, pero no decodifica.
2. Abre el **Skimmer**: se centra en la **frecuencia del receptor Main** y cubre 48, 96 o 192 kHz. Al mover el VFO el panorama **se queda quieto** y las estaciones decodificadas siguen en la lista; solo se vuelve a centrar cuando el VFO sale del panorama. Los últimos kHz de ambos bordes no se usan, porque ahí cae la señal reducida desde 1,92 MHz.
3. Prueba a transmitir con poca potencia: las macros salen con el manipulador de la radio. Si no transmite comprueba **BK-IN** (SEMI o FULL) y el modo CW.
4. **Cierra HDSDR** si está abierto: la toma IQ la puede usar **un solo programa a la vez**.

### Qué cambia con un Icom

| Función | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Conexión | TCI, puerto 40001 | CI-V en el puerto COM del cable USB, encontrado automáticamente |
| Audio del decodificador | flujo de audio TCI | producido a partir del **IQ** en la frecuencia del VFO |
| Skimmer | flujo IQ TCI | IQ de 1,92 MHz de la toma USB 3.0, reducido a 48/96/192 kHz |
| Transmisión | manipulador de ExpertSDR3 | **manipulador de la radio** (texto CI-V, 30 caracteres cada vez), con BK-IN activado |
| Pitch y velocidad | de ExpertSDR3 | leídos de la radio |
| XIT / split | VFO B = VFO A + desplazamiento, SPLIT activado | el **SPLIT** de la radio; la línea roja **B TX** está en la frecuencia de transmisión que indica la radio |
| Retardo PTT → CW | en ⚙ de CWKey | en la radio (BK-IN Delay) |
| Prosignos unidos | todos | todos (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) |
| Spots y 599 | en el panorama de ExpertSDR3 | solo en CWKey (la radio no acepta spots) |

### Windows, Linux y macOS

Los paquetes IQ de Icom son **para Windows**. En Linux y macOS el CI-V funciona por el puerto serie del cable USB, mientras que el IQ necesita la biblioteca **libftd3xx** de FTDI (ftdichip.com) instalada en el sistema. En Windows la biblioteca FTDI ya está dentro de CWKey y se usa si el sistema no tiene ninguna.

**IC-7760**: usa la misma toma IQ y los mismos comandos que el IC-7610 (Icom «IC-7760 I/Q Output Reference Guide»); cambian la dirección CI-V (B2h) y las tomas. CWKey se ha probado en IC-7610 e IC-7760 reales.

## 8. Conectar un Hermes Lite 2, ANAN o Red Pitaya con Thetis (TCI)

CWKey funciona también con radios **OpenHPSDR**: **Hermes Lite 2** (HL2 y HL2+), **ANAN** (Apache Labs) y **Red Pitaya** (con firmware compatible HPSDR). CWKey no controla la radio directamente: la controla **Thetis**, y CWKey se conecta al **servidor TCI de Thetis**, igual que con ExpertSDR3. Thetis sigue con todo lo que tiene; CWKey añade decodificación, skimmer, Pile Up, Contest y macros.

> Probado con un **Hermes Lite 2 y Thetis**: conexión, decodificación, skimmer y transmisión. Aún no probado con ANAN, Red Pitaya u otros programas TCI: si algo no funciona, envía el archivo de registro (capítulo 24).

### Qué hace falta

- **Thetis 2.10.3.13 o más reciente**. Solo desde esa versión Thetis envía por TCI el **audio** (decodificador) y el **flujo IQ** (skimmer) y acepta las **macros CW** (transmisión). Las versiones anteriores solo controlan la radio por TCI.
- Para el Hermes Lite 2 se usa normalmente la versión de Thetis para HL2 (por ejemplo la de MI0BOT): comprueba en sus notas que tenga audio e IQ por TCI.
- **Un solo programa controla la radio**: el protocolo OpenHPSDR admite un solo «dueño» en el HL2, y es Thetis. CWKey solo habla con Thetis, así que no hay conflicto.

### Paso 1 — Activa el servidor TCI en Thetis

1. En Thetis abre **Setup** y busca la sección **TCI Server** (en versiones recientes en **Serial/Network/Midi CAT › Network**; el nombre puede variar un poco).
2. Activa el servidor. El puerto de Thetis suele ser **50001**. Si otro servidor TCI usa el 50001 en el mismo PC (por ejemplo un ExpertSDR3 reciente), elige otro, por ejemplo 50051.
3. Marca **TCI emulate ExpertSDR3** (ya marcada en instalaciones nuevas desde Thetis 2.10.3.14): así Thetis se comporta como ExpertSDR3 y CWKey recibe todo lo que espera.
4. Si CWKey funciona en otro PC, el servidor debe escuchar en la dirección de red del PC, no solo en `127.0.0.1`.

### Paso 2 — Pon la radio en CW

En Thetis elige **CWU** o **CWL** y un filtro CW normal. CWKey toma el tono del centro del filtro de recepción que indica Thetis: deja marcado **Tono desde la radio**.

### Paso 3 — Elige la radio en CWKey

En la ventana de bienvenida (o en **⚙ › Conexión**) elige **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**. El puerto pasa solo a **50001**; la dirección es `127.0.0.1` si Thetis está en el mismo PC. **Receptor** 1 es el RX1 de Thetis, 2 el RX2. Pulsa **Guardar**. El punto tiene los mismos colores que con un SunSDR (capítulo 4); si no está conectado, pasa el ratón sobre la frase de al lado para ver qué comprobar en Thetis.

Los demás ajustes son iguales que para el SunSDR (capítulo 17), salvo **Permitir a CWKey mover el centro del panorama**, que solo funciona con ExpertSDR3.

### Paso 4 — Prueba recepción, skimmer y transmisión

1. Sintoniza una estación CW en Thetis: la traza y el texto aparecen en CWKey.
2. Activa el skimmer: CWKey pide a Thetis el flujo IQ con el ancho elegido en ⚙ (48, 96 o 192 kHz). Si los indicativos aparecen **en espejo**, marca **Espectro invertido (intercambiar I y Q)** en ⚙ › Skimmer y spots.
3. Con poca potencia o una carga ficticia escribe `TEST` y pulsa **Intro**: CWKey transmite con las macros CW de TCI, que Thetis acepta desde la 2.10.3.13. Si no sale nada, revisa el CW (break-in, manipulador) en Thetis.

### Mensajes en el registro

| Mensaje | Qué significa |
|---|---|
| «TCI: llega audio (…)» / «TCI: llega el flujo IQ (…)» | Thetis envía audio / IQ: todo bien |
| «Thetis no envió «ready»: empiezo con el estado recibido» | normal con algunas versiones; CWKey sigue solo |
| «Thetis no indica el centro del IQ (DDS): uso la frecuencia del VFO» | el skimmer toma el VFO A como centro. Con CTUN activo en Thetis las frecuencias del skimmer pueden salir desplazadas: vuelve a poner el panorama en el VFO |
| «TCI: no llega audio de Thetis…» / «no llega flujo IQ…» | Thetis es demasiado antiguo o «emulate ExpertSDR3» no está marcado |

### Otros programas con servidor TCI

Para **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** u otro programa con servidor TCI elige **Otro programa con servidor TCI** y escribe su puerto (a menudo 50001). CWKey usa solo comandos TCI estándar; lo que funcione depende de lo que envíe cada programa. Los mensajes del registro muestran lo que llega.

## 9. La ventana de CWKey de un vistazo

![La ventana con números](manual/es/v07-ann-decode.png)

| N.º | Botón o zona | Para qué sirve |
|---|---|---|
| 1 | **Desconectar / Conectar** | Cierra o reabre el enlace con la radio sin cerrar CWKey. Debajo, el **LED «Conectado»** (verde encendido con la radio conectada, gris si no) y el **modelo de la radio** que CWKey ha encontrado. |
| 2 | **Punto, frecuencia y modo** | Estado de la conexión (capítulo 4) y frecuencia del VFO A. **SPLIT** aparece con el split activado, **TX** mientras transmites. |
| 3 | **XIT** con flechas **⌃ ⌄** | Pequeño split de transmisión para los pile-ups, hasta ±50 Hz. Clic en la insignia: activado/desactivado. Flechas o rueda: ±10 Hz. Mayús + rueda: ±1 Hz. Clic derecho: cambia el signo. Capítulo 12. |
| 4 | **WPM, relación, S/N** | Velocidad de la estación recibida, relación raya/punto y señal/ruido en dB. Sin señal muestra el pitch. |
| 5 | **Decodificar / Skimmer / Macro** | Las tres pestañas del programa. |
| 6 | **◐ 📌 © ⚙** | ◐ transparencia del fondo; 📌 siempre encima (azul = activado); © créditos y actualizaciones; ⚙ configuración. Cuando sale una versión nueva aparece también el botón verde **⬆**. |
| 7 | **Cascada** | La señal en el tiempo, de izquierda (pasado) a derecha (ahora). Escala a la izquierda en Hz de audio. |
| 8 | **Línea azul (pitch)** | Donde escucha el decodificador. Haz clic en otra traza: la radio la trae aquí. |
| 9 | **Letras bajo las marcas** | Cada letra bajo las marcas que la produjeron: blanca cuando es segura, gris mientras DeepCW trabaja en ella. |
| 10 | **Indicativos a la derecha** | En verde los decodificados, en azul claro con ◆ los del DX cluster. |
| 11 | **DX Alert · Pile Up · Contest** | Los botones de los tres modos (capítulos 12, 13, 14). En el skimmer están junto a 48/96/192 kHz. |
| 12 | **☀ (deslizador)** | Cuánto se blanquean las señales fuertes en la cascada. |
| 13 | **Cluster · AFC · ● Rec · ✕ Borrar** | Cluster: spots del cluster sí/no. AFC: centrado automático del VFO. ● Rec: guarda el último minuto de audio. ✕ Borrar (Ctrl + Supr): limpia la pantalla. |
| 14 | **Texto decodificado** | Los indicativos de la base de datos son **naranjas**: un clic los copia en la casilla Indicativo. Doble clic en una palabra: comprobación con cty.dat. |
| 15 | **F1 … F8** | Las macros. Manteniendo Mayús muestran el segundo banco. Con Contest activado se convierten en las macros de concurso. |
| 16 | **Línea de texto** | Escribe y pulsa **Intro** para transmitir. |
| 17 | **Indicativo** | La estación que estás trabajando. A su izquierda indica si ya está **trabajada** («otra banda», «DUPLICADO»), y el color dice lo mismo. |
| 18 | **WPM** con flechas **⌃ ⌄** | Tu velocidad de transmisión: flechas o rueda, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Ctrl + Intro): registra el QSO. Stop (o Esc): para la transmisión enseguida. |

El **borde gris** entre cascada y texto se puede arrastrar con el ratón para hacer la cascada más alta o más baja.

<div class="pb"></div>

# Parte 2 — Modos de trabajo

CWKey tiene dos pantallas principales, **Decodificar** y **Skimmer**, y tres modos que se activan con un botón y se pueden usar juntos:

| Modo | Botón | Cuándo usarlo | Color activado |
|---|---|---|---|
| **Decodificar** | pestaña **Decodificar** | QSO normales: escuchas una estación y la decodificas | pestaña azul |
| **Skimmer** | pestaña **Skimmer** | ver quién hay en toda la banda | pestaña azul |
| **Pile Up** | **Pile Up** | trabajar un DX que escucha en split («UP») | **rojo** |
| **Contest** | **Contest** | concursos: Intro lo hace todo, macros de concurso y números de serie | **azul** |
| **DX Alert** | **DX Alert** | esperar un DX concreto y recibir aviso | **amarillo**, parpadea cuando aparece |

## 10. Modo Decodificar: escuchar y decodificar una estación

Es la pantalla de todos los días: escuchas una estación, la lees y respondes.

![Modo Decodificar](manual/es/v07-decode.png)

### Paso a paso

1. Pulsa la pestaña **Decodificar** arriba.
2. **Lleva la estación a la línea azul**: gira el mando de la radio, o **haz clic en su traza** en la cascada. La radio se mueve y pone esa señal en el pitch.
3. Tras unos 2 segundos el texto aparece bajo la cascada y en la zona de texto. Las letras grises se vuelven blancas cuando DeepCW está seguro.
4. Arriba lees la **velocidad** de la estación (WPM), la relación raya/punto y la señal/ruido.
5. El **indicativo** de la estación es naranja cuando está en la base de datos: **un clic** y pasa a la casilla Indicativo de abajo.
6. Responde con las macros (capítulo 15) y registra con **Log QSO** (capítulo 16).

### La cascada

![La cascada explicada](manual/es/ill-cascata.png)

La cascada es **horizontal**: el tiempo corre de izquierda a derecha y la frecuencia de audio está en vertical. Así las letras quedan justo debajo de los puntos y rayas que las produjeron. En la 0.7 el fondo es más limpio y las señales más nítidas; es solo gráfico y no cambia la decodificación.

| Qué haces | Qué pasa |
|---|---|
| **Clic en una traza** | la radio va a esa señal y la lleva a la línea azul |
| **Rueda** | velocidad de desplazamiento (arriba a la derecha: cuántos segundos abarca) |
| **Ctrl + rueda** | intensidad |
| **Mayús + rueda** | cuánto se blanquean las señales fuertes (como el deslizador ☀) |
| **Arrastrar el borde gris de abajo** | cascada más alta o más baja |

### El indicativo: tres formas de obtenerlo

La casilla **Indicativo** de abajo es el corazón del QSO: las macros la usan para `{CALL}`, Log QSO la registra y Log4OM la recibe enseguida.

1. **Un clic en un indicativo naranja** del texto: ese indicativo, y solo ese, va a la casilla.

![Un clic en un indicativo naranja](manual/es/scp-click.png)

2. **Doble clic en cualquier palabra**: CWKey la comprueba con **cty.dat**. Si es un indicativo válido va a la casilla y arriba aparece el país con ✓; si no (por ejemplo «CQ», «TEST», «5NN») un aviso rojo dice por qué.

![Indicativo válido](manual/es/dclick-ok.png)

3. **A mano**: escríbelo en la casilla. El texto aparece centrado y en negrita.

Junto a la casilla CWKey te dice si la estación **ya está en tu log** (archivo cwkey.adi): nada si es nueva, «**otra banda**» si la trabajaste en otra banda, «**DUPLICADO**» si ya la trabajaste en esta banda. También cambia el color del indicativo (de serie verde nuevo, amarillo otra banda, gris duplicado; se cambian en ⚙ › Visualización).

### XIT: el pequeño split para los pile-ups

![XIT desactivado (arriba) y activado (abajo)](manual/es/v07-xit.png)

1. **Haz clic en la insignia XIT**: se activa (azul) y la radio pasa a **SPLIT**. Otro clic la desactiva (gris). La insignia se queda siempre en el mismo sitio.
2. **Flecha ⌃** o **rueda hacia arriba** sobre la insignia: +10 Hz. **Flecha ⌄** o **rueda hacia abajo**: −10 Hz. La rueda funciona sobre toda la insignia, sin hacer clic.
3. **Mayús + rueda**: ±1 Hz, para el ajuste fino.
4. **Clic derecho** en la insignia: cambia el signo (+20 ↔ −20).
5. El máximo es ±50 Hz.

Con una SunSDR o una MB1 el XIT es un **split real**: CWKey pone el **VFO B** a pocos Hz del VFO A y activa el SPLIT de ExpertSDR3. Escuchas en A, tu llamada sale en B, y al girar el mando B sigue a A. Con una **Flex** CWKey usa el **XIT de la slice**.

### Los demás botones de la fila bajo la cascada

- **Cluster**: muestra u oculta los indicativos del DX cluster (azul claro con ◆).
- **AFC**: centrado automático. Activado, CWKey mueve el VFO para mantener la señal en el pitch. Desactivado de serie: el decodificador sigue solo a la estación.
- **● Rec**: guarda el **último minuto de audio** en un archivo WAV en Documentos › CWKey. Útil para enviar al desarrollador una señal que no se decodifica bien.
- **✕ Borrar** (Ctrl + Supr): borra el texto y las letras bajo la cascada.

### Cambio de frecuencia

Cuando giras el mando o cambias de banda (al menos 300 Hz, una vez parado el mando) la pantalla se limpia sola. Si vas a una señal que el skimmer ya seguía, la pantalla empieza con el texto que el skimmer había decodificado. Los clics en la cascada no limpian. Se puede desactivar en ⚙ › Decodificación › Cambio de frecuencia.

## 11. Modo Skimmer: toda la banda de un vistazo

El skimmer decodifica **todas** las señales CW de la banda recibida mientras sigues trabajando. Usa el flujo IQ de la radio (48, 96 o 192 kHz).

![Skimmer con números](manual/es/v07-ann-skimmer.png)

| N.º | Botón o zona | Para qué sirve |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Ancho de la banda que vigila el skimmer. Un clic y vuelve a empezar con el nuevo ancho. Más banda = más CPU. |
| 2 | **DX Alert** | El DX que esperas (capítulo 14). Amarillo con el indicativo; parpadea cuando se decodifica. |
| 3 | **Pile Up** | Modo Pile Up, rojo cuando está activado (capítulo 12). |
| 4 | **Contest** | Modo Contest, azul cuando está activado (capítulo 13). |
| 5 | **Línea de estado** | Cuántas estaciones se han encontrado, el ancho y cuántas señales se decodifican con DeepCW. |
| 6 | **CQ only · New only** | CQ only: solo estaciones que llaman CQ o TEST. New only: solo indicativos nunca trabajados o trabajados en otra banda (sin duplicados). |
| 7 | **Skimmer ON** | Activa y desactiva el skimmer. Sigue activo también en Decodificar y Macro. |
| 8 | **Panorama de la banda** | Espectro con frecuencias y señales. Clic: escuchas en el VFO A. Clic derecho: transmites en split en el VFO B. Rueda: zoom. |
| 9 | **Flechas roja (1) y naranja (2)** | Último y penúltimo «599/5NN» decodificados (con Pile Up activado). |
| 10 | **Flecha azul claro vacía «¿siguiente?»** | Dónde escuchará probablemente el DX la próxima vez. |
| 11 | **Línea Pile Up** | Con Pile Up activado: DX, penúltimo, último, dirección y próximo (capítulo 12). |
| 12 | **Frecuencia** | Frecuencia de cada señal. |
| 13 | **Indicativo** | El indicativo reconocido, coloreado según tu log (verde nuevo, amarillo otra banda, gris duplicado). |
| 14 | **País** | El prefijo del país; pasa el ratón para ver el nombre. |
| 15 | **CQ** | Etiqueta azul claro cuando la estación llama CQ o TEST. |
| 16 | **WPM** | Velocidad de esa estación. |
| 17 | **Texto** | Lo que envía la estación, actualizado continuamente. |
| 18 | **F1 … F8** | Las macros, también desde el skimmer (aquí las de concurso, porque Contest está activado). |

### Paso a paso

1. Pulsa la pestaña **Skimmer**. El skimmer se activa solo y tras unos segundos aparecen las filas.
2. Elige el ancho con **48 / 96 / 192 kHz**. Con una SunSDR está centrado en la frecuencia de la radio; con una Flex en el centro del panorama de SmartSDR.
3. Si quieres menos filas, activa **CQ only** (solo las estaciones que llaman) y/o **New only** (solo las estaciones nuevas para ti).
4. **Doble clic en una fila**: la radio va a esa estación y CWKey pasa a Decodificar, con arriba el texto que el skimmer ya había leído.

![Del skimmer a Decodificar](manual/es/from-skimmer.png)

5. El skimmer sigue trabajando en segundo plano cuando vuelves a Decodificar. Para pararlo pulsa **Skimmer ON**.

### Filas ocultas: ruido y balizas

El skimmer **no muestra** las filas que casi seguro son ruido: letras sueltas dispersas, solo elementos muy cortos (E, I, T, S…), el mismo trozo repetido sin fin (una portadora: «ESIESIESI») y, desde la 0.7, también **el mismo bloque repetido idéntico sin ningún indicativo dentro**. Es lo que hacen las **balizas automáticas**: repiten siempre el mismo mensaje, y con las balizas FSK el otro tono sale como letras al azar, pero siempre las mismas. Un CQ de verdad, que contiene el indicativo, se queda.

### El panorama de la banda

El panorama tiene un fondo sombreado, una traza con un ligero resplandor y una cuadrícula en las marcas de la escala. **Rueda** sobre el panorama: acercar y alejar (el punto bajo el ratón se queda quieto). **Clic**: la radio escucha ahí (VFO A). **Clic derecho**: transmites ahí en split (VFO B; con una Flex en el XIT de la slice, hasta ±99 kHz).

### Spots en el panorama de ExpertSDR3 o SmartSDR

![Spots de CWKey en ExpertSDR3 (simulada)](manual/es/ill-panorama.png)

CWKey puede dibujar sus resultados **directamente en el panorama de la radio**:

- los **indicativos decodificados** por el skimmer como spots (verdes de serie);
- el **último 599** como «599-CALL» (rojo de serie) y el **penúltimo** (naranja).

Un clic en el spot en ExpertSDR3 o SmartSDR lleva la radio a esa estación. Dónde mostrarlos y los colores se eligen en ⚙ › Skimmer y spots (capítulos 17–20).

## 12. Modo Pile Up: trabajar un DX en split

En los pile-ups el DX transmite en una frecuencia y escucha a los que llaman un poco más arriba («UP»), cada vez en una frecuencia distinta. CWKey ayuda de dos formas: con el **XIT** para un split estrecho (pocos Hz, capítulo 10) y con el modo **Pile Up** para un split amplio.

![Modo Pile Up en el skimmer](manual/es/v07-skimmer-pileup.png)

### Cómo funciona

El skimmer decodifica también a los que llaman. La estación que envía «599» o «5NN» es la que el DX **acaba de trabajar**: así que ahí estaba escuchando el DX. Con las dos últimas frecuencias CWKey calcula hacia dónde va el DX.

Desde la 0.7 Pile Up se activa **solo a mano**: CWKey trabaja para ti cuando tú lo pides, sin falsas alarmas.

### Paso a paso

1. Sintoniza el DX y abre la pestaña **Skimmer**. Elige un ancho que cubra también el split (48 kHz casi siempre basta).
2. Pulsa **Pile Up**: se vuelve **rojo** y sigue activado hasta que lo pulses de nuevo.
3. Bajo el panorama aparece **una sola línea**, por ejemplo:
    `PILE UP · penúltimo 7027.40 · último 7028.50 · ↑ ARRIBA +1.10 kHz · próximo ≈ 7029.60`
    - **penúltimo** y **último**: las frecuencias de los dos últimos 599;
    - **↑ ARRIBA** o **↓ ABAJO** con el desplazamiento: hacia dónde se mueve el DX y cuánto;
    - **próximo ≈**: dónde escuchará probablemente la próxima vez.
    Mientras no haya oído ningún 599 la línea dice «escuchando: aún ningún 599 decodificado». Si pones el DX en **DX Alert**, su indicativo y su frecuencia aparecen también al principio de la línea.
4. En el panorama: la **flecha roja (1)** es el último 599, la **naranja (2)** el penúltimo, la **flecha azul claro vacía «¿siguiente?»** el probable próximo. El botón **599**, junto a Contest, activa o desactiva esta función: desactivado, sin flechas, sin spots 599 en la radio y sin análisis de los 599.
5. **Haz clic en la línea Pile Up**: tu transmisión (VFO B, split) va a la frecuencia «próximo». O **clic derecho en el panorama** donde prefieras.
6. Llama con **F2** (tu indicativo) y mira el decodificador: si el DX te responde ves tu indicativo en el texto.
7. Al final del pile-up pulsa de nuevo **Pile Up** para desactivarlo, y quita el split.

**Con una Flex** al activar Pile Up se abre enseguida el **VFO B** en SmartSDR (una slice de transmisión 1 kHz arriba), y al desactivarlo la slice B se cierra sola (capítulo 6). **Con un Icom** el split usa el VFO no seleccionado y el SPLIT de la radio, como con la SunSDR.

### Botón SPLIT y línea TX (desde la 1.2)

Junto a **XIT** está el botón **SPLIT**. Se ilumina cuando el split está activado en la radio, aunque lo hayas activado desde la radio.

- **Púlsalo para activar el split**: la transmisión (VFO B) se queda donde la pusiste con el clic derecho en el skimmer, si está a menos de 20 kHz; si no, va **1 kHz arriba** de la recepción.
- **Púlsalo otra vez para desactivar el split**: también se apaga el XIT.
- Con el split activado, bajo la frecuencia aparece una **línea roja** con la frecuencia de transmisión y el desplazamiento, por ejemplo `TX 14027.50 · UP 2.50` (`DOWN` si transmites por debajo).
- Clic izquierdo en el skimmer o en la cascada: recepción. Clic derecho: transmisión.

![Botón SPLIT activado y línea TX](manual/it/v12-split.png)

![Cómo leer las flechas 599](manual/es/ill-pileup.png)

CWKey reconoce también los patrones más comunes del DX: **fijo**, **subiendo**, **bajando**, **ida y vuelta** (como en este ejemplo).

![El DX va y vuelve](manual/es/v07-599-pattern.png)

## 13. Modo Contest: Intro, macros de concurso y números de serie

En un concurso cuenta la velocidad. Con el botón **Contest** activado, la tecla **Intro** en la casilla del indicativo lo hace casi todo.

![Modo Contest](manual/es/v07-decode-contest.png)

### Qué cambia con Contest activado

- El botón **Contest** está azul.
- **F1–F8** y **Mayús + F1–F8** se convierten en las **macros de concurso**, que escribes en **⚙ › Contest** (capítulos 17–20). Las macros normales quedan guardadas y vuelven al desactivar Contest.
- **Intro** en la casilla del indicativo envía la macro adecuada.
- `{NR}`, el **número de serie**, se envía con tres cifras (001, 002…) y sube **solo después de registrar**.
- Si quieres, **números cortos**: 0 → T y 9 → N (007 → TT7).

### El flujo de Intro

| Situación | Pulsas Intro y CWKey envía | Macro de concurso |
|---|---|---|
| Casilla del indicativo **vacía** | el **CQ** | F1 (de serie `CQ TEST {MYCALL} {MYCALL}`) |
| Has escrito el **indicativo** | el **intercambio** | F2 (de serie `{CALL} 5NN {NR}`) |
| Te han respondido, pulsas Intro otra vez | **TU**, el QSO **se registra solo** y el número sube | F3 (de serie `TU {MYCALL}`) |

### Paso a paso en un concurso

1. En **⚙ › Contest** pulsa **Volver a 001** para empezar de nuevo desde 001, y elige si usar **números cortos**.
2. Revisa las **macros de concurso** (se pueden cambiar, capítulos 17–20). Pulsa **Guardar**.
3. Pulsa **Contest** bajo la cascada: se vuelve azul.
4. Haz clic en la casilla **Indicativo** y pulsa **Intro**: sale el CQ.
5. Cuando alguien responde, escribe su indicativo. Mientras escribes, junto a la casilla aparece (en gris) una **sugerencia** de tu log y de la base de datos, y un aviso rojo **DUPLICADO** si ya lo trabajaste en esta banda.

![Indicativo a medio escribir: la sugerencia](manual/es/v07-contest-partial.png)

![Estación ya trabajada: DUPLICADO](manual/es/v07-contest-dupe.png)

6. Pulsa **Intro**: sale el intercambio (`{CALL} 5NN 007`).
7. Cuando te hayan pasado su reporte, pulsa de nuevo **Intro**: sale **TU**, el QSO va al log (Log4OM y cwkey.adi) y el número sube a 008. La casilla se vacía, lista para el siguiente.
8. Para las repeticiones usa las teclas: por ejemplo **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Mayús + F1 NR** (`{NR} {NR}`).
9. Al final del concurso desactiva **Contest**: vuelven las macros normales.

### Macros de concurso de serie

| Tecla | Nombre | Texto |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Intercambio | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (tu indicativo) | `{MYCALL}` |
| F5 | Su indicativo | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Mayús + F1 | NR | `{NR} {NR}` |
| Mayús + F2 | 5NN | `5NN {NR}` |
| Mayús + F3 | QRZ? | `QRZ? {MYCALL}` |
| Mayús + F4 | R | `R` |
| Mayús + F5 … F8 | (libres) | rellénalas como quieras |

## 14. DX Alert: aviso cuando aparece un DX

¿Esperas una DXpedición o una estación rara? Escribe su indicativo en **DX Alert** y CWKey te avisa en cuanto la decodifica, **en cualquier punto del panorama del skimmer**.

![DX Alert: el indicativo a buscar](manual/es/v07-dxalert.png)

### Paso a paso

1. Pulsa **DX Alert** (bajo la cascada, o en el skimmer junto a 48/96/192 kHz).
2. Se abre una ventanita: escribe el indicativo del DX (por ejemplo `9A44A`) y pulsa **OK**.
3. El botón se vuelve **amarillo** y muestra **DX Alert 9A44A**.
4. Comprueba que el skimmer esté activado (**Skimmer ON**): es el skimmer el que busca el DX por la banda.
5. **Cuando CWKey decodifica el DX** por primera vez, en cualquier punto del panorama:
    - el **botón DX Alert parpadea** en amarillo;
    - en el skimmer su **indicativo parpadea** en rojo y blanco en la **columna de indicativos** (el texto decodificado no parpadea).
6. **Doble clic en su fila**: la radio va al DX y pasa a Decodificar.
7. Si activas también **Pile Up**, la línea Pile Up muestra el DX y su frecuencia, y los 599 del propio DX no se cuentan como llamadas.
8. Para cambiar de DX pulsa de nuevo **DX Alert** y escribe otro indicativo. Para desactivarlo, borra el indicativo y pulsa **OK**: el botón vuelve a ser gris.

El parpadeo continúa mientras se oye el DX; si no se decodifica durante dos minutos se detiene y el botón queda amarillo fijo.

![El indicativo del DX parpadea en la columna](manual/es/v07-skimmer-pileup-b.png)

## 15. Transmitir y macros

Abajo están las teclas **F1–F8**, la línea de texto, la casilla **Indicativo**, la velocidad **WPM**, **Log QSO** y **Stop**.

- **Línea de texto**: escribe y pulsa **Intro** para transmitir.
- **Velocidad**: flechas **⌃ ⌄** encima y debajo del número, o la **rueda** sobre la casilla WPM: ±1 WPM por clic o muesca.
- **Esc** o **Stop**: para la transmisión enseguida.
- **F1…F8**: primer banco. **Mayús + F1…F8**: segundo banco. Manteniendo Mayús, las teclas muestran los nombres del segundo banco.
- El texto transmitido avanza en **naranja** bajo el texto recibido, al ritmo de lo que sale al aire. Clic derecho en la línea naranja para borrarla.

### Macros normales de serie

| Tecla | Nombre | Texto |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (tu indicativo) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Respuesta | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Reporte | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Mayús + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Mayús + F2 | Intercambio | `{CALL} 5NN {NR}` |
| Mayús + F3 | TU | `TU` |
| Mayús + F4 | R | `R` |
| Mayús + F5 | NR? | `NR?` |
| Mayús + F6 | CALL? | `CL?` |
| Mayús + F7 | QRL? | `QRL?` |
| Mayús + F8 | Nombre/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Editar las macros normales

![Pestaña Macro](manual/es/v07-macro.png)

1. Pulsa la pestaña **Macro**.
2. Cada fila tiene el **nombre** (lo que lees en la tecla) y el **texto** a enviar. En el texto ves las palabras reales: tu indicativo en lugar de `{MYCALL}`, «INDICATIVO» en lugar de `{CALL}`, «NÚMERO» en lugar de `{NR}`.
3. Mantén **Mayús** para ver y editar el segundo banco.

![Pestaña Macro, segundo banco](manual/es/v07-macro-shift.png)

4. Pulsa **Guardar** para conservar los cambios, o **Cancelar** para dejarlo todo como estaba. En ambos casos vuelves a la pantalla anterior.

Las macros de concurso se editan en cambio en **⚙ › Contest** (capítulos 17–20).

### Qué puedes escribir en las macros

| Escribe | Se convierte en |
|---|---|
| `{MYCALL}` | tu indicativo |
| `{CALL}` | el indicativo de la casilla de abajo |
| `{RST}` | el reporte (normalmente 599) |
| `{NR}` | el número de serie de tres cifras (con números cortos si están activados, solo con Contest activado) |
| `{NAME}` | tu nombre |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosignos con las letras unidas (con una Flex solo AR y BT) |
| `>` | desde ese punto **+2 WPM** |
| `<` | desde ese punto **−2 WPM** |

![Velocidad con > y <](manual/es/ill-speed.png)

Con `>` y `<` aceleras o frenas una parte de una macro; al final la velocidad vuelve a la base. Ejemplo: `5NN >TU<` envía «5NN» a velocidad normal y «TU» 2 WPM más rápido.

### Un QSO normal paso a paso

1. **Escucha la estación**: llévala a la línea azul (clic en su traza o doble clic en el skimmer).
2. **Toma el indicativo**: un clic en el indicativo naranja (o doble clic en la palabra).
3. **Responde** con **F5** (Respuesta). Si hay pile-up activa antes el **XIT**.
4. **Envía el reporte** con **F6** (Reporte) o, en un QSO rápido, con **F3** (599 TU).
5. **Registra** con **Ctrl + Intro** (Log QSO) y pulsa **Log**.
6. **Despídete** con **F4** (TU 73 SK).

## 16. Log QSO, Log4OM y DX cluster

### Log QSO

**Log QSO** (o **Ctrl + Intro**) abre la ventana del QSO con indicativo, frecuencia, reportes, nombre y horas. Revisa y pulsa **Log**: el QSO va a Log4OM (si está activado) y siempre se añade al archivo **Documentos › CWKey › cwkey.adi**, que cualquier programa de log puede importar. En modo Contest el QSO se registra solo con el tercer Intro.

![Log QSO](manual/es/logqso.png)

### Log4OM

CWKey habla con Log4OM con el mismo protocolo UDP que **WSJT-X y JTDX**.

1. En Log4OM abre **Settings › Program Configuration › Software Integration › Connections**.
2. Añade (si no está ya) una conexión **UDP inbound** de tipo **JT_MESSAGE** en el puerto **2237**, actívala y guarda.
3. En CWKey › ⚙ › Log y actualizaciones deja **Envío UDP** activado, formato «como WSJT-X/JTDX», dirección `127.0.0.1`, puerto `2237`.

El indicativo que escribes o en el que haces clic aparece también en Log4OM, que busca la estación. Con otro programa de log elige el formato «texto ADIF simple» o importa el archivo .adi.

### DX cluster en la cascada

CWKey muestra los indicativos del **DX cluster** en la cascada y también en el panorama del skimmer, en azul claro con ◆:

- **Con Log4OM**: en la configuración del cluster de Log4OM activa el **Cluster server** interno e introduce su puerto en ⚙ › Skimmer y spots › DX cluster (de serie 7373, dirección `127.0.0.1`).
- **Con un cluster de la red**: introduce la dirección y el puerto telnet del nodo; el login es tu indicativo.

El botón **Cluster** bajo la cascada activa y desactiva los spots, que valen 20 minutos. En sentido contrario CWKey es un pequeño cluster: Log4OM y otros programas pueden conectarse a `telnet://localhost:7300` y recibir las estaciones del skimmer.

<div class="pb"></div>

# Parte 3 — Configuración, radio por radio

El botón **⚙** arriba a la derecha abre la configuración. Está dividida en **siete pestañas**, en este orden: Estación, Conexión, Visualización, Decodificación, Skimmer y spots, Contest, Log y actualizaciones. La ventana tiene el tamaño de la pestaña más grande y no se desplaza. Abajo están **Guardar** (conserva los cambios) y **Cancelar** (deja todo como estaba). Los colores se ven enseguida mientras los eliges; Cancelar los restablece.

**Cada capítulo de esta parte es para una radio** y recoge todos los ajustes, pestaña por pestaña, tal como valen para esa radio: lee solo el capítulo de la tuya.

## 17. Configuración para SunSDR con ExpertSDR3 (TCI)

Todos los ajustes de ⚙ con una SunSDR (SunSDR2 DX, PRO, QRP) conectada por el TCI de ExpertSDR3 (capítulo 4).

### Estación

![⚙ › Estación](manual/es/v07-set-station.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automático (idioma del sistema o del instalador), Italiano, English, Español, Français, Русский o Deutsch. Vale desde el próximo arranque. | Automático |
| **Mi indicativo** | Tu indicativo: se usa en las macros para `{MYCALL}`, en el log y en el login del cluster. | — |
| **Mis zonas (CQ, ITU)** | Detectadas por el indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo. | según el indicativo |
| **Mi nombre** | Se usa en las macros para `{NAME}`. | — |
| **Reporte** | Se usa en las macros para `{RST}`. | 599 |

### Conexión

![⚙ › Conexión (SunSDR)](manual/es/v07-set-radio.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Tipo de radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) o Icom IC-7610 / IC-7760 (USB). Las filas de abajo cambian según la radio. | SunSDR |
| **Dirección** | Dónde funciona ExpertSDR3: `127.0.0.1` en el mismo PC, si no su IP. | 127.0.0.1 |
| **Puerto** | El puerto TCI, el mismo que en ExpertSDR3 › Options › TCI. | 40001 |
| **Receptor (TRX)** | Qué receptor de ExpertSDR3 usar, numerado como en ExpertSDR3 (1 = el primero, 2 = el segundo). | 1 |
| **Retardo PTT → CW (ms)** | Espera entre el paso a transmisión y el primer elemento, para los relés de amplificador y antena. | 30 |

### Visualización

![⚙ › Visualización](manual/es/v07-set-look.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Intensidad de la cascada** | Lo luminosa que es la cascada. También Ctrl + rueda sobre la cascada. | 50 |
| **Blanco de las señales fuertes** | Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran. También Mayús + rueda o el deslizador ☀. | 40 |
| **Zoom de la interfaz** | Agranda toda la ventana: Automático, 100 %…250 %. También Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automático |
| **Fuente** | Fuente del texto decodificado, de la lista del skimmer, de las teclas de macro y de la línea de transmisión. Una monoespaciada mantiene las columnas alineadas. | monoespaciada |
| **Tamaño decodificación** | Tamaño del texto decodificado (8–48). | 15 |
| **Tamaño skimmer** | Tamaño de la lista del skimmer (8–36). | 12 |
| **Tamaño botones macro** | Tamaño de las etiquetas de F1–F8 (8–28). | 11 |
| **Color del texto** | Texto decodificado y lista del skimmer: blanco, verde, amarillo, ámbar y más. Los indicativos naranjas siguen naranjas. | blanco |
| **Color de fondo** | El fondo de la ventana: negro, carbón, gris oscuro, gris pizarra, gris medio, azul medianoche, azul oscuro, azul marino, verde azulado, verde oscuro, verde bosque, morado oscuro, burdeos oscuro, marrón oscuro. La transparencia ◐ se aplica a este color. | negro |
| **Texto grande** | Una marca para quien ve poco: letras e indicativos más grandes y en negrita, cascada más alta, texto al menos 22 y skimmer al menos 16. | desactivado |
| **Colores según mi log** | Colorea los indicativos según tu archivo cwkey.adi (leído una vez al arrancar; cada QSO registrado se añade enseguida). | activado |
| **Nunca trabajado** | Color de los indicativos nuevos. | verde |
| **Trabajado en otra banda** | Color de los indicativos ya trabajados en otra banda. | amarillo |
| **Duplicado (esta banda)** | Color de los indicativos ya trabajados en esta banda. | gris |

**Los colores se ven enseguida**: cuando eliges un color la ventana principal lo toma de inmediato, así ves si te gusta. **Guardar** lo conserva, **Cancelar** (o cerrar la ventana) restablece el anterior.

![Texto grande](manual/es/v07-bigtext.png)

### Decodificación

![⚙ › Decodificación](manual/es/v07-set-decode.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Motor** | Marcado = **DeepCW** (red neuronal, muchos menos errores, unos 2 s de retardo). Sin marcar = **clásico** (inmediato, menos robusto). | DeepCW |
| **Tono desde la radio** | Lee el pitch del filtro de recepción de ExpertSDR3 o del pitch CW de SmartSDR. Déjalo activado. | activado |
| **Pitch CW (Hz)** | El pitch a usar cuando «Tono desde la radio» está desactivado (200–1500). | 600 |
| **Enganche automático** | El decodificador sigue a la estación aunque esté unas decenas de Hz desviada. Déjalo activado. | activado |
| **Umbral (clásico)** | Solo motor clásico: sensibilidad (0,25–0,75). | 0,45 |
| **Centrado automático (AFC)** | Mueve el VFO para mantener la señal en el pitch. Desactivado: el decodificador la sigue solo. También con el botón AFC. | desactivado |
| **Velocidad RX fija (clásico)** | Solo clásico; 0 = automática. | 0 |
| **Cambio de frecuencia** | Limpia la pantalla cuando giras el mando o cambias de banda (al menos 300 Hz). | activado |
| **Base de datos de indicativos** | El archivo MASTER.SCP, MASTER.DTA o SCP.DB a usar. Vacío = el que está dentro de CWKey. Con la base de datos los indicativos conocidos se vuelven naranjas y el skimmer corrige los indicativos con un punto o una raya de diferencia. | vacío |

### Skimmer y spots

![⚙ › Skimmer y spots](manual/es/v07-set-skim.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Ancho de banda** | 48, 96 o 192 kHz. Igual que los botones del skimmer. | 48 kHz |
| **Umbral de detección (dB)** | Cuánto debe sobresalir una señal del ruido para decodificarse (4–20). Más alto = menos señales débiles, menos CPU. | 5 |
| **Señales con DeepCW** | Cuántas de las señales más fuertes decodificar con la red neuronal (cada una cerca del 0,6 % de un núcleo). | 48 |
| **Espectro invertido** | Intercambia I y Q, si el espectro llega al revés. | desactivado |
| **Centro de ExpertSDR3** | «Permitir que CWKey mueva el centro del panorama»: en la franja del skimmer aparece una mano y arrastrando se mueve el centro de ExpertSDR3, por ejemplo para empezar el skimmer de 48 kHz en 14.000. El VFO no cambia; un clic sin arrastrar sintoniza como siempre. | desactivado |
| **Indicativos decodificados** | Dónde mostrar los indicativos: solo en CWKey, solo en ExpertSDR3/SmartSDR, o en ambos. | ambos |
| **Último y penúltimo 599** | Dónde mostrar las flechas 599: solo en CWKey, solo en la radio, o en ambos. | ambos |
| **Color de los spots en ExpertSDR3 / SmartSDR** | Color de los indicativos en el panorama de la radio. Fuente y tamaño los decide el programa de la radio. | verde |
| **Color último 599** / **Color penúltimo 599** | Colores de los dos 599 en el panorama de la radio. | rojo / naranja |
| **Spots a los programas de log** | El pequeño DX cluster de CWKey, servidor telnet en localhost. | activado |
| **Puerto telnet** | El puerto de ese servidor. | 7300 |
| **Cluster** | Muestra los spots del DX cluster en la cascada (también con el botón Cluster). | desactivado |
| **Dirección** (cluster) | `127.0.0.1` = Log4OM en este PC, o la dirección de un nodo DX cluster. | 127.0.0.1 |
| **Puerto telnet** (cluster) | El puerto del cluster (Log4OM: el puerto de su Cluster server). | 7373 |

El skimmer **oculta solo las filas de ruido**: cuando el QRM se lee como letras al azar (muchos `*` y `<HH>`, o casi solo E, I, T, S, H, N, 5) la fila no se muestra, así la lista contiene solo estaciones reales.

### Contest

![⚙ › Contest](manual/es/v07-set-contest.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Número de serie** | El próximo número enviado con `{NR}`, con tres cifras (001…; después de 999 pasa a 1000). Sube uno por cada QSO registrado con Contest activado. | 1 |
| **Nuevo concurso** | El botón **Volver a 001** pone el número de nuevo en 001. | — |
| **Números cortos** | En el número 0 → T y 9 → N (007 → TT7). Solo para `{NR}` con Contest activado. 599 se convierte en 5NN solo si lo escribes así en la macro. | activado |
| **Macros de concurso** | Dos columnas: a la izquierda **F1–F8**, a la derecha **Mayús + F1–F8** (⇧). Para cada tecla el nombre y el texto. Con el botón Contest activado sustituyen a las macros normales. | ver capítulo 13 |
| **Añadir al mensaje** | Los botones **+ indicativo del corresponsal** y **+ número de serie** insertan «INDICATIVO» o «NÚMERO» donde estás escribiendo. | — |

Bajo las macros hay un recordatorio del flujo: **Intro con Contest activado: F1 CQ, luego F2 intercambio, luego F3 TU y registro del QSO.** Pulsa **Guardar** para conservar las macros.

### Log y actualizaciones

![⚙ › Log y actualizaciones](manual/es/v07-set-log.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Envío UDP** | Envía el QSO al programa de log (Log4OM). | activado |
| **Formato** | Como WSJT-X/JTDX (Logged ADIF), como WSJT-X (QSO Logged) o texto ADIF simple. | WSJT-X/JTDX |
| **Dirección** | Dónde funciona el programa de log. | 127.0.0.1 |
| **Puerto UDP** | El puerto de la conexión de Log4OM. | 2237 |
| **Archivo ADIF** | El archivo al que se añade cada QSO. Vacío = Documentos › CWKey › cwkey.adi. | vacío |
| **Actualizaciones** | Consulta GitHub al arrancar y cada 2 horas por si hay una versión nueva. | activado |
| **Log para el desarrollador** | **Abrir la carpeta del log** abre la carpeta con los archivos de log; **Copiar informe** copia al portapapeles versión, sistema, radio y las últimas líneas del log (capítulo 24). | — |
| **Mostrar de nuevo** | **Configuración inicial…** reabre la ventana de bienvenida; **Ventana de contribución…** reabre la ventana de contribución. | — |

<div class="pb"></div>

## 18. Configuración para SunSDR MB1

Todos los ajustes de ⚙ con la SunSDR MB1: el TCI de ExpertSDR3 como las otras SunSDR, más el puerto CAT para el amplificador (capítulo 5).

### Estación

![⚙ › Estación](manual/es/v07-set-station.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automático (idioma del sistema o del instalador), Italiano, English, Español, Français, Русский o Deutsch. Vale desde el próximo arranque. | Automático |
| **Mi indicativo** | Tu indicativo: se usa en las macros para `{MYCALL}`, en el log y en el login del cluster. | — |
| **Mis zonas (CQ, ITU)** | Detectadas por el indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo. | según el indicativo |
| **Mi nombre** | Se usa en las macros para `{NAME}`. | — |
| **Reporte** | Se usa en las macros para `{RST}`. | 599 |

### Conexión

![⚙ › Conexión (SunSDR MB1)](manual/es/v07-set-mb1.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Tipo de radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) o Icom IC-7610 / IC-7760 (USB). Las filas de abajo cambian según la radio. | SunSDR |
| **Dirección** | Dónde funciona ExpertSDR3: `127.0.0.1` en el mismo PC, si no su IP. | 127.0.0.1 |
| **Puerto** | El puerto TCI, el mismo que en ExpertSDR3 › Options › TCI. | 40001 |
| **Receptor (TRX)** | Qué receptor de ExpertSDR3 usar, numerado como en ExpertSDR3 (1 = el primero, 2 = el segundo). | 1 |
| **Puerto CAT** | Activa el puerto CAT Kenwood para el amplificador. | activado si se eligió la MB1 en la bienvenida |
| **Puerto COM** | El puerto serie del cable hacia el amplificador. | COM1 |
| **Velocidad (baudios)** | 1200…115200, 8N1, sin control de flujo. La misma que el amplificador. | 4800 |
| **Radio emulada** | TS-2000, TS-480, TS-590S o TS-590SG. | TS-2000 |
| **Envío automático** | Envía la frecuencia de transmisión continuamente (cada medio segundo y enseguida en cada cambio), sin esperar a que se la pidan. | activado |
| **Retardo PTT → CW (ms)** | Espera entre el paso a transmisión y el primer elemento, para los relés de amplificador y antena. | 30 |

### Visualización

![⚙ › Visualización](manual/es/v07-set-look.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Intensidad de la cascada** | Lo luminosa que es la cascada. También Ctrl + rueda sobre la cascada. | 50 |
| **Blanco de las señales fuertes** | Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran. También Mayús + rueda o el deslizador ☀. | 40 |
| **Zoom de la interfaz** | Agranda toda la ventana: Automático, 100 %…250 %. También Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automático |
| **Fuente** | Fuente del texto decodificado, de la lista del skimmer, de las teclas de macro y de la línea de transmisión. Una monoespaciada mantiene las columnas alineadas. | monoespaciada |
| **Tamaño decodificación** | Tamaño del texto decodificado (8–48). | 15 |
| **Tamaño skimmer** | Tamaño de la lista del skimmer (8–36). | 12 |
| **Tamaño botones macro** | Tamaño de las etiquetas de F1–F8 (8–28). | 11 |
| **Color del texto** | Texto decodificado y lista del skimmer: blanco, verde, amarillo, ámbar y más. Los indicativos naranjas siguen naranjas. | blanco |
| **Color de fondo** | El fondo de la ventana: negro, carbón, gris oscuro, gris pizarra, gris medio, azul medianoche, azul oscuro, azul marino, verde azulado, verde oscuro, verde bosque, morado oscuro, burdeos oscuro, marrón oscuro. La transparencia ◐ se aplica a este color. | negro |
| **Texto grande** | Una marca para quien ve poco: letras e indicativos más grandes y en negrita, cascada más alta, texto al menos 22 y skimmer al menos 16. | desactivado |
| **Colores según mi log** | Colorea los indicativos según tu archivo cwkey.adi (leído una vez al arrancar; cada QSO registrado se añade enseguida). | activado |
| **Nunca trabajado** | Color de los indicativos nuevos. | verde |
| **Trabajado en otra banda** | Color de los indicativos ya trabajados en otra banda. | amarillo |
| **Duplicado (esta banda)** | Color de los indicativos ya trabajados en esta banda. | gris |

**Los colores se ven enseguida**: cuando eliges un color la ventana principal lo toma de inmediato, así ves si te gusta. **Guardar** lo conserva, **Cancelar** (o cerrar la ventana) restablece el anterior.

![Texto grande](manual/es/v07-bigtext.png)

### Decodificación

![⚙ › Decodificación](manual/es/v07-set-decode.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Motor** | Marcado = **DeepCW** (red neuronal, muchos menos errores, unos 2 s de retardo). Sin marcar = **clásico** (inmediato, menos robusto). | DeepCW |
| **Tono desde la radio** | Lee el pitch del filtro de recepción de ExpertSDR3 o del pitch CW de SmartSDR. Déjalo activado. | activado |
| **Pitch CW (Hz)** | El pitch a usar cuando «Tono desde la radio» está desactivado (200–1500). | 600 |
| **Enganche automático** | El decodificador sigue a la estación aunque esté unas decenas de Hz desviada. Déjalo activado. | activado |
| **Umbral (clásico)** | Solo motor clásico: sensibilidad (0,25–0,75). | 0,45 |
| **Centrado automático (AFC)** | Mueve el VFO para mantener la señal en el pitch. Desactivado: el decodificador la sigue solo. También con el botón AFC. | desactivado |
| **Velocidad RX fija (clásico)** | Solo clásico; 0 = automática. | 0 |
| **Cambio de frecuencia** | Limpia la pantalla cuando giras el mando o cambias de banda (al menos 300 Hz). | activado |
| **Base de datos de indicativos** | El archivo MASTER.SCP, MASTER.DTA o SCP.DB a usar. Vacío = el que está dentro de CWKey. Con la base de datos los indicativos conocidos se vuelven naranjas y el skimmer corrige los indicativos con un punto o una raya de diferencia. | vacío |

### Skimmer y spots

![⚙ › Skimmer y spots](manual/es/v07-set-skim.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Ancho de banda** | 48, 96 o 192 kHz. Igual que los botones del skimmer. | 48 kHz |
| **Umbral de detección (dB)** | Cuánto debe sobresalir una señal del ruido para decodificarse (4–20). Más alto = menos señales débiles, menos CPU. | 5 |
| **Señales con DeepCW** | Cuántas de las señales más fuertes decodificar con la red neuronal (cada una cerca del 0,6 % de un núcleo). | 48 |
| **Espectro invertido** | Intercambia I y Q, si el espectro llega al revés. | desactivado |
| **Centro de ExpertSDR3** | «Permitir que CWKey mueva el centro del panorama»: en la franja del skimmer aparece una mano y arrastrando se mueve el centro de ExpertSDR3, por ejemplo para empezar el skimmer de 48 kHz en 14.000. El VFO no cambia; un clic sin arrastrar sintoniza como siempre. | desactivado |
| **Indicativos decodificados** | Dónde mostrar los indicativos: solo en CWKey, solo en ExpertSDR3/SmartSDR, o en ambos. | ambos |
| **Último y penúltimo 599** | Dónde mostrar las flechas 599: solo en CWKey, solo en la radio, o en ambos. | ambos |
| **Color de los spots en ExpertSDR3 / SmartSDR** | Color de los indicativos en el panorama de la radio. Fuente y tamaño los decide el programa de la radio. | verde |
| **Color último 599** / **Color penúltimo 599** | Colores de los dos 599 en el panorama de la radio. | rojo / naranja |
| **Spots a los programas de log** | El pequeño DX cluster de CWKey, servidor telnet en localhost. | activado |
| **Puerto telnet** | El puerto de ese servidor. | 7300 |
| **Cluster** | Muestra los spots del DX cluster en la cascada (también con el botón Cluster). | desactivado |
| **Dirección** (cluster) | `127.0.0.1` = Log4OM en este PC, o la dirección de un nodo DX cluster. | 127.0.0.1 |
| **Puerto telnet** (cluster) | El puerto del cluster (Log4OM: el puerto de su Cluster server). | 7373 |

El skimmer **oculta solo las filas de ruido**: cuando el QRM se lee como letras al azar (muchos `*` y `<HH>`, o casi solo E, I, T, S, H, N, 5) la fila no se muestra, así la lista contiene solo estaciones reales.

### Contest

![⚙ › Contest](manual/es/v07-set-contest.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Número de serie** | El próximo número enviado con `{NR}`, con tres cifras (001…; después de 999 pasa a 1000). Sube uno por cada QSO registrado con Contest activado. | 1 |
| **Nuevo concurso** | El botón **Volver a 001** pone el número de nuevo en 001. | — |
| **Números cortos** | En el número 0 → T y 9 → N (007 → TT7). Solo para `{NR}` con Contest activado. 599 se convierte en 5NN solo si lo escribes así en la macro. | activado |
| **Macros de concurso** | Dos columnas: a la izquierda **F1–F8**, a la derecha **Mayús + F1–F8** (⇧). Para cada tecla el nombre y el texto. Con el botón Contest activado sustituyen a las macros normales. | ver capítulo 13 |
| **Añadir al mensaje** | Los botones **+ indicativo del corresponsal** y **+ número de serie** insertan «INDICATIVO» o «NÚMERO» donde estás escribiendo. | — |

Bajo las macros hay un recordatorio del flujo: **Intro con Contest activado: F1 CQ, luego F2 intercambio, luego F3 TU y registro del QSO.** Pulsa **Guardar** para conservar las macros.

### Log y actualizaciones

![⚙ › Log y actualizaciones](manual/es/v07-set-log.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Envío UDP** | Envía el QSO al programa de log (Log4OM). | activado |
| **Formato** | Como WSJT-X/JTDX (Logged ADIF), como WSJT-X (QSO Logged) o texto ADIF simple. | WSJT-X/JTDX |
| **Dirección** | Dónde funciona el programa de log. | 127.0.0.1 |
| **Puerto UDP** | El puerto de la conexión de Log4OM. | 2237 |
| **Archivo ADIF** | El archivo al que se añade cada QSO. Vacío = Documentos › CWKey › cwkey.adi. | vacío |
| **Actualizaciones** | Consulta GitHub al arrancar y cada 2 horas por si hay una versión nueva. | activado |
| **Log para el desarrollador** | **Abrir la carpeta del log** abre la carpeta con los archivos de log; **Copiar informe** copia al portapapeles versión, sistema, radio y las últimas líneas del log (capítulo 24). | — |
| **Mostrar de nuevo** | **Configuración inicial…** reabre la ventana de bienvenida; **Ventana de contribución…** reabre la ventana de contribución. | — |

<div class="pb"></div>

## 19. Configuración para FlexRadio (SmartSDR)

Todos los ajustes de ⚙ con un FlexRadio de las series 6000 u 8000 y SmartSDR (capítulo 6).

### Estación

![⚙ › Estación](manual/es/v07-set-station.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automático (idioma del sistema o del instalador), Italiano, English, Español, Français, Русский o Deutsch. Vale desde el próximo arranque. | Automático |
| **Mi indicativo** | Tu indicativo: se usa en las macros para `{MYCALL}`, en el log y en el login del cluster. | — |
| **Mis zonas (CQ, ITU)** | Detectadas por el indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo. | según el indicativo |
| **Mi nombre** | Se usa en las macros para `{NAME}`. | — |
| **Reporte** | Se usa en las macros para `{RST}`. | 599 |

### Conexión

![⚙ › Conexión (FlexRadio)](manual/es/v07-set-flex.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Tipo de radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) o Icom IC-7610 / IC-7760 (USB). Las filas de abajo cambian según la radio. | SunSDR |
| **Dirección de la radio** | Vacía = CWKey encuentra la radio en la red. Escribe la IP solo si no se encuentra. | vacía |
| **Puerto** | El puerto de la API de SmartSDR. | 4992 |
| **Slice** | Automática (la que tiene TX) o una slice fija de la A a la H. | Automática |
| **Canal DAX** | El canal DAX para el audio; el skimmer usa DAX IQ con el mismo número (1–4). Con dos operadores en la misma radio, cada uno el suyo. | 1 |
| **Retardo PTT → CW (ms)** | Con un Flex el retardo se ajusta en SmartSDR: Settings › Radio Setup › TX › TX Delay. | en SmartSDR |

### Visualización

![⚙ › Visualización](manual/es/v07-set-look.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Intensidad de la cascada** | Lo luminosa que es la cascada. También Ctrl + rueda sobre la cascada. | 50 |
| **Blanco de las señales fuertes** | Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran. También Mayús + rueda o el deslizador ☀. | 40 |
| **Zoom de la interfaz** | Agranda toda la ventana: Automático, 100 %…250 %. También Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automático |
| **Fuente** | Fuente del texto decodificado, de la lista del skimmer, de las teclas de macro y de la línea de transmisión. Una monoespaciada mantiene las columnas alineadas. | monoespaciada |
| **Tamaño decodificación** | Tamaño del texto decodificado (8–48). | 15 |
| **Tamaño skimmer** | Tamaño de la lista del skimmer (8–36). | 12 |
| **Tamaño botones macro** | Tamaño de las etiquetas de F1–F8 (8–28). | 11 |
| **Color del texto** | Texto decodificado y lista del skimmer: blanco, verde, amarillo, ámbar y más. Los indicativos naranjas siguen naranjas. | blanco |
| **Color de fondo** | El fondo de la ventana: negro, carbón, gris oscuro, gris pizarra, gris medio, azul medianoche, azul oscuro, azul marino, verde azulado, verde oscuro, verde bosque, morado oscuro, burdeos oscuro, marrón oscuro. La transparencia ◐ se aplica a este color. | negro |
| **Texto grande** | Una marca para quien ve poco: letras e indicativos más grandes y en negrita, cascada más alta, texto al menos 22 y skimmer al menos 16. | desactivado |
| **Colores según mi log** | Colorea los indicativos según tu archivo cwkey.adi (leído una vez al arrancar; cada QSO registrado se añade enseguida). | activado |
| **Nunca trabajado** | Color de los indicativos nuevos. | verde |
| **Trabajado en otra banda** | Color de los indicativos ya trabajados en otra banda. | amarillo |
| **Duplicado (esta banda)** | Color de los indicativos ya trabajados en esta banda. | gris |

**Los colores se ven enseguida**: cuando eliges un color la ventana principal lo toma de inmediato, así ves si te gusta. **Guardar** lo conserva, **Cancelar** (o cerrar la ventana) restablece el anterior.

![Texto grande](manual/es/v07-bigtext.png)

### Decodificación

![⚙ › Decodificación](manual/es/v07-set-decode.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Motor** | Marcado = **DeepCW** (red neuronal, muchos menos errores, unos 2 s de retardo). Sin marcar = **clásico** (inmediato, menos robusto). | DeepCW |
| **Tono desde la radio** | Lee el pitch del filtro de recepción de ExpertSDR3 o del pitch CW de SmartSDR. Déjalo activado. | activado |
| **Pitch CW (Hz)** | El pitch a usar cuando «Tono desde la radio» está desactivado (200–1500). | 600 |
| **Enganche automático** | El decodificador sigue a la estación aunque esté unas decenas de Hz desviada. Déjalo activado. | activado |
| **Umbral (clásico)** | Solo motor clásico: sensibilidad (0,25–0,75). | 0,45 |
| **Centrado automático (AFC)** | Mueve el VFO para mantener la señal en el pitch. Desactivado: el decodificador la sigue solo. También con el botón AFC. | desactivado |
| **Velocidad RX fija (clásico)** | Solo clásico; 0 = automática. | 0 |
| **Cambio de frecuencia** | Limpia la pantalla cuando giras el mando o cambias de banda (al menos 300 Hz). | activado |
| **Base de datos de indicativos** | El archivo MASTER.SCP, MASTER.DTA o SCP.DB a usar. Vacío = el que está dentro de CWKey. Con la base de datos los indicativos conocidos se vuelven naranjas y el skimmer corrige los indicativos con un punto o una raya de diferencia. | vacío |

### Skimmer y spots

![⚙ › Skimmer y spots](manual/es/v10-set-skim-flex.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Ancho de banda** | 48, 96 o 192 kHz. Igual que los botones del skimmer. | 48 kHz |
| **Umbral de detección (dB)** | Cuánto debe sobresalir una señal del ruido para decodificarse (4–20). Más alto = menos señales débiles, menos CPU. | 5 |
| **Señales con DeepCW** | Cuántas de las señales más fuertes decodificar con la red neuronal (cada una cerca del 0,6 % de un núcleo). | 48 |
| **Espectro invertido** | Intercambia I y Q, si el espectro llega al revés. | desactivado |
| **Indicativos decodificados** | Dónde mostrar los indicativos: solo en CWKey, solo en ExpertSDR3/SmartSDR, o en ambos. | ambos |
| **Último y penúltimo 599** | Dónde mostrar las flechas 599: solo en CWKey, solo en la radio, o en ambos. | ambos |
| **Color de los spots en ExpertSDR3 / SmartSDR** | Color de los indicativos en el panorama de la radio. Fuente y tamaño los decide el programa de la radio. | verde |
| **Color último 599** / **Color penúltimo 599** | Colores de los dos 599 en el panorama de la radio. | rojo / naranja |
| **Spots a los programas de log** | El pequeño DX cluster de CWKey, servidor telnet en localhost. | activado |
| **Puerto telnet** | El puerto de ese servidor. | 7300 |
| **Cluster** | Muestra los spots del DX cluster en la cascada (también con el botón Cluster). | desactivado |
| **Dirección** (cluster) | `127.0.0.1` = Log4OM en este PC, o la dirección de un nodo DX cluster. | 127.0.0.1 |
| **Puerto telnet** (cluster) | El puerto del cluster (Log4OM: el puerto de su Cluster server). | 7373 |

El skimmer **oculta solo las filas de ruido**: cuando el QRM se lee como letras al azar (muchos `*` y `<HH>`, o casi solo E, I, T, S, H, N, 5) la fila no se muestra, así la lista contiene solo estaciones reales.

### Contest

![⚙ › Contest](manual/es/v07-set-contest.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Número de serie** | El próximo número enviado con `{NR}`, con tres cifras (001…; después de 999 pasa a 1000). Sube uno por cada QSO registrado con Contest activado. | 1 |
| **Nuevo concurso** | El botón **Volver a 001** pone el número de nuevo en 001. | — |
| **Números cortos** | En el número 0 → T y 9 → N (007 → TT7). Solo para `{NR}` con Contest activado. 599 se convierte en 5NN solo si lo escribes así en la macro. | activado |
| **Macros de concurso** | Dos columnas: a la izquierda **F1–F8**, a la derecha **Mayús + F1–F8** (⇧). Para cada tecla el nombre y el texto. Con el botón Contest activado sustituyen a las macros normales. | ver capítulo 13 |
| **Añadir al mensaje** | Los botones **+ indicativo del corresponsal** y **+ número de serie** insertan «INDICATIVO» o «NÚMERO» donde estás escribiendo. | — |

Bajo las macros hay un recordatorio del flujo: **Intro con Contest activado: F1 CQ, luego F2 intercambio, luego F3 TU y registro del QSO.** Pulsa **Guardar** para conservar las macros.

### Log y actualizaciones

![⚙ › Log y actualizaciones](manual/es/v07-set-log.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Envío UDP** | Envía el QSO al programa de log (Log4OM). | activado |
| **Formato** | Como WSJT-X/JTDX (Logged ADIF), como WSJT-X (QSO Logged) o texto ADIF simple. | WSJT-X/JTDX |
| **Dirección** | Dónde funciona el programa de log. | 127.0.0.1 |
| **Puerto UDP** | El puerto de la conexión de Log4OM. | 2237 |
| **Archivo ADIF** | El archivo al que se añade cada QSO. Vacío = Documentos › CWKey › cwkey.adi. | vacío |
| **Actualizaciones** | Consulta GitHub al arrancar y cada 2 horas por si hay una versión nueva. | activado |
| **Log para el desarrollador** | **Abrir la carpeta del log** abre la carpeta con los archivos de log; **Copiar informe** copia al portapapeles versión, sistema, radio y las últimas líneas del log (capítulo 24). | — |
| **Mostrar de nuevo** | **Configuración inicial…** reabre la ventana de bienvenida; **Ventana de contribución…** reabre la ventana de contribución. | — |

<div class="pb"></div>

## 20. Configuración para Icom IC-7610 / IC-7760

Todos los ajustes de ⚙ con un Icom IC-7610 o IC-7760 conectado por USB (capítulo 7).

### Estación

![⚙ › Estación](manual/es/v07-set-station.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automático (idioma del sistema o del instalador), Italiano, English, Español, Français, Русский o Deutsch. Vale desde el próximo arranque. | Automático |
| **Mi indicativo** | Tu indicativo: se usa en las macros para `{MYCALL}`, en el log y en el login del cluster. | — |
| **Mis zonas (CQ, ITU)** | Detectadas por el indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo. | según el indicativo |
| **Mi nombre** | Se usa en las macros para `{NAME}`. | — |
| **Reporte** | Se usa en las macros para `{RST}`. | 599 |

### Conexión

![⚙ › Conexión (Icom)](manual/es/v08-set-icom.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Tipo de radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) o Icom IC-7610 / IC-7760 (USB). Las filas de abajo cambian según la radio. | SunSDR |
| **Puerto USB** | **Automático**: CWKey prueba los puertos COM y usa el que responde la radio (encuentra solo velocidad y dirección CI-V). O elige el puerto COM del cable CI-V. | Automático |
| **Retardo PTT → CW (ms)** | Con un Icom el retardo se ajusta en la radio (BK-IN Delay). | en la radio |

### Visualización

![⚙ › Visualización](manual/es/v07-set-look.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Intensidad de la cascada** | Lo luminosa que es la cascada. También Ctrl + rueda sobre la cascada. | 50 |
| **Blanco de las señales fuertes** | Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran. También Mayús + rueda o el deslizador ☀. | 40 |
| **Zoom de la interfaz** | Agranda toda la ventana: Automático, 100 %…250 %. También Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automático |
| **Fuente** | Fuente del texto decodificado, de la lista del skimmer, de las teclas de macro y de la línea de transmisión. Una monoespaciada mantiene las columnas alineadas. | monoespaciada |
| **Tamaño decodificación** | Tamaño del texto decodificado (8–48). | 15 |
| **Tamaño skimmer** | Tamaño de la lista del skimmer (8–36). | 12 |
| **Tamaño botones macro** | Tamaño de las etiquetas de F1–F8 (8–28). | 11 |
| **Color del texto** | Texto decodificado y lista del skimmer: blanco, verde, amarillo, ámbar y más. Los indicativos naranjas siguen naranjas. | blanco |
| **Color de fondo** | El fondo de la ventana: negro, carbón, gris oscuro, gris pizarra, gris medio, azul medianoche, azul oscuro, azul marino, verde azulado, verde oscuro, verde bosque, morado oscuro, burdeos oscuro, marrón oscuro. La transparencia ◐ se aplica a este color. | negro |
| **Texto grande** | Una marca para quien ve poco: letras e indicativos más grandes y en negrita, cascada más alta, texto al menos 22 y skimmer al menos 16. | desactivado |
| **Colores según mi log** | Colorea los indicativos según tu archivo cwkey.adi (leído una vez al arrancar; cada QSO registrado se añade enseguida). | activado |
| **Nunca trabajado** | Color de los indicativos nuevos. | verde |
| **Trabajado en otra banda** | Color de los indicativos ya trabajados en otra banda. | amarillo |
| **Duplicado (esta banda)** | Color de los indicativos ya trabajados en esta banda. | gris |

**Los colores se ven enseguida**: cuando eliges un color la ventana principal lo toma de inmediato, así ves si te gusta. **Guardar** lo conserva, **Cancelar** (o cerrar la ventana) restablece el anterior.

![Texto grande](manual/es/v07-bigtext.png)

### Decodificación

![⚙ › Decodificación](manual/es/v07-set-decode.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Motor** | Marcado = **DeepCW** (red neuronal, muchos menos errores, unos 2 s de retardo). Sin marcar = **clásico** (inmediato, menos robusto). | DeepCW |
| **Tono desde la radio** | Lee el pitch del filtro de recepción de ExpertSDR3 o del pitch CW de SmartSDR. Déjalo activado. | activado |
| **Pitch CW (Hz)** | El pitch a usar cuando «Tono desde la radio» está desactivado (200–1500). | 600 |
| **Enganche automático** | El decodificador sigue a la estación aunque esté unas decenas de Hz desviada. Déjalo activado. | activado |
| **Umbral (clásico)** | Solo motor clásico: sensibilidad (0,25–0,75). | 0,45 |
| **Centrado automático (AFC)** | Mueve el VFO para mantener la señal en el pitch. Desactivado: el decodificador la sigue solo. También con el botón AFC. | desactivado |
| **Velocidad RX fija (clásico)** | Solo clásico; 0 = automática. | 0 |
| **Cambio de frecuencia** | Limpia la pantalla cuando giras el mando o cambias de banda (al menos 300 Hz). | activado |
| **Base de datos de indicativos** | El archivo MASTER.SCP, MASTER.DTA o SCP.DB a usar. Vacío = el que está dentro de CWKey. Con la base de datos los indicativos conocidos se vuelven naranjas y el skimmer corrige los indicativos con un punto o una raya de diferencia. | vacío |

### Skimmer y spots

![⚙ › Skimmer y spots](manual/es/v10-set-skim-icom.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Ancho de banda** | 48, 96 o 192 kHz. Igual que los botones del skimmer. | 48 kHz |
| **Umbral de detección (dB)** | Cuánto debe sobresalir una señal del ruido para decodificarse (4–20). Más alto = menos señales débiles, menos CPU. | 5 |
| **Señales con DeepCW** | Cuántas de las señales más fuertes decodificar con la red neuronal (cada una cerca del 0,6 % de un núcleo). | 48 |
| **Espectro invertido** | Intercambia I y Q, si el espectro llega al revés. | desactivado |
| **Indicativos decodificados** | Dónde mostrar los indicativos: solo en CWKey, solo en ExpertSDR3/SmartSDR, o en ambos. | ambos |
| **Último y penúltimo 599** | Dónde mostrar las flechas 599: solo en CWKey, solo en la radio, o en ambos. | ambos |
| **Color de los spots en ExpertSDR3 / SmartSDR** | Color de los indicativos en el panorama de la radio. Fuente y tamaño los decide el programa de la radio. | verde |
| **Color último 599** / **Color penúltimo 599** | Colores de los dos 599 en el panorama de la radio. | rojo / naranja |
| **Spots a los programas de log** | El pequeño DX cluster de CWKey, servidor telnet en localhost. | activado |
| **Puerto telnet** | El puerto de ese servidor. | 7300 |
| **Cluster** | Muestra los spots del DX cluster en la cascada (también con el botón Cluster). | desactivado |
| **Dirección** (cluster) | `127.0.0.1` = Log4OM en este PC, o la dirección de un nodo DX cluster. | 127.0.0.1 |
| **Puerto telnet** (cluster) | El puerto del cluster (Log4OM: el puerto de su Cluster server). | 7373 |

El skimmer **oculta solo las filas de ruido**: cuando el QRM se lee como letras al azar (muchos `*` y `<HH>`, o casi solo E, I, T, S, H, N, 5) la fila no se muestra, así la lista contiene solo estaciones reales.

Con un Icom los spots se quedan solo en CWKey: la radio no los muestra, así que las opciones para el panorama de la radio no tienen efecto.

### Contest

![⚙ › Contest](manual/es/v07-set-contest.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Número de serie** | El próximo número enviado con `{NR}`, con tres cifras (001…; después de 999 pasa a 1000). Sube uno por cada QSO registrado con Contest activado. | 1 |
| **Nuevo concurso** | El botón **Volver a 001** pone el número de nuevo en 001. | — |
| **Números cortos** | En el número 0 → T y 9 → N (007 → TT7). Solo para `{NR}` con Contest activado. 599 se convierte en 5NN solo si lo escribes así en la macro. | activado |
| **Macros de concurso** | Dos columnas: a la izquierda **F1–F8**, a la derecha **Mayús + F1–F8** (⇧). Para cada tecla el nombre y el texto. Con el botón Contest activado sustituyen a las macros normales. | ver capítulo 13 |
| **Añadir al mensaje** | Los botones **+ indicativo del corresponsal** y **+ número de serie** insertan «INDICATIVO» o «NÚMERO» donde estás escribiendo. | — |

Bajo las macros hay un recordatorio del flujo: **Intro con Contest activado: F1 CQ, luego F2 intercambio, luego F3 TU y registro del QSO.** Pulsa **Guardar** para conservar las macros.

### Log y actualizaciones

![⚙ › Log y actualizaciones](manual/es/v07-set-log.png)

| Ajuste | Qué hace | De serie |
|---|---|---|
| **Envío UDP** | Envía el QSO al programa de log (Log4OM). | activado |
| **Formato** | Como WSJT-X/JTDX (Logged ADIF), como WSJT-X (QSO Logged) o texto ADIF simple. | WSJT-X/JTDX |
| **Dirección** | Dónde funciona el programa de log. | 127.0.0.1 |
| **Puerto UDP** | El puerto de la conexión de Log4OM. | 2237 |
| **Archivo ADIF** | El archivo al que se añade cada QSO. Vacío = Documentos › CWKey › cwkey.adi. | vacío |
| **Actualizaciones** | Consulta GitHub al arrancar y cada 2 horas por si hay una versión nueva. | activado |
| **Log para el desarrollador** | **Abrir la carpeta del log** abre la carpeta con los archivos de log; **Copiar informe** copia al portapapeles versión, sistema, radio y las últimas líneas del log (capítulo 24). | — |
| **Mostrar de nuevo** | **Configuración inicial…** reabre la ventana de bienvenida; **Ventana de contribución…** reabre la ventana de contribución. | — |

<div class="pb"></div>

# Parte 4 — Más

## 21. Ventana transparente, color de fondo y zoom

![CWKey transparente sobre el panorama (simulada)](manual/es/ill-trasparenza.png)

CWKey está pensado para quedarse **encima** de ExpertSDR3 o SmartSDR sin taparlos.

- **Color de fondo**: **negro** de serie. Elige entre 14 colores oscuros en ⚙ › Visualización; lo ves enseguida.
- **◐**: ajusta la **transparencia** del fondo, sobre el color elegido. Clic: un paso (15 %) más transparente; tras el mínimo vuelve a opaco. Rueda sobre ◐: más o menos transparente. Texto, letras y botones siguen nítidos.
- **📌**: mantiene la ventana **siempre encima** (azul = activado).
- **Zoom**: mantén **Ctrl** y pulsa **+** para agrandar todo, **−** para reducir, **0** para volver a lo normal (en el Mac también **Cmd**). O ⚙ › Visualización › Zoom de la interfaz.

La posición y el tamaño de la ventana se recuerdan.

## 22. Atajos y ratón

| Tecla o gesto | Qué hace |
|---|---|
| F1…F8 | macros del primer banco (con Contest activado: macros de concurso) |
| Mayús + F1…F8 | macros del segundo banco |
| Intro en la línea de texto | envía el texto escrito |
| Intro en la casilla Indicativo (Contest activado) | CQ, luego intercambio, luego TU y registro |
| Esc | para la transmisión |
| Ctrl + Intro | Log QSO |
| Ctrl + Supr | limpia la pantalla de decodificación |
| Ctrl + «+» / «−» / 0 | agrandar / reducir / tamaño normal |
| Clic en la cascada | la radio va a esa señal |
| Rueda en la cascada | velocidad (Ctrl: intensidad, Mayús: blanco) |
| Clic en la insignia XIT | XIT activado / desactivado |
| Flechas ⌃ ⌄ o rueda en XIT | ±10 Hz (Mayús + rueda: ±1 Hz) |
| Clic derecho en XIT | cambia el signo del split |
| Flechas ⌃ ⌄ o rueda en WPM | ±1 WPM |
| Clic en el panorama del skimmer | escuchas en el VFO A |
| Clic derecho en el panorama | transmites en split en el VFO B |
| Rueda en el panorama | zoom |
| Clic en la línea Pile Up | transmites en la frecuencia «próximo» |
| Doble clic en una fila del skimmer | va a esa estación y abre Decodificar |
| Clic en un indicativo naranja | lo copia en la casilla Indicativo |
| Doble clic en una palabra | la comprueba con cty.dat y la copia si es un indicativo |
| Clic derecho en la línea TX naranja | borra el historial de transmisión |
| Rueda o clic en ◐ | transparencia del fondo |

## 23. Problemas frecuentes

- **SunSDR o MB1: el punto sigue gris**: el TCI de ExpertSDR3 no está activado, o dirección y puerto en ⚙ › Conexión son incorrectos (el puerto debe coincidir con ExpertSDR3, normalmente 40001). Con dos PC comprueba también el cortafuegos.
- **El punto está naranja**: la radio no está en CW, o ExpertSDR3 aún no ha enviado su estado.
- **No se decodifica nada**: la señal debe estar cerca de la línea azul. Guarda el audio con **● Rec** y envíalo.
- **Las letras llegan tarde**: normal con DeepCW (unos 2 s). Para una respuesta inmediata elige el motor clásico.
- **Al transmitir se corta el primer punto**: aumenta **Retardo PTT → CW** (con una Flex el TX Delay de SmartSDR).
- **El skimmer ralentiza el PC**: usa 48 kHz, sube el umbral de detección o baja las señales con DeepCW.
- **Falta en el skimmer una estación que oigo**: puede estar por debajo del umbral de detección, o es una baliza o una línea repetida sin indicativo (capítulo 11). Desactiva CQ only y New only.
- **MB1: el amplificador no cambia de banda**: ver capítulo 5, «Si no funciona».
- **El QSO no llega a Log4OM**: comprueba la conexión UDP 2237 JT_MESSAGE en Log4OM y «Envío UDP» en CWKey. El QSO está de todas formas en el archivo .adi.
- **No hay indicativos del cluster**: Cluster server de Log4OM activado, puerto en ⚙ y botón **Cluster** activado.
- **No hay spots en ExpertSDR3 o SmartSDR**: en ⚙ › Skimmer y spots elige la radio o «ambos», y mantén el skimmer activado.
- **Contest: el número no sube**: sube solo después de registrar, con Contest activado (tercer Intro o Log QSO).
- **Contest: salen las macros equivocadas**: con Contest activado se usan las macros de ⚙ › Contest; desactiva Contest para las normales.
- **DX Alert no parpadea**: el skimmer debe estar activado y el DX dentro de la banda vigilada (48/96/192 kHz).
- **El programa está en inglés pero lo quiero en español**: elige Español en ⚙ › Estación y reinicia.
- **Flex: punto gris**: ¿SmartSDR abierto y conectado? Prueba a escribir la IP de la radio en ⚙. Comprueba el cortafuegos (capítulo 6).
- **Flex: punto verde pero cascada y skimmer vacíos**: el cortafuegos bloquea UDP. Sigue el paso 2 del capítulo 6.
- **Flex: las macros no transmiten**: activa el break-in y comprueba la slice con TX.
- **Flex: sin audio**: el canal DAX está ocupado; cierra SmartSDR DAX o usa el canal 2.
- **Flex con dos operadores: un CWKey para la decodificación del otro**: los dos valores de **Canal DAX** en ⚙ deben ser distintos y coincidir con el DAX IQ de los dos panadapters en SmartSDR (capítulo 6).
- **Icom: punto gris, «no encontrada en los puertos COM»**: cable en la toma correcta ([USB 1] IC-7610, [USB B] del controlador IC-7760), «USB Driver» de Icom instalado, ningún otro programa (log, WSJT-X…) ocupando el puerto COM. Prueba a elegir el puerto COM a mano en ⚙.
- **Icom: frecuencia correcta pero sin decodificación y skimmer vacío**: falta el IQ. Cable USB 3.0 en la toma [USB 2] (IC-7610) o [USB] del módulo RF (IC-7760), un puerto USB 3.0 del PC sin hub, «USB I/Q Package» instalado, **HDSDR cerrado** (capítulo 7).
- **Icom: las macros no transmiten**: pon **BK-IN** en SEMI o FULL y comprueba que la radio está en CW.
- **macOS dice que la app está dañada**: usa `xattr -cr /Applications/CWKey.app` (capítulo 2).

## 24. Informar de un problema y enviar el archivo de log

La forma más rápida de que se arregle un problema es enviar al desarrollador el **archivo de log** de CWKey, un archivo de texto donde CWKey escribe todo lo que pasa con la radio.

| Sistema | Carpeta | Archivo |
|---|---|---|
| Windows | `C:\Users\<nombre>\Documents\CWKey` | **cwkey-log_…txt** |
| macOS | `~/Documents/CWKey` | **cwkey-log_…txt** |
| Linux | `~/Documents/CWKey` (o la carpeta personal) | **cwkey-log_…txt** |

En cada arranque CWKey abre un log nuevo, con **indicativo, radio, fecha y hora** en el nombre, por ejemplo `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: quien lo recibe sabe enseguida de quién es y de cuándo. CWKey guarda los **10 últimos** y borra los más antiguos.

No hace falta buscarlo: en **⚙ › Log y actualizaciones** pulsa **Abrir la carpeta del log**; el más reciente es el de fecha y hora más recientes.

1. **Reproduce el problema**, para que quede en el log.
2. Pasa el ratón sobre el **punto** y apunta el mensaje.
3. En ⚙ › Log y actualizaciones pulsa **Copiar informe**: versión, sistema, radio y las últimas líneas del log van al portapapeles. Pégalos (Ctrl + V) en un mensaje.
4. **Cierra CWKey** y adjunta el **log más reciente** a una incidencia en <https://github.com/IZ0JNY/CWKey/issues>, o envíalo a IZ0JNY.
5. Escribe la **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), el **sistema** (Windows 11, macOS…), la **versión de CWKey** (en ©) y **qué hiciste** antes del problema.

### Log detallado (desde la 1.2)

En **⚙ › Log y actualizaciones** está la casilla **Log detallado**. Activada, el log recoge también cada indicativo leído por el skimmer (frecuencia, dB, WPM y texto), cada spot enviado por el puerto Telnet, los programas que se conectan al puerto de spots, los cambios de estado de la radio y el IQ recibido cada minuto. Solo sirve para pruebas: actívala cuando el desarrollador te lo pida y desactívala después. Cada copia de CWKey (capítulo 28) escribe su propio archivo, con el nombre de la sesión en el nombre del archivo.

## 25. Contribución voluntaria

CWKey es **gratuito para todos** y nace de la pasión por el CW. Si te gusta y lo usas con regularidad, considera enviar una pequeña contribución a quien lo ha desarrollado: hasta un pequeño gesto ayuda a que crezca.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribuir con PayPal (lo que quieras)</a></div>

En el programa la misma ventana se abre desde **©** (créditos) y desde **⚙ › Log y actualizaciones › Ventana de contribución…**

Al pie de la ventana de contribución y en los créditos está la lista de **Donantes**, quienes ya han contribuido: ¡gracias! La lista está también en la ventana de bienvenida y CWKey la actualiza sola desde GitHub en cada arranque.

![Créditos](manual/es/v09-credits.png)

¡Gracias! 73 de IZ0JNY.


## 26. Conectar un Yaesu FTDX10 (USB, CAT)

Con el **FTDX10** basta **un cable USB** entre la radio y el PC. El controlador **CP210x** de Silicon Labs crea dos puertos COM, **Enhanced COM Port** (CAT) y **Standard COM Port**, y la tarjeta de sonido **USB Audio CODEC** de la radio.

> El FTDX10 envía al PC **solo audio**, no IQ: la decodificación y el skimmer funcionan con las estaciones **dentro del filtro de la radio**. No hay skimmer de toda la banda. El audio de la radio funciona en **Windows y Linux**; en Mac todavía no.

### Paso a paso

1. Instala el controlador **CP210x** (web de Yaesu o Silicon Labs), conecta el cable USB y enciende la radio.
2. En el menú de la radio mira **CAT RATE** (38400 de serie).
3. En CWKey abre **⚙ › Conexión** y en **Tipo de radio** elige **Yaesu FTDX10 (USB, CAT)**.
4. **Puerto CAT**: deja **Automático** (CWKey prueba los puertos y usa aquel en el que responde el FTDX10) o elige el **Enhanced COM Port**.
5. **Velocidad (CAT RATE)**: la misma que en el menú de la radio.
6. **Transmisión CW**:
    - **Keyer de la radio (vía CAT)**: las macros las envía el keyer del FTDX10. CWKey escribe el texto en una **Memoria del keyer** (1–5): el mensaje que había se lee antes y se repone igual tras transmitir. Deja el **break-in** activado.
    - **DTR/RTS de un puerto COM**: CWKey manipula con la línea DTR o RTS, normalmente en el **Standard COM Port**. En el menú de la radio pon las mismas líneas (PC KEYING). **PTT**: CAT, DTR, RTS o ninguno (break-in de la radio).
7. **Tarjeta de sonido**: deja **Automática**. CWKey toma la «USB Audio CODEC» de la radio aunque el PC tenga otras tarjetas «CODEC» (por ejemplo un microHAM). Elige una de la lista solo si la automática se equivoca.
8. Pulsa **Guardar**. Al conectar, CWKey pone la radio en CW.

![Ajustes del FTDX10](manual/en/v12-ftdx10.png)

### Si no funciona

- «CAT … no accesible»: ¿radio encendida? ¿cable USB y controlador CP210x? ¿mismo **CAT RATE** en la radio y en CWKey? ¿otro programa (log, OmniRig) usa el mismo puerto?
- Sin decodificación: en el log (capítulo 24) busca la línea «audio de la radio de …» y comprueba que sea la tarjeta de la radio; si no, elige la tarjeta correcta en ⚙ › Conexión › Tarjeta de sonido.

## 27. Conectar un Icom IC-7300 (USB)

Con el **IC-7300** basta **un cable USB** en la toma **[USB]** de detrás de la radio. El **USB Driver** de Icom crea el puerto COM del CI-V y la tarjeta de sonido **USB Audio CODEC**.

> El IC-7300 no tiene salida IQ: la decodificación y el skimmer funcionan con las estaciones **dentro del filtro de la radio** (unos 3 kHz). El panorama en CWKey es el **scope de la radio**, con botones de ancho ±10, 25, 50 y 100 kHz. El audio de la radio funciona en **Windows y Linux**; en Mac todavía no.

### Paso a paso

1. Instala el **USB Driver** desde la web de Icom (Support › Downloads), conecta el cable y enciende la radio.
2. En la radio: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* y **CI-V USB Baud Rate** = *115200*. En **Connectors**: **ACC/USB Output Select** = *AF*.
3. En CWKey abre **⚙ › Conexión** y en **Tipo de radio** elige **Icom IC-7300 (USB)**.
4. **Puerto USB**: deja **Automático** (CWKey encuentra solo el puerto en el que responde la radio).
5. **Tarjeta de sonido**: deja **Automática** (la «USB Audio CODEC» de la radio); elige una solo si la automática se equivoca.
6. Pulsa **Guardar**. Al conectar, CWKey pone la radio en CW. Las macros las envía el keyer de la radio.

## 28. Varias copias de CWKey en el mismo PC

Desde la 1.2 puedes abrir **varias copias de CWKey a la vez**, por ejemplo dos skimmers en dos receptores o en dos radios. Cada copia es una **sesión** con sus ajustes y su **puerto de spots**.

1. Abre CWKey como siempre.
2. Ábrelo **una segunda vez**: aparece la ventana **«¿Abrir otra copia de CWKey?»**.
3. Elige una sesión existente o escribe el nombre de una **sesión nueva** (por ejemplo *Skimmer2*) y pulsa **Abrir**.
4. La sesión nueva arranca con una **copia de los ajustes** de la principal y con el **primer puerto de spots libre** (7301, 7302…). Cambia radio, receptor o puerto en ⚙ como quieras: las otras copias no cambian.

El nombre de la sesión se ve en el título de la ventana y en el nombre del archivo de log. El archivo de QSO (cwkey.adi) es el mismo para todas las copias. Para abrir una sesión directamente puedes crear un acceso directo con `CWKey.exe --session Skimmer2` (en Mac: `open -n -a CWKey --args --session Skimmer2`).

### Puerto de spots abierto a la red

En **⚙ › Skimmer y spots**, junto al puerto Telnet, la casilla **Desde la red** (desactivada de serie) permite que **también los otros PC de la red** se conecten al puerto de spots, por ejemplo un programa que reúne los spots de varios skimmers. La primera vez Windows pide permiso en el firewall: permite el acceso.

---

CWKey es software libre (GNU GPL 3.0) y se ofrece sin garantía. Desarrollado por IZ0JNY con IC8TEM (partes de IP-TRX-CTRL). DeepCW es de e04 (licencia MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat es de AD1C (<https://www.country-files.com>). Las imágenes marcadas como «simulada» son reconstrucciones de la interfaz: indicativos y versiones son ejemplos. Avisos e ideas: <https://github.com/IZ0JNY/CWKey/issues>
