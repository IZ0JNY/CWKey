# CWK for IC-705 / IC-905 / IC-9700 1.9 — Manual de uso

**Decodificador, skimmer y manipulador CW para los Icom IC-705, IC-905 e IC-9700, con un solo cable USB.**

Versión 1.9 · Desarrollado por Ivan IZ0JNY, Yasu JI0VIF y Daniel DA6NEL, con IC8TEM · Decodificación DeepCW de e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for IC-705 / IC-905 / IC-9700 en modo Skimmer](manual/ic705/es/ic705-skimmer.png)

<div class="toc" markdown="1">

**Índice**

**Parte 1 — Para empezar**

1\. CWK for IC-705 / IC-905 / IC-9700: qué hace  
2\. Instalación  
3\. Conectar el IC-705  
4\. Conectar el IC-905  
5\. Conectar el IC-9700  
6\. Sin cable: Wi-Fi y red (LAN)  
7\. CWK para microondas: transverters  
8\. Primer arranque: indicativo, radio, idioma, contribución  

**Parte 2 — Usar CWK**

9\. La ventana de CWK de un vistazo  
10\. Decodificar: escuchar y decodificar una estación  
11\. Skimmer: todas las estaciones dentro del filtro  
12\. Pile Up: trabajar un DX en split  
13\. Contest: Intro, macros de concurso y números de serie  
14\. DX Alert: aviso cuando aparece un DX  
15\. Transmitir y macros  
16\. Log QSO, Log4OM y DX cluster  

**Parte 3 — Ajustes y ayuda**

17\. Ajustes (⚙)  
18\. Atajos y ratón  
19\. Problemas frecuentes  
20\. Informar de un problema y enviar el log  
21\. Apoyar CWK  

</div>

<div class="pb"></div>

# Parte 1 — Para empezar

## 1. CWK for IC-705 / IC-905 / IC-9700: qué hace

**CWK for IC-705 / IC-905 / IC-9700** es la versión de CWK hecha **solo para los Icom IC-705, IC-905 e IC-9700**. La primera vez que lo abres eliges cuál de las tres tienes. Se conecta a la radio con **un solo cable USB** y hace tres cosas:

- **decodifica** el CW de la estación que estás escuchando, letra por letra, con la red neuronal **DeepCW** y el **motor potenciado** que lee indicativos enteros aunque sean débiles;
- con el **skimmer** pone en una lista todas las estaciones que oye, con indicativo, país, velocidad y texto;
- **transmite** en CW con las macros F1–F8 y la línea de texto, usando el manipulador de la radio.

### Algo que hay que saber: el IC-705, el IC-905 y el IC-9700 solo mandan audio al PC

El IC-705, el IC-905 y el IC-9700 no tienen salida **I/Q** (la que tienen por ejemplo el IC-7610 o los SunSDR). Por el cable USB solo mandan el **audio** de recepción. Por eso:

- la decodificación y el skimmer ven **solo las estaciones dentro del filtro de la radio**, unos **3 kHz** alrededor de la frecuencia;
- el **panorama** arriba en el skimmer muestra **solo esta franja** (unos 3,5 kHz): lo que ves es lo que CWK decodifica. Para otras estaciones gira el mando o cambia de frecuencia.

¿Trabajas en **microondas**? Esta es también la versión **para microondas**: con la tecla **XVTR** y los desplazamientos de los transverters, CWK trabaja hasta 241 GHz y muestra la frecuencia real (capítulo 7).

Para ensanchar al máximo la zona decodificada, usa en la radio el filtro CW más ancho (FIL1).

### Qué necesitas

- Un PC con **Windows 10 u 11 de 64 bits**.
- El **IC-705** con un **cable USB de datos** (micro USB del lado de la radio), el **IC-905** con un cable **USB-C** de datos en el controlador, o el **IC-9700** con un cable USB A-B (el de las impresoras). Algunos cables solo cargan: con esos el PC no ve la radio.
- El **USB Driver** de Icom para tu radio (capítulos 3, 4 y 5).

## 2. Instalación

### Con el instalador (recomendado)

1. Descarga **CWK-IC705-905-9700-Setup.exe**.
2. Haz doble clic en el archivo. Si Windows muestra «Windows protegió su PC», pulsa **Más información › Ejecutar de todas formas**.
3. Elige el idioma de la instalación y acepta la licencia.
4. Si quieres, marca **Icono en el escritorio**. Pulsa **Instalar**.
5. Al final deja marcado **Iniciar CWK for IC-705 / IC-905 / IC-9700** y pulsa **Finalizar**.

El instalador pone el programa **siempre en la misma carpeta**, **C:\Program Files\CWK IC705-905-9700**, y crea el icono **CWK for IC-705 - IC-905 - IC-9700** en el menú Inicio. Para actualizar basta con instalar la versión nueva encima de la vieja: **ajustes, macros y log se conservan**. Si el programa está abierto, el instalador lo cierra solo.

Como la carpeta no cambia nunca, puedes hacer que CWK arranque con Windows: copia el icono del menú Inicio en la carpeta **Inicio** (teclas **Windows + R**, escribe `shell:startup`, Intro).

### Sin instalar (zip)

1. Descarga **CWK-IC705-905-9700.zip**.
2. Abre el zip y extrae **CWK-IC705-905-9700.exe** en una carpeta que elijas.
3. Haz doble clic en **CWK-IC705-905-9700.exe**.

### Desinstalar

**Configuración de Windows › Aplicaciones › CWK for IC-705 / IC-905 / IC-9700 › Desinstalar**. Los ajustes y el log se quedan en el PC: si reinstalas, los vuelves a encontrar.

## 3. Conectar el IC-705

### 1. El driver de Icom

1. En la web de Icom busca **IC-705 › Support › Downloads** y descarga el **USB Driver** (el mismo que se usa para WSJT-X o para actualizar el firmware).
2. Instálalo **antes** de conectar el cable.
3. Conecta el cable USB a la toma **[micro USB]** del IC-705 y enciende la radio.

Windows ve dos puertos COM, **IC-705 Serial Port A (CI-V)** e **IC-705 Serial Port B**, y una tarjeta de sonido **USB Audio CODEC**. CWK usa el puerto **A** y la tarjeta de sonido: los encuentra solo.

### 2. En la radio

Con los ajustes de fábrica del IC-705 hay **una sola cosa que comprobar**:

| Dónde | Opción | Valor |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (de fábrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (de fábrica) |
| Tecla **BK-IN** de la radio | break-in | **SEMI** o **FULL**. Si está apagado, CWK activa SEMI solo antes de transmitir |

Si cambiaste la dirección CI-V no hace falta volver a ponerla: CWK encuentra la radio también con otra dirección. A diferencia del IC-7300, el IC-705 **no necesita** «CI-V USB Port» ni «CI-V USB Baud Rate»: su puerto USB es siempre rápido.

### 3. En CWK

1. Abre CWK. La primera vez escribe tu indicativo y elige **Icom IC-705** como radio (capítulo 8).
2. CWK busca la radio solo: arriba a la izquierda el **LED «Conectado»** se pone verde y debajo aparece **IC-705**. Al lado está la frecuencia en grande.
3. Al conectarse, CWK pone la radio en **CW** y lee la velocidad del manipulador y el tono.

![CWK conectado al IC-705](manual/ic705/es/ic705-decodifica.png)

### Las teclas de banda del IC-705

Debajo de la frecuencia, la fila **RX BAND** cambia de banda con un clic: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** y **70cm**. Cada tecla **vuelve a la última frecuencia que usaste en esa banda**; la primera vez va al inicio exacto de la banda (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). La tecla de la banda en la que estás está iluminada.

![Las teclas de banda con el IC-705, en 70 cm](manual/ic705/es/ic705-banda-70cm.png)

Si el punto se queda gris, pasa el ratón por encima: aparece paso a paso qué comprobar (mira también el capítulo 19).

### Usar el IC-705 también con otro programa

Un puerto COM solo lo puede tener abierto **un programa a la vez**. Si usas también un logger o WSJT-X en el mismo puerto, ciérralo antes de abrir CWK (o conecta el logger a CWK por UDP, capítulo 16).

## 4. Conectar el IC-905

El IC-905 trabaja **solo de 144 MHz para arriba**: 2 m, 70 cm, 23 cm, 13 cm, 6 cm y, con la opción CX-10G, 3 cm (10 GHz). Nada de HF. El cable va al **controlador** RC-905, no a la unidad de RF.

### 1. El driver de Icom

1. En la web de Icom busca **IC-905 › Support › Downloads** y descarga el **USB Driver**.
2. Instálalo **antes** de conectar el cable.
3. Conecta un cable **USB-C de datos** a la toma **[USB]** (tipo C) del controlador y enciende la radio.

Windows ve dos puertos COM, **IC-905 Serial Port A (CI-V)** e **IC-905 Serial Port B**, y una tarjeta de sonido **USB Audio CODEC**. CWK usa el puerto **A** y la tarjeta de sonido: los encuentra solo.

### 2. En la radio

| Dónde | Opción | Valor |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (de fábrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (de fábrica) |
| Tecla **BK-IN** de la radio | break-in | **SEMI** o **FULL**. Si está apagado, CWK activa SEMI solo antes de transmitir |

### 3. En CWK

1. Abre CWK. La primera vez escribe tu indicativo y elige **Icom IC-905** como radio (capítulo 8). Si habías elegido el 705: **⚙ › Conexión › Tipo de radio › Icom IC-905** y **Guardar**.
2. Arriba a la izquierda el **LED «Conectado»** se pone verde y debajo aparece **IC-905**.
3. CWK pone la radio en **CW** y lee la velocidad del manipulador y el tono.

### Las teclas de banda del IC-905

Con el IC-905 la fila **RX BAND** muestra solo sus bandas: **2m**, **70cm**, **23cm**, **13cm**, **6cm** y **3cm**. Cada tecla vuelve a la última frecuencia usada en esa banda; la primera vez va al inicio exacto (144,000, 432,000, 1296,000, 2320,000, 5760,000, 10368,000). La tecla **3cm** solo funciona si la radio tiene la unidad de 10 GHz (CX-10G).

![Las teclas de banda con el IC-905, en 10 GHz](manual/ic705/es/ic905-banda-3cm.png)

En 10 GHz la radio usa un número más largo para la frecuencia (6 bytes en lugar de 5): CWK lo sabe y lo gestiona solo.

## 5. Conectar el IC-9700

El IC-9700 trabaja en **2 m, 70 cm y 23 cm**. El cable USB va en la toma **[USB]** de la parte trasera de la radio (cable A-B, el de las impresoras).

### 1. El driver de Icom

1. En la web de Icom busca **IC-9700 › Support › Downloads** y descarga el **USB Driver**.
2. Instálalo **antes** de conectar el cable.
3. Conecta el cable USB a la toma **[USB]** trasera y enciende la radio.

Windows ve dos puertos COM, **IC-9700 Serial Port A (CI-V)** e **IC-9700 Serial Port B**, y una tarjeta de sonido **USB Audio CODEC**. CWK usa el puerto **A** y la tarjeta de sonido: los encuentra solo.

### 2. En la radio

| Dónde | Opción | Valor |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (de fábrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (de fábrica) |
| Tecla **BK-IN** de la radio | break-in | **SEMI** o **FULL**. Si está apagado, CWK activa SEMI solo antes de transmitir |

CWK sigue la banda **Main** (la seleccionada). Encuentra solo la velocidad del puerto USB.

**IC-9700 con el firmware para transverters de SQ6EMM**: este firmware modificado hace que la radio diga directamente la frecuencia final del transverter, por ejemplo 10368 MHz. Desde la 1.9 CWK también lee bien esta frecuencia (por encima de 10 GHz la radio usa un número más largo, 6 bytes en lugar de 5). En este caso deja apagada la tecla **XVTR** (capítulo 7).

### 3. En CWK

1. La primera vez escribe tu indicativo y elige **Icom IC-9700** como radio (capítulo 8). Si tenías otra radio: **⚙ › Conexión › Tipo de radio › Icom IC-9700** y **Guardar**.
2. Arriba a la izquierda el **LED «Conectado»** se pone verde y debajo aparece **IC-9700**.
3. CWK pone la radio en **CW** y lee la velocidad del manipulador y el tono.

### Las teclas de banda del IC-9700

Con el IC-9700 la fila **RX BAND** muestra **2m**, **70cm** y **23cm** (la primera vez 144,000, 432,000, 1296,000, después la última frecuencia usada). Al lado está la tecla **XVTR** para los transverters (capítulo 7).

![Las teclas de banda con el IC-9700, en 23 cm](manual/ic705/es/ic9700-banda-23cm.png)

## 6. Sin cable: Wi-Fi y red (LAN)

CWK puede conectarse a la radio **también sin cable USB**, por la red de casa: el **IC-705** con su **Wi-Fi**, el **IC-905** y el **IC-9700** con la toma **LAN**. Por la red pasan tanto los comandos (CI-V: frecuencia, bandas, transmisión CW) como el audio de recepción que CWK decodifica. El PC y la radio deben estar en la **misma red**.

### En la radio

1. **IC-705**: MENU › SET › **WLAN Set**: conecta la radio a tu red Wi-Fi, luego **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (cable LAN conectado).
2. **Network Control** = **ON**. Tiene efecto después de **apagar y encender** la radio.
3. **Network User1 ID** y **Network User1 Password**: elige un usuario y una contraseña. Los escribirás en CWK.
4. Lee la **dirección IP** de la radio (en el menú de red, Connection Status), por ejemplo 192.168.1.50.

### En CWK

En **⚙ › Conexión**, en **Conexión**, elige **Red (Wi-Fi / LAN)** y escribe la dirección IP, el usuario y la contraseña de la radio. Pulsa **Guardar**: CWK se conecta y arriba aparece «conectado por red».

![Conexión por red: dirección IP, usuario y contraseña de la radio](manual/ic705/es/ic705-rete-impostazioni.png)

Si el usuario o la contraseña están mal, CWK lo dice arriba y en el log. Si la radio ya la usa otro programa de red (por ejemplo RS-BA1 o wfview), ciérralo antes.

La conexión por red sigue el protocolo de Icom abierto y documentado por **wfview** (Elliott Liggett W6EL y Phil Taylor M0VSE, licencia GPL-3.0, <https://gitlab.com/eliggett/wfview>). ¡Gracias!

## 7. CWK para microondas: transverters

Esta es también la versión de CWK **para microondas**, con los **desplazamientos de los transverters**. Si usas la radio como **frecuencia intermedia (FI)** de un transverter, CWK muestra la **frecuencia real**. Por ejemplo, con el transverter de 10 GHz y la radio en 144,000 MHz, CWK muestra **10368,000 MHz**.

Si no usas transverter, deja apagada la tecla **XVTR** y no hagas nada: CWK funciona como con cualquier IC-705, IC-905 o IC-9700.

### Encenderlo

1. Lleva la radio a la FI del transverter: **2 m (144)** o **70 cm (432)**.
2. Pulsa la tecla **XVTR** en la fila **RX BAND**. Se pone **naranja** y al lado aparecen las teclas de tus bandas de transverter, es decir, las bandas marcadas en **⚙ › Conexión** (de fábrica solo **10G**; posibles 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Haz clic en la banda del transverter que usas, por ejemplo **10G**. También se pone **naranja** y CWK lleva la radio a la FI: la primera vez al inicio exacto de la banda (con 10G y desplazamiento 10224 la radio va a 144,000 y CWK muestra 10368,000), después a la última frecuencia que usaste con ese transverter. Si en 2 m tienes varios transverters (por ejemplo 10, 24 y 47 GHz), pasas de uno a otro con un clic.
4. A partir de ahí la frecuencia es la real **en todo CWK**: arriba, en el skimmer, en los spots, en el log y en el cluster. En la radio sigues viendo la FI (por ejemplo 144,000).
5. Cuando haces clic en una estación, un spot o la frecuencia, CWK **resta solo el desplazamiento** y manda la FI a la radio. Siempre ves y pulsas la frecuencia real.
6. Para apagarlo pulsa otra vez **XVTR**. Una tecla de banda de la radio (2m, 70cm…) también apaga el transverter.

![XVTR en 10 GHz: radio en 144,000, CWK muestra 10368,000](manual/ic705/es/ic705-xvtr-10ghz.png)

### El transverter solo se enciende en su FI

Los desplazamientos valen **solo con FI 2 m (144 MHz) o 70 cm (432 MHz)**. El transverter solo se enciende si la radio está en su FI. Si la radio está en otra banda, el transverter **se queda apagado**: la tecla de la banda se pone **roja**, al pasar el ratón por encima lees por ejemplo «apagado: lleva la radio a 2m», y la frecuencia mostrada sigue siendo la de la radio. Cuando llevas la radio a la FI, el transverter se enciende solo.

![XVTR con FI 2m y radio en 23 cm: se queda apagado](manual/ic705/es/ic9700-xvtr-if-sbagliata.png)

### Desplazamientos: cada uno pone los suyos

En **⚙ › Conexión** hay **una fila por banda** (1,2 / 2,4 / 5,7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Cada una tiene una **casilla**: marca las bandas de los transverters que usas, y solo esas aparecen al lado de la tecla XVTR. Luego escribe el **desplazamiento** (offset) de tu transverter en MHz, es decir, su oscilador local (frecuencia real = frecuencia de la radio + desplazamiento), y elige la **FI**, **2m** o **70cm**: es solo la banda de la radio, la frecuencia exacta de la FI la da el desplazamiento (por ejemplo FI 435 MHz para 10 GHz: desplazamiento 9933). El desplazamiento es libre, también con decimales: por ejemplo **10224**, **10223** o **10223,995**. Pulsa **Guardar**.

Si tu radio ya dice la frecuencia final del transverter (por ejemplo el IC-9700 con el firmware **SQ6EMM**, que muestra 10368 MHz), **deja apagada la tecla XVTR**: CWK lee la frecuencia completa, y con XVTR encendido el desplazamiento se sumaría dos veces.

Al principio cada fila ya está rellenada con el desplazamiento más común. Si cambias la FI y el desplazamiento era el sugerido, CWK pone solo el sugerido para la nueva FI.

| Banda | Desplazamiento con FI 144 MHz | Desplazamiento con FI 432 MHz |
|---|---|---|
| 1,2 GHz (1296) | 1152 | 864 |
| 2,4 GHz (2320) | 2176 | 1888 |
| 5,7 GHz (5760) | 5616 | 5328 |
| 10 GHz (10368) | 10224 | 9936 |
| 24 GHz (24048) | 23904 | 23616 |
| 47 GHz (47088) | 46944 | 46656 |
| 76 GHz (76032) | 75888 | 75600 |
| 122 GHz (122250) | 122106 | 121818 |
| 134 GHz (134928) | 134784 | 134496 |
| 241 GHz (241920) | 241776 | 241488 |

![Desplazamientos de los transverters, una fila por banda, en ⚙ › Conexión](manual/ic705/es/ic9700-xvtr-impostazioni.png)

Con el IC-905, que llega solo a 10 GHz, el transverter suele ser para **24, 47 y 76 GHz**.

## 8. Primer arranque: indicativo, radio, idioma, contribución

![Ventana de bienvenida](manual/ic705/es/ic705-prima-apertura.png)

La primera vez que abres CWK aparece la ventana de bienvenida. Solo pide dos cosas:

1. **Tu indicativo**. Mientras lo escribes, debajo aparecen el país y tus **zonas CQ e ITU**, reconocidos por el prefijo.
2. **Tu radio**: elige **Icom IC-705**, **Icom IC-905** o **Icom IC-9700**. Debajo lees en breve cómo conectarla y el límite del audio (capítulo 1).
3. Pulsa **Empezar**.

Si más adelante cambias de radio (por ejemplo del 705 al 9700), elige la otra en **⚙ › Conexión › Tipo de radio** y pulsa **Guardar**: CWK se vuelve a conectar y muestra las teclas de banda de la nueva radio.

![Elegir la radio](manual/ic705/es/ic705-elenco-radio.png)

Abajo en la ventana están los nombres de los **donantes** que ayudan a CWK. Todo se puede cambiar después con la tecla **⚙**. Para volver a ver esta ventana: **⚙ › Log y actualizaciones › Configuración inicial…**

### Idioma

CWK habla **italiano, inglés, español, francés, ruso y alemán**. En **⚙ › Estación › Idioma** elige **Automático** (el idioma del instalador, o el de Windows) o un idioma fijo. El idioma nuevo vale **desde el siguiente arranque**.

### La ventana de contribución

Después de usarlo un tiempo, aparece una vez la ventana de **contribución voluntaria**: si CWK te gusta puedes mandar una pequeña contribución con la tecla de PayPal (lo que quieras), o simplemente cerrarla. Con **No volver a mostrar** no vuelve. No bloquea nada: el programa funciona completo en cualquier caso (capítulo 21).

<div class="pb"></div>

# Parte 2 — Usar CWK

## 9. La ventana de CWK de un vistazo

![La ventana de CWK for IC-705 / IC-905 / IC-9700](manual/ic705/es/ic705-decodifica.png)

**Arriba, de izquierda a derecha:**

| Tecla o zona | Para qué sirve |
|---|---|
| **Desconectar / Conectar** | Cierra o vuelve a abrir la conexión con la radio sin cerrar CWK. Debajo, el **LED «Conectado»** y el modelo (**IC-705**, **IC-905** o **IC-9700**). |
| **Punto y frecuencia** | Verde = conectado y en CW, naranja = la radio no está en CW, gris = radio no encontrada (pasa el ratón para la ayuda). **RX 14025.00 / CW** es la frecuencia de recepción. Con split, debajo aparece una línea roja **TX** con la frecuencia de transmisión. |
| **XIT** con flechas | Pequeño split de transmisión para los pile-ups (capítulo 10). |
| **SPLIT** | Split encendido o apagado (capítulo 12). |
| **WPM, relación, S/R** | Velocidad de la estación recibida, relación raya/punto y señal/ruido. |
| **Decodificar / Skimmer / Macro** | Las tres pestañas del programa. |
| **◐ 📌 © ⚙** | ◐ transparencia del fondo; 📌 siempre visible; © créditos; ⚙ ajustes. |
| **RX BAND** | Un clic lleva la radio a esa banda. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Enciende o apaga el transverter. Encendido, al lado aparecen las teclas de las bandas marcadas (1,2G … 241G): la que está en uso es naranja y la frecuencia mostrada es la real; roja si la radio no está en la FI (capítulo 7). |

**En el centro** está la **cascada** con las letras debajo de las señales (pestaña Decodificar) o el **panorama** y la lista de estaciones (pestaña Skimmer). Debajo de la cascada: **DX Alert**, **Pile Up**, **Contest**, **599**, el deslizador **☀**, **Cluster**, **AFC**, **● Rec** y **✕ Borrar**.

El deslizador **☀** es el **brillo**: más oscuro a la izquierda, más claro a la derecha. También está en la fila **SKIMMER** y vale tanto para la cascada como para el panorama: mueves uno y el otro le sigue. En la cascada, **Mayús + rueda** hace lo mismo, **Ctrl + rueda** cambia la intensidad y la **rueda** la velocidad.

**Abajo**: las teclas de macro **F1 … F8**, la **línea de texto** a transmitir (Intro), la casilla **Indicativo**, tu velocidad **WPM**, **Log QSO** y **Stop** (Esc).

## 10. Decodificar: escuchar y decodificar una estación

Es la pantalla de todos los días: escuchas una estación, la lees y contestas.

### Paso a paso

1. Pulsa la pestaña **Decodificar** arriba.
2. **Lleva la estación a la línea azul**: gira el mando de la radio, o **haz clic en su traza** en la cascada. La radio se mueve y pone esa señal en el tono.
3. Tras unos 2 segundos el texto aparece debajo de la cascada y en la zona de texto. Las letras grises se vuelven blancas cuando DeepCW está seguro.
4. Arriba lees la **velocidad** de la estación (WPM), la relación raya/punto y la relación señal/ruido.
5. El **indicativo** de la estación es naranja cuando está en la base de datos: **un clic** y va a la casilla Indicativo de abajo.
6. Contesta con las macros (capítulo 15) y apunta con **Log QSO** (capítulo 16).

### La cascada

![La cascada explicada](manual/es/ill-cascata.png)

La cascada es **horizontal**: el tiempo corre de izquierda a derecha y la frecuencia de audio está en vertical. Así las letras quedan justo debajo de los puntos y rayas que las produjeron.

| Lo que haces | Lo que pasa |
|---|---|
| **Clic en una traza** | la radio va a esa señal y la lleva a la línea azul |
| **Rueda** | velocidad de desplazamiento (arriba a la derecha: cuántos segundos abarca) |
| **Ctrl + rueda** | intensidad |
| **Mayús + rueda** | cuánto se blanquean las señales fuertes (como el deslizador ☀) |
| **Arrastrar el borde gris de abajo** | cascada más alta o más baja |

### El indicativo: tres maneras de cogerlo

La casilla **Indicativo** de abajo es el corazón del QSO: las macros la usan para `{CALL}`, Log QSO la guarda y Log4OM la recibe al momento.

1. **Un clic en un indicativo naranja** del texto: ese indicativo, y solo ese, va a la casilla.

![Un clic en un indicativo naranja](manual/es/scp-click.png)

2. **Doble clic en cualquier palabra**: CWK la comprueba con **cty.dat**. Si es un indicativo válido va a la casilla y arriba aparece el país con ✓; si no (por ejemplo «CQ», «TEST», «5NN») un aviso rojo dice por qué.

![Indicativo válido](manual/es/dclick-ok.png)

3. **A mano**: escríbelo en la casilla. El texto está centrado y en negrita.

Al lado de la casilla CWK te dice si la estación **ya está en tu log** (archivo cwkey.adi): nada si es nueva, «**otra banda**» si la trabajaste en otra banda, «**DUPE**» si ya la trabajaste en esta banda. También cambia el color del indicativo (de fábrica verde nueva, amarillo otra banda, gris duplicada; se cambian en ⚙ › Visualización).

### XIT: el pequeño split para los pile-ups

![XIT apagado (arriba) y encendido (abajo)](manual/es/v07-xit.png)

1. **Haz clic en la placa XIT**: se enciende (azul) y la radio pasa a **SPLIT**. Otro clic la apaga (gris). La placa se queda siempre en el mismo sitio.
2. **Flecha ⌃** o **rueda hacia arriba** sobre la placa: +10 Hz. **Flecha ⌄** o **rueda hacia abajo**: −10 Hz. La rueda funciona sobre toda la placa, sin hacer clic.
3. **Mayús + rueda**: ±1 Hz, para el ajuste fino.
4. **Clic derecho** en la placa: cambia el signo (+20 ↔ −20).
5. El máximo es ±50 Hz.

Con el IC-705, el IC-905 y el IC-9700 el XIT es un **split de verdad**: CWK pone el **VFO B** a pocos Hz del VFO A y enciende el **SPLIT** de la radio. Escuchas en A, tu llamada sale por B.

### Las otras teclas de la fila bajo la cascada

- **Cluster**: muestra u oculta los indicativos del DX cluster (azul claro con ◆).
- **AFC**: centrado automático. Encendido, CWK mueve el VFO para mantener la señal en el tono. Apagado de fábrica: el decodificador sigue a la estación solo.
- **● Rec**: guarda el **último minuto de audio** en un archivo WAV en Documentos › CWK. Útil para mandar al desarrollador una señal que no se decodifica bien.
- **✕ Borrar** (Ctrl + Supr): borra el texto y las letras debajo de la cascada.

### Cambio de frecuencia

Cuando giras el mando o cambias de banda (al menos 300 Hz, en cuanto el mando se para) la pantalla se borra sola. Si vas a una señal que el skimmer ya seguía, la pantalla empieza con el texto que el skimmer había decodificado. Los clics en la cascada no borran. Se puede apagar en ⚙ › Decodificación › Cambio de frecuencia.

## 11. Skimmer: todas las estaciones dentro del filtro

El skimmer decodifica **todas** las señales CW que llegan con el audio de la radio y las pone en una lista, mientras sigues trabajando. Con el IC-705, el IC-905 y el IC-9700 ve las estaciones **dentro del filtro** (unos 3 kHz), y el **panorama** encima de la lista muestra exactamente esa franja: cada pico es una estación de la lista.

![El skimmer](manual/ic705/es/ic705-skimmer.png)

### Paso a paso

1. Pulsa la pestaña **Skimmer**. El skimmer se enciende solo y tras unos segundos aparecen las filas.
2. En el panorama, una marca verde debajo de cada pico señala la estación; la línea de encima dice cuántas estaciones hay y que la decodificación es dentro del filtro (~3 kHz).
3. **Haz clic en el panorama** sobre una señal: la radio va allí. **Clic derecho**: transmites allí en split. Para ver otras estaciones gira el mando de la radio.
4. Si quieres menos filas, enciende **CQ only** (solo las estaciones que llaman CQ o TEST) y/o **New only** (solo las estaciones nuevas para ti).
5. **Doble clic en una fila**: la radio va a esa estación y CWK pasa a Decodificar, con arriba el texto que el skimmer ya había leído.
6. El skimmer sigue trabajando por detrás cuando vuelves a Decodificar. Para pararlo pulsa **ON** (pasa a **OFF**).

### Las columnas de la lista

| Columna | Qué muestra |
|---|---|
| **Frecuencia** | La frecuencia de cada estación. |
| **Indicativo** | El indicativo reconocido, coloreado según tu log (verde nueva, amarillo otra banda, gris duplicada). |
| **País** | El prefijo del país; pasa el ratón para el nombre. |
| **CQ** | Etiqueta azul claro cuando la estación llama CQ o TEST. |
| **WPM** | La velocidad de esa estación. |
| **Texto** | Lo que transmite la estación, actualizado continuamente. |

### Trust: solo las filas bien decodificadas

La tecla **Trust**, a la derecha encima de la lista, está **encendida de fábrica**: el skimmer muestra solo las filas con un indicativo fiable o un texto legible. Apágala cuando quieras ver todo lo que oye el skimmer, incluso las estaciones más débiles e inciertas.

El skimmer **oculta solo** las filas que casi seguro son ruido: letras sueltas, solo elementos muy cortos, una portadora («ESIESIESI») o una baliza que repite siempre el mismo bloque sin indicativo.

## 12. Pile Up: trabajar un DX en split

En los pile-ups de DX, el DX transmite en una frecuencia y escucha a los que le llaman un poco más arriba («UP»), cada vez en una frecuencia distinta. CWK ayuda de dos maneras: con el **XIT** para un split estrecho (pocos Hz, capítulo 10) y con el modo **Pile Up** para un split ancho.

### Cómo funciona

El skimmer también decodifica a los que llaman. La estación que manda «599» o «5NN» es la que el DX **acaba de trabajar**: o sea, ahí es donde escuchaba el DX. Con las dos últimas frecuencias CWK calcula hacia dónde va el DX.

Pile Up se enciende **solo a mano**: CWK trabaja para ti cuando se lo pides, sin falsas alarmas.

### Paso a paso

1. Sintoniza el DX y abre la pestaña **Skimmer**.
2. Pulsa **Pile Up**: se pone **roja** y se queda encendida hasta que la vuelves a pulsar.
3. Debajo del panorama aparece **una sola línea**, por ejemplo:
    `PILE UP · penúltimo 7027.40 · último 7028.50 · ↑ UP +1.10 kHz · siguiente ≈ 7029.60`
    - **penúltimo** y **último**: las frecuencias de los dos últimos 599;
    - **↑ UP** o **↓ DOWN** con la distancia: hacia dónde se mueve el DX y cuánto;
    - **siguiente ≈**: dónde escuchará probablemente después.
    Mientras no ha oído ningún 599 la línea dice «escuchando: aún no se ha decodificado ningún 599». Si pusiste el DX en **DX Alert**, al principio de la línea aparecen también su indicativo y su frecuencia.
4. En el panorama: la **flecha roja (1)** es el último 599, la **naranja (2)** el penúltimo, la **flecha azul claro vacía «next?»** el siguiente probable. La tecla **599**, al lado de Contest, enciende o apaga esta función: apagada, no hay flechas, ni spots 599 en la radio, ni análisis de los 599.
5. **Haz clic en la línea de Pile Up**: tu transmisión (VFO B, split) va a la frecuencia «siguiente». O **clic derecho en el panorama** donde prefieras.
6. Llama con **F2** (tu indicativo) y mira el decodificador: si el DX te contesta ves tu indicativo en el texto.
7. Al final del pile-up pulsa otra vez **Pile Up** para apagarlo, y apaga el split.

**Con el IC-705, el IC-905 y el IC-9700** el skimmer solo decodifica dentro del filtro (unos 3 kHz): Pile Up encuentra los 599 de los que llaman solo si están en el filtro. Usa el filtro CW más ancho y mantén el DX en el borde bajo del filtro, así entran también las llamadas unos kHz más arriba. El split usa el VFO B y el SPLIT de la radio.

### Tecla SPLIT y línea TX

Al lado de **XIT** está la tecla **SPLIT**. Se ilumina cuando el split está encendido en la radio, aunque lo hayas encendido desde la radio.

- **Púlsala para encender el split**: la frecuencia de transmisión (VFO B) se queda donde la pusiste con un clic derecho en el skimmer, si está a menos de 20 kHz; si no, va **1 kHz más arriba** que la de recepción.
- **Púlsala otra vez para apagar el split**: también se apaga el XIT.
- Con el split encendido, una **línea roja** debajo de la frecuencia muestra la frecuencia de transmisión y la distancia, por ejemplo `TX 14027.50 · UP 2.50` (`DOWN` cuando transmites por debajo).
- Clic izquierdo en el skimmer o en la cascada: recepción. Clic derecho: transmisión.

![Cómo leer las flechas de los 599](manual/es/ill-pileup.png)

CWK reconoce también los comportamientos más comunes del DX: **fijo**, **que sube**, **que baja**, **adelante y atrás** (como en este ejemplo).

![El DX va adelante y atrás](manual/es/v07-599-pattern.png)

## 13. Contest: Intro, macros de concurso y números de serie

En un concurso cuenta la rapidez. Con la tecla **Contest** encendida, la tecla **Intro** en la casilla del indicativo lo hace casi todo.

### Qué cambia con Contest encendido

- La tecla **Contest** está azul.
- **F1–F8** y **Mayús + F1–F8** pasan a ser las **macros de concurso**, que escribes en **⚙ › Contest** (capítulo 17). Las macros normales se quedan guardadas y vuelven cuando apagas Contest.
- **Intro** en la casilla del indicativo manda la macro adecuada.
- `{NR}`, el **número de serie**, se manda con tres cifras (001, 002…) y sube **solo después de apuntar** el QSO.
- Si quieres, **números cortos**: 0 → T y 9 → N (007 → TT7).

### El recorrido con Intro

| Situación | Pulsas Intro y CWK manda | Macro de concurso |
|---|---|---|
| Casilla del indicativo **vacía** | el **CQ** | F1 (de fábrica `CQ TEST {MYCALL} {MYCALL}`) |
| Has escrito el **indicativo** | el **intercambio** | F2 (de fábrica `{CALL} 5NN {NR}`) |
| Te ha contestado, otra vez Intro | **TU**, el QSO se **apunta solo** y el número sube | F3 (de fábrica `TU {MYCALL}`) |

### Paso a paso para un concurso

1. En **⚙ › Contest** pulsa **Volver a 001** para empezar de nuevo desde 001, y elige si quieres los **números cortos**.
2. Revisa las **macros de concurso** (se pueden cambiar, capítulo 17). Pulsa **Guardar**.
3. Pulsa **Contest** debajo de la cascada: se pone azul.
4. Haz clic en la casilla **Indicativo** y pulsa **Intro**: sale el CQ.
5. Cuando alguien contesta, escribe su indicativo. Mientras escribes, al lado de la casilla aparece una **sugerencia** de tu log y de la base de datos (en gris), y un aviso rojo **DUPE** si ya lo trabajaste en esta banda.

![Indicativo escrito a medias: la sugerencia](manual/es/v07-contest-partial.png)

![Estación ya trabajada: DUPE](manual/es/v07-contest-dupe.png)

6. Pulsa **Intro**: sale el intercambio (`{CALL} 5NN 007`).
7. Cuando te ha pasado su reporte, pulsa otra vez **Intro**: sale **TU**, el QSO va al log (Log4OM y cwkey.adi) y el número sube a 008. La casilla se vacía, lista para el siguiente.
8. Para las repeticiones usa las teclas: por ejemplo **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Mayús + F1 NR** (`{NR} {NR}`).
9. Al final del concurso apaga **Contest**: vuelven las macros normales.

### Macros de concurso de fábrica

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

### El recuadro CONTEST · CQ WW CW

![El recuadro Contest](manual/pro/es/pro-contest.png)

Con **Contest** encendido, a la derecha de la lista aparece el recuadro **CONTEST · CQ WW CW**:

- **QSO**: los QSO hechos desde el inicio del concurso;
- **Mult.**: los multiplicadores, es decir, países más zonas CQ, contados banda por banda;
- **Rate**: los QSO de la última hora;
- **Puntos**: puntos por multiplicadores.

Las cuentas salen del log (cwkey.adi). La tecla **↺** empieza un concurso nuevo y pone la cuenta a cero. Si enciendes Contest más de 4 días después de la última vez, la cuenta vuelve a empezar sola.

Con Contest encendido los indicativos tienen los colores de los multiplicadores: **verde** país nuevo, **amarillo** solo zona CQ nueva, **blanco** ningún multiplicador, **gris** duplicado.

## 14. DX Alert: aviso cuando aparece un DX

¿Esperas una DXpedición o una estación rara? Escribe su indicativo en **DX Alert** y CWK te avisa en cuanto lo decodifica, **en cualquier parte del skimmer**.

![DX Alert: el indicativo a buscar](manual/es/v07-dxalert.png)

### Paso a paso

1. Pulsa **DX Alert** (debajo de la cascada, o en el skimmer).
2. Se abre una ventanita: escribe el indicativo del DX (por ejemplo `9A44A`) y pulsa **OK**.
3. La tecla se pone **amarilla** y muestra **DX Alert 9A44A**.
4. Asegúrate de que el skimmer está encendido (**ON**): es él quien busca el DX. Con el IC-705, el IC-905 y el IC-9700 el DX tiene que pasar **dentro del filtro** de la radio.
5. **Cuando CWK decodifica el DX** por primera vez, en el skimmer:
    - la **tecla DX Alert parpadea** en amarillo;
    - en el skimmer su **indicativo parpadea** en rojo y blanco en la **columna de los indicativos** (el texto decodificado no parpadea).
6. **Doble clic en su fila**: la radio va al DX y pasa a Decodificar.
7. Si enciendes también **Pile Up**, la línea de Pile Up muestra el DX y su frecuencia, y los 599 del propio DX no se cuentan como llamadas.
8. Para cambiar de DX pulsa otra vez **DX Alert** y escribe otro indicativo. Para apagarlo, borra el indicativo y pulsa **OK**: la tecla vuelve a ser gris.

El parpadeo sigue mientras se oye el DX; si no se decodifica durante dos minutos se para y la tecla queda amarilla fija.

### El recuadro DX ALERT

Cuando escribes un DX en **DX Alert**, a la derecha aparece el recuadro **⚠ DX ALERT** con el indicativo en grande. Cuando el skimmer oye el DX el recuadro parpadea; **un clic** en el recuadro lleva la radio a su frecuencia.

## 15. Transmitir y macros

Abajo están las teclas **F1–F8**, la línea de texto, la casilla **Indicativo**, la velocidad **WPM**, **Log QSO** y **Stop**.

- **Línea de texto**: escribe y pulsa **Intro** para transmitir.
- **Velocidad**: flechas **⌃ ⌄** encima y debajo del número, o la **rueda** sobre la casilla WPM: ±1 WPM por clic o paso.
- **Esc** o **Stop**: para la transmisión al momento.
- **F1…F8**: primer banco. **Mayús + F1…F8**: segundo banco. Manteniendo Mayús, las teclas muestran los nombres del segundo banco.
- El texto transmitido corre en **naranja** debajo del texto recibido, al ritmo de lo que sale al aire. Clic derecho en la línea naranja para borrarla.

### Macros normales de fábrica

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

### Cambiar las macros normales

![Pestaña Macro](manual/es/v07-macro.png)

1. Pulsa la pestaña **Macro**.
2. Cada fila tiene el **nombre** (lo que lees en la tecla) y el **texto** a mandar. En el texto ves las palabras reales: tu indicativo en lugar de `{MYCALL}`, «INDICATIVO» en lugar de `{CALL}`, «NÚMERO» en lugar de `{NR}`.
3. Mantén **Mayús** para ver y cambiar el segundo banco.

![Pestaña Macro, segundo banco](manual/es/v07-macro-shift.png)

4. Pulsa **Guardar** para quedarte con los cambios, o **Cancelar** para dejarlo todo como estaba. En los dos casos vuelves a la pantalla anterior.

Las macros de concurso se cambian en cambio en **⚙ › Contest** (capítulo 17).

### Qué puedes escribir en las macros

| Escribes | Se convierte en |
|---|---|
| `{MYCALL}` | tu indicativo |
| `{CALL}` | el indicativo de la casilla de abajo |
| `{RST}` | el reporte (normalmente 599) |
| `{NR}` | el número de serie de tres cifras (con números cortos si están activados, solo con Contest) |
| `{NAME}` | tu nombre |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | señales de procedimiento con letras unidas |
| `>` | desde ese punto **+2 WPM** |
| `<` | desde ese punto **−2 WPM** |

![Velocidad con > y <](manual/es/ill-speed.png)

Con `>` y `<` aceleras o frenas una parte de una macro; al final la velocidad vuelve a la base. Ejemplo: `5NN >TU<` manda «5NN» a la velocidad normal y «TU» 2 WPM más rápido.

### Un QSO normal paso a paso

1. **Oye la estación**: llévala a la línea azul (clic en su traza o doble clic en el skimmer).
2. **Coge el indicativo**: un clic en el indicativo naranja (o doble clic en la palabra).
3. **Contesta** con **F5** (Respuesta). Si hay pile-up, enciende antes el **XIT**.
4. **Pasa el reporte** con **F6** (Reporte) o, en un QSO rápido, con **F3** (599 TU).
5. **Apunta** con **Ctrl + Intro** (Log QSO) y pulsa **Guardar en el log**.
6. **Despídete** con **F4** (TU 73 SK).

## 16. Log QSO, Log4OM y DX cluster

### Log QSO

**Log QSO** (o **Ctrl + Intro**) abre la ventana del QSO con indicativo, frecuencia, reportes, nombre y horas. Revisa y pulsa **Guardar en el log**: el QSO va a Log4OM (si está activado) y siempre se añade al archivo **Documentos › CWKey › cwkey.adi**, que cualquier logger puede importar. En modo Contest el QSO se apunta solo con el tercer Intro.

![Log QSO](manual/es/logqso.png)

### Log4OM

CWK habla con Log4OM con el mismo protocolo UDP que **WSJT-X y JTDX**.

1. En Log4OM abre **Settings › Program Configuration › Software Integration › Connections**.
2. Añade (si no está ya) una conexión **UDP inbound** de tipo **JT_MESSAGE** en el puerto **2237**, actívala y guarda.
3. En CWK › ⚙ › Log y actualizaciones deja **Envío UDP** encendido, formato «como WSJT-X/JTDX», dirección `127.0.0.1`, puerto `2237`.

El indicativo que escribes o pulsas aparece también en Log4OM, que busca la estación. Con otro logger elige el formato «texto ADIF simple» o importa el archivo .adi.

### DX cluster en la cascada

CWK muestra los indicativos del **DX cluster** también en la cascada y en el panorama del skimmer, en azul claro con ◆:

- **Con Log4OM**: en los ajustes del cluster de Log4OM activa el **Cluster server** interno y pon su puerto en ⚙ › Skimmer y spots › DX cluster (de fábrica 7373, dirección `127.0.0.1`).
- **Con un cluster en la red**: pon la dirección y el puerto telnet del nodo; el login es tu indicativo.

La tecla **Cluster** debajo de la cascada enciende y apaga los spots; valen 20 minutos. En el otro sentido CWK es un pequeño cluster: Log4OM y otros programas pueden conectarse a `telnet://localhost:7300` y recibir las estaciones del skimmer.

<div class="pb"></div>

# Parte 3 — Ajustes y ayuda

## 17. Ajustes (⚙)

La tecla **⚙** abre los ajustes, divididos en pestañas. **Guardar** conserva los cambios, **Cancelar** los descarta.

### Conexión

![⚙ › Conexión con el IC-705](manual/ic705/es/ic705-impostazioni.png)

| Ajuste | Qué hace | De fábrica |
|---|---|---|
| **Tipo de radio** | **Icom IC-705**, **Icom IC-905** o **Icom IC-9700**. | Icom IC-705 |
| **Puerto USB** | **Automático**: CWK prueba los puertos COM y usa aquel en el que contesta la radio. Elige el puerto COM a mano solo si el automático no lo encuentra (en el Administrador de dispositivos es «IC-705 Serial Port A (CI-V)», o «IC-905 / IC-9700 Serial Port A (CI-V)»). | Automático |
| **Conexión** | **Cable USB** o **Red (Wi-Fi / LAN)** con dirección IP, usuario y contraseña (capítulo 6). | Cable USB |
| **Desplazamiento XVTR 1,2 … 241 GHz** | Una fila por banda: la casilla (la banda aparece al lado de XVTR), el desplazamiento de tu transverter en MHz (libre, también con decimales) y la FI, 2m o 70cm (capítulo 7). | Desplazamientos comunes con FI 2m |
| **Tarjeta de sonido** | **Automático**: el «USB Audio CODEC» de la radio. Elige otra solo si el automático coge la equivocada (por ejemplo con dos radios Icom conectadas). | Automático |
| **Retardo PTT → CW (ms)** | Con el IC-705, el IC-905 y el IC-9700 el retardo se ajusta en la radio (BK-IN Delay). | 30 |

### Estación

| Ajuste | Qué hace | De fábrica |
|---|---|---|
| **Idioma** | Automático, Italiano, English, Español, Français, Русский o Deutsch. Vale desde el siguiente arranque. | Automático |
| **Mi indicativo** | Va en las macros en lugar de `{MYCALL}`, en el log y en el login del cluster. | — |
| **Mis zonas (CQ, ITU)** | Se reconocen solas por el indicativo. | por el indicativo |
| **Mi nombre** | Va en las macros en lugar de `{NAME}`. | — |
| **Reporte** | Va en las macros en lugar de `{RST}`. | 599 |

### Visualización

Intensidad de la cascada, **brillo** (☀), **zoom** de toda la ventana (también Ctrl + «+» / «−» / 0), letra y tamaño del texto decodificado, del skimmer y de las teclas de macro, **color del texto**, **color del fondo**, **Texto grande** (una casilla para quien ve mal) y **colores según tu log** (nueva verde, otra banda amarillo, duplicada gris). Los colores se ven enseguida en la ventana principal.

### Decodificación

| Ajuste | Qué hace | De fábrica |
|---|---|---|
| **Motor** | Marcado = **DeepCW** (red neuronal, unos 2 s de retraso, muchos menos errores). Sin marcar = clásico (contesta al momento). | DeepCW |
| **Tono desde la radio** | Usa el tono CW de la radio. Déjalo encendido. | encendido |
| **Enganche automático** | El decodificador sigue a la estación aunque esté unas decenas de Hz desplazada. | encendido |
| **Centrado automático (AFC)** | Mueve el VFO para mantener la señal en el tono (también con la tecla AFC). | apagado |
| **Cambio de frecuencia** | Borra la pantalla cuando cambias de frecuencia o de banda. | encendido |
| **Base de datos de indicativos** | MASTER.SCP o similar; vacío = la que lleva CWK dentro. Los indicativos conocidos se ponen naranjas. | vacío |

### Skimmer y spots

Con el IC-705, el IC-905 y el IC-9700 el skimmer usa el audio del filtro: **Ancho de banda**, **Espectro invertido** y los colores de los spots en el panorama de la radio **no tienen efecto** (la radio no muestra spots). Estos sí valen:

| Ajuste | Qué hace | De fábrica |
|---|---|---|
| **Umbral de detección (dB)** | Cuánto tiene que sobresalir una señal del ruido para decodificarla. | 5 |
| **Señales con DeepCW** | Cuántas señales decodificar con la red neuronal. | 48 |
| **Spots a los programas de log** | El pequeño DX cluster de CWK, un servidor Telnet en localhost (puerto **7300**). | encendido |
| **Cluster** / **Dirección** / **Puerto** | Spots del DX cluster en la cascada (Log4OM en `127.0.0.1:7373` o un nodo en la red). | apagado |

### Contest

Número de serie (`{NR}`), **Volver a 001**, números cortos (0 → T, 9 → N) y las **macros de concurso** F1–F8 y Mayús + F1–F8 (capítulo 13).

### Log y actualizaciones

| Ajuste | Qué hace | De fábrica |
|---|---|---|
| **Envío UDP** / **Formato** / **Dirección** / **Puerto** | Manda el QSO al programa de log (Log4OM, como WSJT-X/JTDX) en `127.0.0.1:2237`. | encendido |
| **Archivo ADIF** | Dónde se añade cada QSO. Vacío = Documentos › CWKey › cwkey.adi. | vacío |
| **Log para el desarrollador** | **Abrir la carpeta del log** y **Copiar informe** (capítulo 20). | — |
| **Mostrar de nuevo** | **Configuración inicial…** y la **ventana de contribución** | — |

## 18. Atajos y ratón

| Tecla o gesto | Qué hace |
|---|---|
| F1…F8 | macros del primer banco (con Contest: macros de concurso) |
| Mayús + F1…F8 | macros del segundo banco |
| Intro en la línea de texto | manda el texto escrito |
| Intro en la casilla Indicativo (Contest encendido) | CQ, luego intercambio, luego TU y log |
| Esc | para la transmisión |
| Ctrl + Intro | Log QSO |
| Ctrl + Supr | borra la pantalla de decodificación |
| Ctrl + «+» / «−» / 0 | agrandar / reducir / tamaño normal |
| Clic en la cascada | la radio va a esa señal |
| Rueda en la cascada | velocidad (Ctrl: intensidad, Mayús: blanco) |
| Clic en la placa XIT | XIT encendido / apagado |
| Flechas ⌃ ⌄ o rueda en XIT | ±10 Hz (Mayús + rueda: ±1 Hz) |
| Clic derecho en XIT | cambia el signo del split |
| Flechas ⌃ ⌄ o rueda en WPM | ±1 WPM |
| Clic en el panorama del skimmer | escuchar en el VFO A |
| Clic derecho en el panorama | transmitir en split en el VFO B |
| Rueda en el panorama | zoom |
| Clic en la línea de Pile Up | transmitir en la frecuencia «siguiente» |
| Doble clic en una fila del skimmer | va a esa estación y abre Decodificar |
| Clic en un indicativo naranja | lo copia en la casilla Indicativo |
| Doble clic en una palabra | la comprueba con cty.dat y la copia si es un indicativo |
| Clic derecho en la línea TX naranja | borra el historial de transmisión |
| Rueda o clic en ◐ | transparencia del fondo |

## 19. Problemas frecuentes

- **Punto gris, «IC-705 no encontrado»**: ¿está instalado el **USB Driver** de Icom? ¿El cable es de **datos** (no solo de carga) y está en la toma **[micro USB]**? ¿La radio está encendida? Ningún otro programa (logger, WSJT-X, RS-BA1…) puede tener abierto el puerto COM. Prueba a elegir a mano el puerto COM «IC-705 Serial Port A (CI-V)» en **⚙ › Conexión**.
- **IC-905 no encontrado**: el cable **USB-C** va al **controlador** (RC-905), con el **USB Driver** del IC-905 instalado; en **⚙ › Conexión** tiene que estar elegido **Icom IC-905**.
- **IC-9700 no encontrado**: cable en la toma **[USB]** trasera, **USB Driver** del IC-9700 instalado, e **Icom IC-9700** elegido en **⚙ › Conexión**.
- **Con el transverter la frecuencia no cuadra del todo**: corrige el desplazamiento de esa banda en **⚙ › Conexión** (desplazamiento XVTR) (capítulo 7).
- **La radio no se encuentra después de cambiar la dirección CI-V**: CWK la busca también con otras direcciones; si no basta, vuelve a poner en la radio **CI-V Address = A4h** (IC-705), **ACh** (IC-905) o **A2h** (IC-9700).
- **Frecuencia correcta pero no decodifica**: en la radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. En Windows comprueba **Configuración › Privacidad › Micrófono › Permitir que las aplicaciones de escritorio accedan al micrófono = Activado**. En **⚙ › Conexión › Tarjeta de sonido** prueba a elegir «USB Audio CODEC» a mano.
- **El punto es naranja**: la radio no está en CW. CWK la pone en CW al conectarse; si la cambias a mano, vuelve a ponerla en CW.
- **El panorama del skimmer está vacío**: espera unos segundos después de conectar; si sigue vacío, desconecta y vuelve a conectar con **Desconectar / Conectar**.
- **El skimmer no encuentra estaciones que oigo más lejos**: es normal con el IC-705, el IC-905 y el IC-9700, solo decodifica dentro del filtro (capítulo 1). Gira el mando para meterlas en el filtro.
- **Las macros no transmiten**: comprueba que la radio está en CW. Si el break-in está apagado CWK activa SEMI solo (lo escribe arriba); si sigue sin transmitir, pon **BK-IN** en SEMI o FULL a mano.
- **El primer punto se corta al transmitir**: aumenta **BK-IN Delay** en la radio.
- **El texto decodificado está lleno de letras al azar**: la estación es demasiado débil o hay QRM; estrecha el filtro de la radio, o deja **Trust** encendido en el skimmer.

## 20. Informar de un problema y enviar el log

La manera más rápida de que se arregle un problema es mandar al desarrollador el **archivo de log** de CWK, un archivo de texto donde CWK escribe todo lo que pasa con la radio.

| Sistema | Carpeta | Archivo |
|---|---|---|
| Windows | `C:\Users\<nombre>\Documents\CWKey` | **cwkey-log_…txt** |

En cada arranque CWK abre un log nuevo, con **indicativo, radio, fecha y hora** en el nombre, por ejemplo `cwkey-log_IZ0JNY_IC-705_2026-12-04_1325.txt`: quien lo recibe sabe enseguida de quién es y de cuándo. CWK guarda los **últimos 10** y borra los más viejos.

No hace falta buscarlo: en **⚙ › Log y actualizaciones** pulsa **Abrir la carpeta del log**; el más reciente es el de fecha y hora más recientes.

1. **Repite el problema**, para que quede en el log.
2. Pasa el ratón por el **punto** y apunta el mensaje.
3. En ⚙ › Log y actualizaciones pulsa **Copiar informe**: versión, sistema, radio y las últimas líneas del log van al portapapeles. Pégalas (Ctrl + V) en un mensaje.
4. **Cierra CWK** y adjunta el **log más reciente** a una issue en <https://github.com/IZ0JNY/CWKey/issues>, o mándalo a IZ0JNY.
5. Escribe la **radio** (IC-705, IC-905 o IC-9700, con su versión de firmware), el **sistema** (Windows 10, Windows 11), la **versión de CWK** (en ©) y **qué hiciste** antes del problema.

### Log detallado

En **⚙ › Log y actualizaciones** está la casilla **Log detallado**. Cuando está encendida, en el log entran también cada indicativo leído por el skimmer (frecuencia, dB, WPM y texto), cada spot mandado por el puerto Telnet, los programas que se conectan al puerto de spots y los cambios de estado de la radio. Es solo para pruebas: enciéndela cuando te lo pida el desarrollador y apágala después.

## 21. Apoyar CWK

CWK nace de la pasión por el CW. Si te resulta útil, una contribución ayuda a Ivan IZ0JNY y a Yasu JI0VIF a seguir desarrollándolo.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribuir con PayPal (lo que quieras)</a></div>

En el programa la misma ventana se abre desde **©** (créditos) y desde **⚙ › Log y actualizaciones**.

Abajo en la ventana de contribución y en los créditos está la lista de **Donantes**, los que ya han contribuido: ¡gracias! La lista está también en la ventana de bienvenida y CWK la actualiza sola desde GitHub en cada arranque.

¡Gracias! 73 de IZ0JNY.


---

CWK se ofrece sin garantía. Desarrollado por Ivan IZ0JNY, Yasu JI0VIF y Daniel DA6NEL, con IC8TEM (partes de IP-TRX-CTRL). DeepCW es de e04 (licencia MIT, <https://github.com/e04/web-deep-cw-decoder>). La conexión por red sigue el protocolo de Icom documentado por wfview (W6EL y M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat es de AD1C (<https://www.country-files.com>). Las capturas de CWK for IC-705 / IC-905 / IC-9700 están hechas con una radio simulada; algunos recortes vienen de las otras versiones de CWK y pueden tener pequeñas diferencias. Para preguntas y problemas escríbenos: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · grupo de Telegram <https://t.me/CWKeySupport>
