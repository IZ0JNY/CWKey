# CWK for IC-705 / IC-905 / IC-9700 1.9 — Manuel d'utilisation

**Décodeur, skimmer et manipulateur CW pour les Icom IC-705, IC-905 et IC-9700, avec un seul câble USB.**

Version 1.9 · Développé par Ivan IZ0JNY, Yasu JI0VIF et Daniel DA6NEL, avec IC8TEM · Décodage DeepCW de e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for IC-705 / IC-905 / IC-9700 en mode Skimmer](manual/ic705/fr/ic705-skimmer.png)

<div class="toc" markdown="1">

**Sommaire**

**Partie 1 — Pour commencer**

1\. CWK for IC-705 / IC-905 / IC-9700 : ce qu'il fait  
2\. Installation  
3\. Brancher l'IC-705  
4\. Brancher l'IC-905  
5\. Brancher l'IC-9700  
6\. Sans câble : Wi-Fi et réseau (LAN)  
7\. CWK pour les hyperfréquences : transverters  
8\. Premier démarrage : indicatif, radio, langue, contribution  

**Partie 2 — Utiliser CWK**

9\. La fenêtre de CWK en un coup d'œil  
10\. Décodage : écouter et décoder une station  
11\. Skimmer : toutes les stations dans le filtre  
12\. Pile Up : contacter un DX en split  
13\. Contest : Entrée, macros de concours et numéros de série  
14\. DX Alert : être averti quand un DX apparaît  
15\. Émettre et macros  
16\. Log QSO, Log4OM et DX cluster  

**Partie 3 — Réglages et aide**

17\. Réglages (⚙)  
18\. Raccourcis et souris  
19\. Problèmes fréquents  
20\. Signaler un problème et envoyer le journal  
21\. Soutenir CWK  

</div>

<div class="pb"></div>

# Partie 1 — Pour commencer

## 1. CWK for IC-705 / IC-905 / IC-9700 : ce qu'il fait

**CWK for IC-705 / IC-905 / IC-9700** est la version de CWK faite **uniquement pour les Icom IC-705, IC-905 et IC-9700**. Au premier démarrage vous choisissez laquelle des trois vous avez. Elle se connecte à la radio avec **un seul câble USB** et fait trois choses :

- elle **décode** le CW de la station que vous écoutez, lettre par lettre, avec le réseau neuronal **DeepCW** et le **moteur renforcé** qui lit les indicatifs entiers même quand ils sont faibles ;
- avec le **skimmer** elle liste toutes les stations qu'elle entend, avec indicatif, pays, vitesse et texte ;
- elle **émet** en CW avec les macros F1–F8 et la ligne de texte, en utilisant le manipulateur de la radio.

### À savoir : l'IC-705, l'IC-905 et l'IC-9700 n'envoient que l'audio au PC

L'IC-705, l'IC-905 et l'IC-9700 n'ont pas de sortie **I/Q** (celle qu'ont par exemple l'IC-7610 ou les SunSDR). Sur le câble USB elles n'envoient que l'**audio** de réception. C'est pourquoi :

- le décodage et le skimmer ne voient **que les stations dans le filtre de la radio**, environ **3 kHz** autour de la fréquence ;
- le **panorama** en haut du skimmer ne montre **que cette tranche** (environ 3,5 kHz) : ce que vous voyez, c'est ce que CWK décode. Pour les autres stations, tournez le bouton ou changez de fréquence.

Vous faites des **hyperfréquences** ? C'est aussi la version **pour les hyperfréquences** : avec la touche **XVTR** et les décalages des transverters, CWK travaille jusqu'à 241 GHz et affiche la vraie fréquence (chapitre 7).

Pour élargir au maximum la zone décodée, utilisez dans la radio le filtre CW le plus large (FIL1).

### Ce qu'il faut

- Un PC sous **Windows 10 ou 11, 64 bits**.
- L'**IC-705** avec un **câble USB de données** (micro USB côté radio), l'**IC-905** avec un câble **USB-C** de données sur le contrôleur, ou l'**IC-9700** avec un câble USB A-B (celui des imprimantes). Certains câbles ne font que charger : avec ceux-là le PC ne voit pas la radio.
- Le **USB Driver** d'Icom pour votre radio (chapitres 3, 4 et 5).

## 2. Installation

### Avec l'installateur (conseillé)

1. Téléchargez **CWK-IC705-905-9700-Setup.exe**.
2. Double-cliquez sur le fichier. Si Windows affiche « Windows a protégé votre ordinateur », appuyez sur **Informations complémentaires › Exécuter quand même**.
3. Choisissez la langue de l'installation et acceptez la licence.
4. Si vous le souhaitez, cochez **Icône sur le bureau**. Appuyez sur **Installer**.
5. À la fin, laissez coché **Lancer CWK for IC-705 / IC-905 / IC-9700** et appuyez sur **Terminer**.

L'installateur place le programme **toujours dans le même dossier**, **C:\Program Files\CWK IC705-905-9700**, et crée l'icône **CWK for IC-705 - IC-905 - IC-9700** dans le menu Démarrer. Pour mettre à jour, il suffit d'installer la nouvelle version par-dessus l'ancienne : **réglages, macros et log sont conservés**. Si le programme est ouvert, l'installateur le ferme tout seul.

Comme le dossier ne change jamais, vous pouvez faire démarrer CWK avec Windows : copiez l'icône du menu Démarrer dans le dossier **Démarrage** (touches **Windows + R**, tapez `shell:startup`, Entrée).

### Sans installer (zip)

1. Téléchargez **CWK-IC705-905-9700.zip**.
2. Ouvrez le zip et extrayez **CWK-IC705-905-9700.exe** dans un dossier de votre choix.
3. Double-cliquez sur **CWK-IC705-905-9700.exe**.

### Désinstaller

**Paramètres de Windows › Applications › CWK for IC-705 / IC-905 / IC-9700 › Désinstaller**. Les réglages et le log restent sur le PC : si vous réinstallez, vous les retrouvez.

## 3. Brancher l'IC-705

### 1. Le pilote Icom

1. Sur le site d'Icom, cherchez **IC-705 › Support › Downloads** et téléchargez le **USB Driver** (le même que pour WSJT-X ou les mises à jour du firmware).
2. Installez-le **avant** de brancher le câble.
3. Branchez le câble USB sur la prise **[micro USB]** de l'IC-705 et allumez la radio.

Windows voit deux ports COM, **IC-705 Serial Port A (CI-V)** et **IC-705 Serial Port B**, et une carte son **USB Audio CODEC**. CWK utilise le port **A** et la carte son : il les trouve tout seul.

### 2. Dans la radio

Avec les réglages d'usine de l'IC-705 il n'y a **qu'une chose à vérifier** :

| Où | Rubrique | Valeur |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (usine) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (usine) |
| Touche **BK-IN** de la radio | break-in | **SEMI** ou **FULL**. S'il est coupé, CWK active SEMI tout seul avant d'émettre |

Si vous avez changé l'adresse CI-V, inutile de la remettre : CWK trouve la radio même avec une autre adresse. Contrairement à l'IC-7300, l'IC-705 **n'a pas besoin** de « CI-V USB Port » ni de « CI-V USB Baud Rate » : son port USB est toujours rapide.

### 3. Dans CWK

1. Ouvrez CWK. Au premier démarrage, tapez votre indicatif et choisissez **Icom IC-705** comme radio (chapitre 8).
2. CWK cherche la radio tout seul : en haut à gauche la **LED « Connecté »** devient verte et **IC-705** apparaît dessous. À côté s'affiche la fréquence en grand.
3. À la connexion, CWK met la radio en **CW** et lit la vitesse du manipulateur et la tonalité.

![CWK connecté à l'IC-705](manual/ic705/fr/ic705-decodifica.png)

### Les touches de bande de l'IC-705

Sous la fréquence, la ligne **RX BAND** change de bande d'un clic : **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** et **70cm**. Chaque touche **revient à la dernière fréquence utilisée sur cette bande** ; la première fois elle va au début exact de la bande (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). La touche de la bande où vous êtes est allumée.

![Les touches de bande avec l'IC-705, sur 70 cm](manual/ic705/fr/ic705-banda-70cm.png)

Si le point reste gris, passez dessus avec la souris : ce qu'il faut vérifier apparaît pas à pas (voir aussi le chapitre 19).

### Utiliser l'IC-705 aussi avec un autre programme

Un port COM ne peut être ouvert que par **un programme à la fois**. Si vous utilisez aussi un logiciel de log ou WSJT-X sur le même port, fermez-le avant d'ouvrir CWK (ou reliez le log à CWK par UDP, chapitre 16).

## 4. Brancher l'IC-905

L'IC-905 ne travaille **qu'à partir de 144 MHz** : 2 m, 70 cm, 23 cm, 13 cm, 6 cm et, avec l'option CX-10G, 3 cm (10 GHz). Pas de HF. Le câble se branche sur le **contrôleur** RC-905, pas sur l'unité RF.

### 1. Le pilote Icom

1. Sur le site d'Icom, cherchez **IC-905 › Support › Downloads** et téléchargez le **USB Driver**.
2. Installez-le **avant** de brancher le câble.
3. Branchez un câble **USB-C de données** sur la prise **[USB]** (type C) du contrôleur et allumez la radio.

Windows voit deux ports COM, **IC-905 Serial Port A (CI-V)** et **IC-905 Serial Port B**, et une carte son **USB Audio CODEC**. CWK utilise le port **A** et la carte son : il les trouve tout seul.

### 2. Dans la radio

| Où | Rubrique | Valeur |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (usine) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (usine) |
| Touche **BK-IN** de la radio | break-in | **SEMI** ou **FULL**. S'il est coupé, CWK active SEMI tout seul avant d'émettre |

### 3. Dans CWK

1. Ouvrez CWK. Au premier démarrage, tapez votre indicatif et choisissez **Icom IC-905** comme radio (chapitre 8). Si vous aviez choisi la 705 : **⚙ › Connexion › Type de radio › Icom IC-905** et **Enregistrer**.
2. En haut à gauche la **LED « Connecté »** devient verte et **IC-905** apparaît dessous.
3. CWK met la radio en **CW** et lit la vitesse du manipulateur et la tonalité.

### Les touches de bande de l'IC-905

Avec l'IC-905 la ligne **RX BAND** ne montre que ses bandes : **2m**, **70cm**, **23cm**, **13cm**, **6cm** et **3cm**. Chaque touche revient à la dernière fréquence utilisée sur cette bande ; la première fois elle va au début exact (144,000, 432,000, 1296,000, 2320,000, 5760,000, 10368,000). La touche **3cm** ne fonctionne que si la radio a l'unité 10 GHz (CX-10G).

![Les touches de bande avec l'IC-905, sur 10 GHz](manual/ic705/fr/ic905-banda-3cm.png)

Sur 10 GHz la radio utilise un nombre plus long pour la fréquence (6 octets au lieu de 5) : CWK le sait et s'en occupe tout seul.

## 5. Brancher l'IC-9700

L'IC-9700 travaille sur **2 m, 70 cm et 23 cm**. Le câble USB se branche sur la prise **[USB]** à l'arrière de la radio (câble A-B, celui des imprimantes).

### 1. Le pilote Icom

1. Sur le site d'Icom, cherchez **IC-9700 › Support › Downloads** et téléchargez le **USB Driver**.
2. Installez-le **avant** de brancher le câble.
3. Branchez le câble USB sur la prise **[USB]** à l'arrière et allumez la radio.

Windows voit deux ports COM, **IC-9700 Serial Port A (CI-V)** et **IC-9700 Serial Port B**, et une carte son **USB Audio CODEC**. CWK utilise le port **A** et la carte son : il les trouve tout seul.

### 2. Dans la radio

| Où | Rubrique | Valeur |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (usine) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (usine) |
| Touche **BK-IN** de la radio | break-in | **SEMI** ou **FULL**. S'il est coupé, CWK active SEMI tout seul avant d'émettre |

CWK suit la bande **Main** (celle qui est sélectionnée). Il trouve tout seul la vitesse du port USB.

**IC-9700 avec le firmware transverter de SQ6EMM** : ce firmware modifié fait annoncer directement par la radio la fréquence finale du transverter, par exemple 10368 MHz. Depuis la 1.9, CWK lit aussi cette fréquence correctement (au-dessus de 10 GHz la radio utilise un nombre plus long, 6 octets au lieu de 5). Dans ce cas, laissez la touche **XVTR** éteinte (chapitre 7).

### 3. Dans CWK

1. Au premier démarrage, tapez votre indicatif et choisissez **Icom IC-9700** comme radio (chapitre 8). Si vous aviez une autre radio : **⚙ › Connexion › Type de radio › Icom IC-9700** et **Enregistrer**.
2. En haut à gauche la **LED « Connecté »** devient verte et **IC-9700** apparaît dessous.
3. CWK met la radio en **CW** et lit la vitesse du manipulateur et la tonalité.

### Les touches de bande de l'IC-9700

Avec l'IC-9700 la ligne **RX BAND** montre **2m**, **70cm** et **23cm** (la première fois 144,000, 432,000, 1296,000, ensuite la dernière fréquence utilisée). À côté se trouve la touche **XVTR** pour les transverters (chapitre 7).

![Les touches de bande avec l'IC-9700, sur 23 cm](manual/ic705/fr/ic9700-banda-23cm.png)

## 6. Sans câble : Wi-Fi et réseau (LAN)

CWK peut se connecter à la radio **aussi sans câble USB**, par votre réseau domestique : l'**IC-705** par son **Wi-Fi**, l'**IC-905** et l'**IC-9700** par la prise **LAN**. Par le réseau passent aussi bien les commandes (CI-V : fréquence, bandes, émission CW) que l'audio de réception que CWK décode. Le PC et la radio doivent être sur le **même réseau**.

### Dans la radio

1. **IC-705** : MENU › SET › **WLAN Set** : connectez la radio à votre réseau Wi-Fi, puis **Remote Settings**. **IC-905 / IC-9700** : MENU › SET › **Network** (câble LAN branché).
2. **Network Control** = **ON**. Le réglage prend effet après avoir **éteint et rallumé** la radio.
3. **Network User1 ID** et **Network User1 Password** : choisissez un utilisateur et un mot de passe. Vous les taperez dans CWK.
4. Relevez l'**adresse IP** de la radio (dans le menu réseau, Connection Status), par exemple 192.168.1.50.

### Dans CWK

Dans **⚙ › Connexion**, sous **Connexion**, choisissez **Réseau (Wi-Fi / LAN)** et tapez l'adresse IP, l'utilisateur et le mot de passe de la radio. Appuyez sur **Enregistrer** : CWK se connecte et « connecté par le réseau » apparaît en haut.

![Liaison réseau : adresse IP, utilisateur et mot de passe de la radio](manual/ic705/fr/ic705-rete-impostazioni.png)

Si l'utilisateur ou le mot de passe est faux, CWK le dit en haut et dans le journal. Si la radio est déjà utilisée par un autre programme réseau (par exemple RS-BA1 ou wfview), fermez-le d'abord.

La liaison réseau suit le protocole Icom ouvert et documenté par **wfview** (Elliott Liggett W6EL et Phil Taylor M0VSE, licence GPL-3.0, <https://gitlab.com/eliggett/wfview>). Merci !

## 7. CWK pour les hyperfréquences : transverters

C'est aussi la version de CWK **pour les hyperfréquences**, avec les **décalages des transverters**. Si vous utilisez la radio comme **fréquence intermédiaire (FI)** d'un transverter, CWK affiche la **vraie fréquence**. Par exemple, avec le transverter 10 GHz et la radio sur 144,000 MHz, CWK affiche **10368,000 MHz**.

Si vous n'utilisez pas de transverter, laissez la touche **XVTR** éteinte et ne faites rien : CWK fonctionne comme avec n'importe quelle IC-705, IC-905 ou IC-9700.

### L'allumer

1. Mettez la radio sur la FI du transverter : **2 m (144)** ou **70 cm (432)**.
2. Appuyez sur la touche **XVTR** dans la ligne **RX BAND**. Elle devient **orange** et à côté apparaissent les touches de vos bandes de transverter, c'est-à-dire les bandes cochées dans **⚙ › Connexion** (par défaut seulement **10G** ; possibles 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Cliquez sur la bande du transverter que vous utilisez, par exemple **10G**. Elle devient **orange** elle aussi et CWK met la radio sur la FI : la première fois au début exact de la bande (avec 10G et le décalage 10224 la radio va sur 144,000 et CWK affiche 10368,000), ensuite sur la dernière fréquence utilisée avec ce transverter. Si vous avez plusieurs transverters sur 2 m (par exemple 10, 24 et 47 GHz), vous passez de l'un à l'autre d'un clic.
4. Dès lors la fréquence est la vraie **partout dans CWK** : en haut, dans le skimmer, dans les spots, dans le log et dans le cluster. Sur la radio vous voyez toujours la FI (par exemple 144,000).
5. Quand vous cliquez sur une station, un spot ou la fréquence, CWK **soustrait le décalage tout seul** et envoie la FI à la radio. Vous voyez et cliquez toujours la vraie fréquence.
6. Pour l'éteindre, appuyez de nouveau sur **XVTR**. Une touche de bande de la radio (2m, 70cm…) éteint aussi le transverter.

![XVTR sur 10 GHz : radio sur 144,000, CWK affiche 10368,000](manual/ic705/fr/ic705-xvtr-10ghz.png)

### Le transverter ne s'allume que sur sa FI

Les décalages ne valent **qu'avec une FI 2 m (144 MHz) ou 70 cm (432 MHz)**. Le transverter ne s'allume que si la radio est sur sa FI. Si la radio est sur une autre bande, le transverter **reste éteint** : la touche de la bande devient **rouge**, en passant la souris dessus vous lisez par exemple « éteint : mettez la radio sur 2m », et la fréquence affichée reste celle de la radio. Quand vous mettez la radio sur la FI, le transverter s'allume tout seul.

![XVTR avec FI 2m et radio sur 23 cm : il reste éteint](manual/ic705/fr/ic9700-xvtr-if-sbagliata.png)

### Les décalages : chacun règle les siens

Dans **⚙ › Connexion** il y a **une ligne par bande** (1,2 / 2,4 / 5,7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Chacune a une **case à cocher** : cochez les bandes des transverters que vous utilisez, et seules celles-ci apparaissent à côté de la touche XVTR. Tapez ensuite le **décalage** (offset) de votre transverter en MHz, c'est-à-dire son oscillateur local (vraie fréquence = fréquence de la radio + décalage), et choisissez la **FI** (« IF » dans le programme), **2m** ou **70cm** : ce n'est que la bande de la radio, c'est le décalage qui donne la fréquence exacte de la FI (par exemple FI 435 MHz pour 10 GHz : décalage 9933). Le décalage est libre, décimales comprises : par exemple **10224**, **10223** ou **10223,995**. Appuyez sur **Enregistrer**.

Si votre radio annonce déjà la fréquence finale du transverter (par exemple l'IC-9700 avec le firmware **SQ6EMM**, qui affiche 10368 MHz), **laissez la touche XVTR éteinte** : CWK lit la fréquence complète, et avec XVTR allumé le décalage serait ajouté deux fois.

Au départ chaque ligne est déjà remplie avec le décalage le plus courant. Si vous changez la FI et que le décalage était celui proposé, CWK met tout seul celui proposé pour la nouvelle FI.

| Bande | Décalage avec FI 144 MHz | Décalage avec FI 432 MHz |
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

![Décalages des transverters, une ligne par bande, dans ⚙ › Connexion](manual/ic705/fr/ic9700-xvtr-impostazioni.png)

Avec l'IC-905, qui monte seule jusqu'à 10 GHz, le transverter sert en général pour **24, 47 et 76 GHz**.

## 8. Premier démarrage : indicatif, radio, langue, contribution

![Fenêtre de bienvenue](manual/ic705/fr/ic705-prima-apertura.png)

La première fois que vous ouvrez CWK, la fenêtre de bienvenue apparaît. Elle ne demande que deux choses :

1. **Votre indicatif**. Pendant que vous le tapez, le pays et vos **zones CQ et ITU** apparaissent dessous, reconnus d'après le préfixe.
2. **Votre radio** : choisissez **Icom IC-705**, **Icom IC-905** ou **Icom IC-9700**. Dessous vous lisez en bref comment la brancher et la limite de l'audio (chapitre 1).
3. Appuyez sur **Commencer**.

Si plus tard vous changez de radio (par exemple de la 705 à la 9700), choisissez l'autre dans **⚙ › Connexion › Type de radio** et appuyez sur **Enregistrer** : CWK se reconnecte et affiche les touches de bande de la nouvelle radio.

![Choisir la radio](manual/ic705/fr/ic705-elenco-radio.png)

En bas de la fenêtre se trouvent les noms des **donateurs** qui aident CWK. Tout peut être changé plus tard avec la touche **⚙**. Pour revoir cette fenêtre : **⚙ › Log et mises à jour › Configuration initiale…**

### Langue

CWK parle **italien, anglais, espagnol, français, russe et allemand**. Dans **⚙ › Station › Langue** choisissez **Automatique** (la langue de l'installateur, ou celle de Windows) ou une langue fixe. La nouvelle langue s'applique **au prochain démarrage**.

### La fenêtre de contribution

Après un certain temps d'utilisation, la fenêtre de **contribution volontaire** apparaît une fois : si CWK vous plaît vous pouvez envoyer une petite contribution avec la touche PayPal (le montant que vous voulez), ou simplement la fermer. Avec **Ne plus afficher** elle ne revient plus. Elle ne bloque rien : le programme fonctionne entièrement dans tous les cas (chapitre 21).

<div class="pb"></div>

# Partie 2 — Utiliser CWK

## 9. La fenêtre de CWK en un coup d'œil

![La fenêtre de CWK for IC-705 / IC-905 / IC-9700](manual/ic705/fr/ic705-decodifica.png)

**En haut, de gauche à droite :**

| Touche ou zone | À quoi elle sert |
|---|---|
| **Déconnecter / Connecter** | Ferme ou rouvre la liaison avec la radio sans fermer CWK. Dessous, la **LED « Connecté »** et le modèle (**IC-705**, **IC-905** ou **IC-9700**). |
| **Point et fréquence** | Vert = connecté et en CW, orange = la radio n'est pas en CW, gris = radio introuvable (passez la souris pour l'aide). **RX 14025.00 / CW** est la fréquence de réception. En split, une ligne rouge **TX** avec la fréquence d'émission apparaît dessous. |
| **XIT** avec flèches | Petit split d'émission pour les pile-ups (chapitre 10). |
| **SPLIT** | Split allumé ou éteint (chapitre 12). |
| **WPM, rapport, S/B** | Vitesse de la station reçue, rapport trait/point et signal/bruit. |
| **Décodage / Skimmer / Macro** | Les trois onglets du programme. |
| **◐ 📌 © ⚙** | ◐ transparence du fond ; 📌 toujours au premier plan ; © crédits ; ⚙ réglages. |
| **RX BAND** | Un clic met la radio sur cette bande. IC-705 : 160m … 6m, 2m, 70cm. IC-905 : 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700 : 2m, 70cm, 23cm. |
| **XVTR** | Allume ou éteint le transverter. Allumé, les touches des bandes cochées (1,2G … 241G) apparaissent à côté : celle utilisée est orange et la fréquence affichée est la vraie ; rouge si la radio n'est pas sur la FI (chapitre 7). |

**Au milieu** se trouve la **cascade** avec les lettres sous les signaux (onglet Décodage) ou le **panorama** et la liste des stations (onglet Skimmer). Sous la cascade : **DX Alert**, **Pile Up**, **Contest**, **599**, le curseur **☀**, **Cluster**, **AFC**, **● Rec** et **✕ Effacer**.

Le curseur **☀** est la **luminosité** : plus sombre à gauche, plus clair à droite. Il est aussi dans la ligne **SKIMMER** et agit sur la cascade comme sur le panorama : déplacez-en un et l'autre suit. Sur la cascade, **Maj + molette** fait la même chose, **Ctrl + molette** change l'intensité et la **molette** la vitesse.

**En bas** : les touches de macro **F1 … F8**, la **ligne de texte** à émettre (Entrée), la case **Indicatif**, votre vitesse **WPM**, **Log QSO** et **Stop** (Échap).

## 10. Décodage : écouter et décoder une station

C'est l'écran de tous les jours : vous écoutez une station, vous la lisez et vous répondez.

### Pas à pas

1. Appuyez sur l'onglet **Décodage** en haut.
2. **Amenez la station sur la ligne bleue** : tournez le bouton de la radio, ou **cliquez sur sa trace** dans la cascade. La radio se déplace et place ce signal sur la tonalité.
3. Après environ 2 secondes le texte apparaît sous la cascade et dans la zone de texte. Les lettres grises deviennent blanches quand DeepCW est sûr.
4. En haut vous lisez la **vitesse** de la station (WPM), le rapport trait/point et le rapport signal/bruit.
5. L'**indicatif** de la station est orange quand il est dans la base de données : **un clic** et il va dans la case Indicatif en bas.
6. Répondez avec les macros (chapitre 15) et enregistrez avec **Log QSO** (chapitre 16).

### La cascade

![La cascade expliquée](manual/fr/ill-cascata.png)

La cascade est **horizontale** : le temps défile de gauche à droite et la fréquence audio est verticale. Ainsi les lettres sont juste sous les points et les traits qui les ont produites.

| Ce que vous faites | Ce qui se passe |
|---|---|
| **Cliquer sur une trace** | la radio va sur ce signal et l'amène sur la ligne bleue |
| **Molette** | vitesse de défilement (en haut à droite : combien de secondes elle couvre) |
| **Ctrl + molette** | intensité |
| **Maj + molette** | à quel point les signaux forts deviennent blancs (comme le curseur ☀) |
| **Tirer le bord gris en bas** | cascade plus haute ou plus basse |

### L'indicatif : trois façons de l'obtenir

La case **Indicatif** en bas est le cœur du QSO : les macros l'utilisent pour `{CALL}`, Log QSO l'enregistre et Log4OM le reçoit tout de suite.

1. **Un clic sur un indicatif orange** dans le texte : cet indicatif, et seulement lui, va dans la case.

![Un clic sur un indicatif orange](manual/fr/scp-click.png)

2. **Double-clic sur n'importe quel mot** : CWK le vérifie avec **cty.dat**. Si c'est un indicatif valide il va dans la case et le pays avec ✓ s'affiche en haut ; sinon (par exemple « CQ », « TEST », « 5NN ») un avis rouge dit pourquoi.

![Indicatif valide](manual/fr/dclick-ok.png)

3. **À la main** : tapez-le dans la case. Le texte est centré et en gras.

À côté de la case, CWK vous dit si la station est **déjà dans votre log** (fichier cwkey.adi) : rien si elle est nouvelle, « **autre bande** » si vous l'avez contactée sur une autre bande, « **DUPE** » si vous l'avez déjà contactée sur cette bande. La couleur de l'indicatif change aussi (par défaut vert nouveau, jaune autre bande, gris doublon ; modifiables dans ⚙ › Affichage).

### XIT : le petit split pour les pile-ups

![XIT éteint (en haut) et allumé (en bas)](manual/fr/v07-xit.png)

1. **Cliquez sur la plaquette XIT** : elle s'allume (bleu) et la radio passe en **SPLIT**. Un autre clic l'éteint (gris). La plaquette reste toujours au même endroit.
2. **Flèche ⌃** ou **molette vers le haut** sur la plaquette : +10 Hz. **Flèche ⌄** ou **molette vers le bas** : −10 Hz. La molette agit sur toute la plaquette, sans cliquer.
3. **Maj + molette** : ±1 Hz, pour le réglage fin.
4. **Clic droit** sur la plaquette : change le signe (+20 ↔ −20).
5. Le maximum est ±50 Hz.

Avec l'IC-705, l'IC-905 et l'IC-9700 le XIT est un **vrai split** : CWK place le **VFO B** à quelques Hz du VFO A et allume le **SPLIT** de la radio. Vous écoutez sur A, votre appel part sur B.

### Les autres touches de la ligne sous la cascade

- **Cluster** : affiche ou masque les indicatifs du DX cluster (bleu clair avec ◆).
- **AFC** : centrage automatique. Allumé, CWK déplace le VFO pour garder le signal sur la tonalité. Éteint par défaut : le décodeur suit la station tout seul.
- **● Rec** : enregistre la **dernière minute d'audio** dans un fichier WAV dans Documents › CWK. Utile pour envoyer au développeur un signal qui se décode mal.
- **✕ Effacer** (Ctrl + Suppr) : efface le texte et les lettres sous la cascade.

### Changement de fréquence

Quand vous tournez le bouton ou changez de bande (au moins 300 Hz, dès que le bouton s'arrête), l'écran s'efface tout seul. Si vous allez sur un signal que le skimmer suivait déjà, l'écran commence avec le texte que le skimmer avait décodé. Les clics sur la cascade n'effacent pas. Désactivable dans ⚙ › Décodage › Changement de fréquence.

## 11. Skimmer : toutes les stations dans le filtre

Le skimmer décode **tous** les signaux CW qui arrivent avec l'audio de la radio et les met dans une liste, pendant que vous continuez à travailler. Avec l'IC-705, l'IC-905 et l'IC-9700 il voit les stations **dans le filtre** (environ 3 kHz), et le **panorama** au-dessus de la liste montre exactement cette tranche : chaque pic est une station de la liste.

![Le skimmer](manual/ic705/fr/ic705-skimmer.png)

### Pas à pas

1. Appuyez sur l'onglet **Skimmer**. Le skimmer s'allume tout seul et après quelques secondes les lignes apparaissent.
2. Sur le panorama, un trait vert sous chaque pic marque la station ; la ligne au-dessus dit combien il y a de stations et que le décodage se fait dans le filtre (~3 kHz).
3. **Cliquez sur le panorama** sur un signal : la radio y va. **Clic droit** : vous émettez là en split. Pour voir d'autres stations, tournez le bouton de la radio.
4. Si vous voulez moins de lignes, allumez **CQ only** (seulement les stations qui appellent CQ ou TEST) et/ou **New only** (seulement les stations nouvelles pour vous).
5. **Double-clic sur une ligne** : la radio va sur cette station et CWK passe en Décodage, avec en haut le texte que le skimmer avait déjà lu.
6. Le skimmer continue en arrière-plan quand vous revenez en Décodage. Pour l'arrêter, appuyez sur **ON** (il devient **OFF**).

### Les colonnes de la liste

| Colonne | Ce qu'elle montre |
|---|---|
| **Fréquence** | La fréquence de chaque station. |
| **Indicatif** | L'indicatif reconnu, coloré d'après votre log (vert nouveau, jaune autre bande, gris doublon). |
| **Pays** | Le préfixe du pays ; passez la souris pour le nom. |
| **CQ** | Étiquette bleu clair quand la station appelle CQ ou TEST. |
| **WPM** | La vitesse de cette station. |
| **Texte** | Ce que la station transmet, mis à jour en continu. |

### Trust : seulement les lignes bien décodées

La touche **Trust**, à droite au-dessus de la liste, est **allumée par défaut** : le skimmer ne montre que les lignes avec un indicatif fiable ou un texte lisible. Éteignez-la quand vous voulez voir tout ce que le skimmer entend, même les stations les plus faibles et incertaines.

Le skimmer **cache tout seul** les lignes qui sont presque sûrement du bruit : lettres éparses, seulement des éléments très courts, une porteuse (« ESIESIESI ») ou une balise qui répète toujours le même bloc sans indicatif.

## 12. Pile Up : contacter un DX en split

Dans les pile-ups DX, le DX émet sur une fréquence et écoute ceux qui l'appellent un peu plus haut (« UP »), chaque fois sur une fréquence différente. CWK aide de deux façons : avec le **XIT** pour un split serré (quelques Hz, chapitre 10) et avec le mode **Pile Up** pour un split large.

### Comment ça marche

Le skimmer décode aussi ceux qui appellent. La station qui envoie « 599 » ou « 5NN » est celle que le DX **vient de contacter** : c'est donc là que le DX écoutait. Avec les deux dernières fréquences, CWK calcule où le DX se déplace.

Pile Up s'allume **seulement à la main** : CWK travaille pour vous quand vous le demandez, sans fausses alertes.

### Pas à pas

1. Accordez-vous sur le DX et ouvrez l'onglet **Skimmer**.
2. Appuyez sur **Pile Up** : la touche devient **rouge** et reste allumée jusqu'à ce que vous appuyiez de nouveau.
3. Sous le panorama apparaît **une seule ligne**, par exemple :
    `PILE UP · avant-dernier 7027.40 · dernier 7028.50 · ↑ UP +1.10 kHz · suivant ≈ 7029.60`
    - **avant-dernier** et **dernier** : les fréquences des deux derniers 599 ;
    - **↑ UP** ou **↓ DOWN** avec l'écart : dans quelle direction va le DX et de combien ;
    - **suivant ≈** : où il écoutera probablement ensuite.
    Tant qu'aucun 599 n'a été entendu, la ligne dit « écoute : aucun 599 décodé pour l'instant ». Si vous avez mis le DX dans **DX Alert**, son indicatif et sa fréquence apparaissent aussi au début de la ligne.
4. Sur le panorama : la **flèche rouge (1)** est le dernier 599, l'**orange (2)** l'avant-dernier, la **flèche bleu clair vide « next? »** le suivant probable. La touche **599**, à côté de Contest, allume ou éteint cette fonction : éteinte, pas de flèches, pas de spots 599 sur la radio et pas d'analyse des 599.
5. **Cliquez sur la ligne Pile Up** : votre émission (VFO B, split) va sur la fréquence « suivante ». Ou **clic droit sur le panorama** où vous préférez.
6. Appelez avec **F2** (votre indicatif) et regardez le décodeur : si le DX vous répond, vous voyez votre indicatif dans le texte.
7. À la fin du pile-up, appuyez de nouveau sur **Pile Up** pour l'éteindre, et éteignez le split.

**Avec l'IC-705, l'IC-905 et l'IC-9700** le skimmer ne décode que dans le filtre (environ 3 kHz) : Pile Up ne trouve les 599 des appelants que s'ils sont dans le filtre. Utilisez le filtre CW le plus large et gardez le DX sur le bord bas du filtre, pour que les appels quelques kHz plus haut entrent aussi. Le split utilise le VFO B et le SPLIT de la radio.

### Touche SPLIT et ligne TX

À côté de **XIT** se trouve la touche **SPLIT**. Elle s'allume quand le split est actif dans la radio, même si vous l'avez allumé depuis la radio.

- **Appuyez dessus pour allumer le split** : la fréquence d'émission (VFO B) reste là où vous l'avez mise avec un clic droit sur le skimmer, si elle est à moins de 20 kHz ; sinon elle va **1 kHz plus haut** que la fréquence de réception.
- **Appuyez de nouveau pour éteindre le split** : le XIT s'éteint aussi.
- Avec le split allumé, une **ligne rouge** sous la fréquence montre la fréquence d'émission et l'écart, par exemple `TX 14027.50 · UP 2.50` (`DOWN` quand vous émettez plus bas).
- Clic gauche sur le skimmer ou la cascade : réception. Clic droit : émission.

![Comment lire les flèches 599](manual/fr/ill-pileup.png)

CWK reconnaît aussi les comportements les plus courants du DX : **fixe**, **qui monte**, **qui descend**, **aller-retour** (comme dans cet exemple).

![Le DX fait des allers-retours](manual/fr/v07-599-pattern.png)

## 13. Contest : Entrée, macros de concours et numéros de série

En concours, la vitesse compte. Avec la touche **Contest** allumée, la touche **Entrée** dans la case de l'indicatif fait presque tout.

### Ce qui change avec Contest allumé

- La touche **Contest** est bleue.
- **F1–F8** et **Maj + F1–F8** deviennent les **macros de concours**, que vous écrivez dans **⚙ › Contest** (chapitre 17). Les macros normales restent enregistrées et reviennent quand vous éteignez Contest.
- **Entrée** dans la case de l'indicatif envoie la bonne macro.
- `{NR}`, le **numéro de série**, est envoyé sur trois chiffres (001, 002…) et n'augmente **qu'après l'enregistrement dans le log**.
- Si vous le souhaitez, **chiffres abrégés** : 0 → T et 9 → N (007 → TT7).

### Le déroulement avec Entrée

| Situation | Appuyez sur Entrée et CWK envoie | Macro de concours |
|---|---|---|
| Case indicatif **vide** | le **CQ** | F1 (par défaut `CQ TEST {MYCALL} {MYCALL}`) |
| Vous avez tapé l'**indicatif** | l'**échange** | F2 (par défaut `{CALL} 5NN {NR}`) |
| Il a répondu, encore Entrée | **TU**, le QSO est **enregistré tout seul** et le numéro augmente | F3 (par défaut `TU {MYCALL}`) |

### Pas à pas pour un concours

1. Dans **⚙ › Contest** appuyez sur **Remettre à 001** pour repartir de 001, et choisissez si vous voulez les **chiffres abrégés**.
2. Vérifiez les **macros de concours** (modifiables, chapitre 17). Appuyez sur **Enregistrer**.
3. Appuyez sur **Contest** sous la cascade : la touche devient bleue.
4. Cliquez dans la case **Indicatif** et appuyez sur **Entrée** : le CQ part.
5. Quand quelqu'un répond, tapez son indicatif. Pendant la frappe, une **suggestion** tirée de votre log et de la base de données apparaît à côté de la case (en gris), et un avis rouge **DUPE** si vous l'avez déjà contacté sur cette bande.

![Indicatif à moitié tapé : la suggestion](manual/fr/v07-contest-partial.png)

![Station déjà contactée : DUPE](manual/fr/v07-contest-dupe.png)

6. Appuyez sur **Entrée** : l'échange part (`{CALL} 5NN 007`).
7. Quand il vous a passé son report, appuyez de nouveau sur **Entrée** : **TU** part, le QSO va dans le log (Log4OM et cwkey.adi) et le numéro passe à 008. La case se vide, prête pour le suivant.
8. Pour les répétitions utilisez les touches : par exemple **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Maj + F1 NR** (`{NR} {NR}`).
9. À la fin du concours, éteignez **Contest** : les macros normales reviennent.

### Macros de concours par défaut

| Touche | Nom | Texte |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Échange | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (votre indicatif) | `{MYCALL}` |
| F5 | Son indicatif | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Maj + F1 | NR | `{NR} {NR}` |
| Maj + F2 | 5NN | `5NN {NR}` |
| Maj + F3 | QRZ? | `QRZ? {MYCALL}` |
| Maj + F4 | R | `R` |
| Maj + F5 … F8 | (libres) | remplissez-les comme vous voulez |

### Le cadre CONTEST · CQ WW CW

![Le cadre Contest](manual/pro/fr/pro-contest.png)

Avec **Contest** allumé, le cadre **CONTEST · CQ WW CW** apparaît à droite de la liste :

- **QSO** : les QSO faits depuis le début du concours ;
- **Mult.** : les multiplicateurs, c'est-à-dire pays plus zones CQ, comptés bande par bande ;
- **Rate** : les QSO de la dernière heure ;
- **Points** : points multipliés par les multiplicateurs.

Les comptes viennent du log (cwkey.adi). La touche **↺** commence un nouveau concours et remet le compte à zéro. Si vous allumez Contest plus de 4 jours après la dernière fois, le compte repart tout seul.

Avec Contest allumé, les indicatifs prennent les couleurs des multiplicateurs : **vert** nouveau pays, **jaune** seulement nouvelle zone CQ, **blanc** aucun multiplicateur, **gris** doublon.

## 14. DX Alert : être averti quand un DX apparaît

Vous attendez une DXpédition ou une station rare ? Tapez son indicatif dans **DX Alert** et CWK vous prévient dès qu'il le décode, **n'importe où dans le skimmer**.

![DX Alert : l'indicatif à chercher](manual/fr/v07-dxalert.png)

### Pas à pas

1. Appuyez sur **DX Alert** (sous la cascade, ou dans le skimmer).
2. Une petite fenêtre s'ouvre : tapez l'indicatif du DX (par exemple `9A44A`) et appuyez sur **OK**.
3. La touche devient **jaune** et affiche **DX Alert 9A44A**.
4. Assurez-vous que le skimmer est allumé (**ON**) : c'est lui qui cherche le DX. Avec l'IC-705, l'IC-905 et l'IC-9700 le DX doit passer **dans le filtre de la radio**.
5. **Quand CWK décode le DX** pour la première fois, dans le skimmer :
    - la **touche DX Alert clignote** en jaune ;
    - dans le skimmer son **indicatif clignote** en rouge et blanc dans la **colonne des indicatifs** (le texte décodé ne clignote pas).
6. **Double-clic sur sa ligne** : la radio va sur le DX et passe en Décodage.
7. Si vous allumez aussi **Pile Up**, la ligne Pile Up montre le DX et sa fréquence, et les 599 du DX lui-même ne sont pas comptés comme appelants.
8. Pour changer de DX, appuyez de nouveau sur **DX Alert** et tapez un autre indicatif. Pour l'éteindre, effacez l'indicatif et appuyez sur **OK** : la touche redevient grise.

Le clignotement dure tant que le DX est entendu ; s'il n'est pas décodé pendant deux minutes, il s'arrête et la touche reste jaune fixe.

### Le cadre DX ALERT

Quand vous tapez un DX dans **DX Alert**, le cadre **⚠ DX ALERT** apparaît à droite avec l'indicatif en grand. Quand le skimmer entend le DX, le cadre clignote ; **un clic** sur le cadre met la radio sur sa fréquence.

## 15. Émettre et macros

En bas se trouvent les touches **F1–F8**, la ligne de texte, la case **Indicatif**, la vitesse **WPM**, **Log QSO** et **Stop**.

- **Ligne de texte** : tapez et appuyez sur **Entrée** pour émettre.
- **Vitesse** : flèches **⌃ ⌄** au-dessus et au-dessous du nombre, ou la **molette** sur la case WPM : ±1 WPM par clic ou cran.
- **Échap** ou **Stop** : arrête l'émission tout de suite.
- **F1…F8** : première série. **Maj + F1…F8** : deuxième série. En tenant Maj enfoncée, les touches montrent les noms de la deuxième série.
- Le texte émis défile en **orange** sous le texte reçu, au rythme de ce qui part à l'antenne. Clic droit sur la ligne orange pour l'effacer.

### Macros normales par défaut

| Touche | Nom | Texte |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (votre indicatif) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Réponse | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Report | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Maj + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Maj + F2 | Échange | `{CALL} 5NN {NR}` |
| Maj + F3 | TU | `TU` |
| Maj + F4 | R | `R` |
| Maj + F5 | NR? | `NR?` |
| Maj + F6 | CALL? | `CL?` |
| Maj + F7 | QRL? | `QRL?` |
| Maj + F8 | Nom/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Modifier les macros normales

![Onglet Macro](manual/fr/v07-macro.png)

1. Appuyez sur l'onglet **Macro**.
2. Chaque ligne a le **nom** (ce que vous lisez sur la touche) et le **texte** à envoyer. Dans le texte vous voyez les vrais mots : votre indicatif au lieu de `{MYCALL}`, « INDICATIF » au lieu de `{CALL}`, « NUMÉRO » au lieu de `{NR}`.
3. Tenez **Maj** pour voir et modifier la deuxième série.

![Onglet Macro, deuxième série](manual/fr/v07-macro-shift.png)

4. Appuyez sur **Enregistrer** pour garder les modifications, ou sur **Annuler** pour tout laisser comme avant. Dans les deux cas vous revenez à l'écran précédent.

Les macros de concours se modifient en revanche dans **⚙ › Contest** (chapitre 17).

### Ce que vous pouvez écrire dans les macros

| Écrivez | Devient |
|---|---|
| `{MYCALL}` | votre indicatif |
| `{CALL}` | l'indicatif de la case en bas |
| `{RST}` | le report (en général 599) |
| `{NR}` | le numéro de série à trois chiffres (avec chiffres abrégés s'ils sont activés, seulement avec Contest) |
| `{NAME}` | votre nom |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | signes de procédure avec lettres liées |
| `>` | à partir de là **+2 WPM** |
| `<` | à partir de là **−2 WPM** |

![Vitesse avec > et <](manual/fr/ill-speed.png)

Avec `>` et `<` vous accélérez ou ralentissez une partie d'une macro ; à la fin la vitesse revient à la vitesse de base. Exemple : `5NN >TU<` envoie « 5NN » à vitesse normale et « TU » 2 WPM plus vite.

### Un QSO normal pas à pas

1. **Écoutez la station** : amenez-la sur la ligne bleue (clic sur sa trace ou double-clic dans le skimmer).
2. **Prenez l'indicatif** : un clic sur l'indicatif orange (ou double-clic sur le mot).
3. **Répondez** avec **F5** (Réponse). S'il y a un pile-up, allumez d'abord le **XIT**.
4. **Passez le report** avec **F6** (Report) ou, dans un QSO rapide, avec **F3** (599 TU).
5. **Enregistrez** avec **Ctrl + Entrée** (Log QSO) et appuyez sur **Enregistrer**.
6. **Saluez** avec **F4** (TU 73 SK).

## 16. Log QSO, Log4OM et DX cluster

### Log QSO

**Log QSO** (ou **Ctrl + Entrée**) ouvre la fenêtre du QSO avec indicatif, fréquence, reports, nom et heures. Vérifiez et appuyez sur **Enregistrer** : le QSO va dans Log4OM (s'il est activé) et est toujours ajouté au fichier **Documents › CWKey › cwkey.adi**, que tout logiciel de log peut importer. En mode Contest, le QSO est enregistré tout seul avec la troisième Entrée.

![Log QSO](manual/fr/logqso.png)

### Log4OM

CWK parle avec Log4OM avec le même protocole UDP que **WSJT-X et JTDX**.

1. Dans Log4OM ouvrez **Settings › Program Configuration › Software Integration › Connections**.
2. Ajoutez (si elle n'y est pas déjà) une connexion **UDP inbound** de type **JT_MESSAGE** sur le port **2237**, activez-la et enregistrez.
3. Dans CWK › ⚙ › Log et mises à jour laissez **Envoi UDP** allumé, format « comme WSJT-X/JTDX », adresse `127.0.0.1`, port `2237`.

L'indicatif que vous tapez ou cliquez apparaît aussi dans Log4OM, qui recherche la station. Avec un autre logiciel de log, choisissez le format « texte ADIF simple » ou importez le fichier .adi.

### DX cluster sur la cascade

CWK affiche les indicatifs du **DX cluster** aussi sur la cascade et sur le panorama du skimmer, en bleu clair avec ◆ :

- **Avec Log4OM** : dans les réglages du cluster de Log4OM, activez le **Cluster server** interne et indiquez son port dans ⚙ › Skimmer et spots › DX cluster (par défaut 7373, adresse `127.0.0.1`).
- **Avec un cluster sur le réseau** : indiquez l'adresse et le port telnet du nœud ; l'identifiant est votre indicatif.

La touche **Cluster** sous la cascade allume et éteint les spots ; ils restent valables 20 minutes. Dans l'autre sens, CWK est un petit cluster : Log4OM et d'autres programmes peuvent se connecter à `telnet://localhost:7300` et recevoir les stations du skimmer.

<div class="pb"></div>

# Partie 3 — Réglages et aide

## 17. Réglages (⚙)

La touche **⚙** ouvre les réglages, répartis en onglets. **Enregistrer** garde les modifications, **Annuler** les abandonne.

### Connexion

![⚙ › Connexion avec l'IC-705](manual/ic705/fr/ic705-impostazioni.png)

| Réglage | Ce qu'il fait | Par défaut |
|---|---|---|
| **Type de radio** | **Icom IC-705**, **Icom IC-905** ou **Icom IC-9700**. | Icom IC-705 |
| **Port USB** | **Automatique** : CWK essaie les ports COM et utilise celui où la radio répond. Ne choisissez le port COM à la main que si l'automatique ne le trouve pas (dans le Gestionnaire de périphériques c'est « IC-705 Serial Port A (CI-V) », ou « IC-905 / IC-9700 Serial Port A (CI-V) »). | Automatique |
| **Connexion** | **Câble USB** ou **Réseau (Wi-Fi / LAN)** avec adresse IP, utilisateur et mot de passe (chapitre 6). | Câble USB |
| **Décalage XVTR 1,2 … 241 GHz** | Une ligne par bande : la case à cocher (la bande apparaît à côté de XVTR), le décalage de votre transverter en MHz (libre, décimales comprises) et la FI, 2m ou 70cm (chapitre 7). | Décalages courants avec FI 2m |
| **Carte son** | **Automatique** : le « USB Audio CODEC » de la radio. N'en choisissez une autre que si l'automatique prend la mauvaise (par exemple avec deux radios Icom branchées). | Automatique |
| **Délai PTT → CW (ms)** | Avec l'IC-705, l'IC-905 et l'IC-9700 le délai se règle dans la radio (BK-IN Delay). | 30 |

### Station

| Réglage | Ce qu'il fait | Par défaut |
|---|---|---|
| **Langue** | Automatique, Italiano, English, Español, Français, Русский ou Deutsch. S'applique au prochain démarrage. | Automatique |
| **Mon indicatif** | Va dans les macros à la place de `{MYCALL}`, dans le log et dans l'identifiant du cluster. | — |
| **Mes zones (CQ, ITU)** | Reconnues toutes seules d'après l'indicatif. | d'après l'indicatif |
| **Mon nom** | Va dans les macros à la place de `{NAME}`. | — |
| **Report** | Va dans les macros à la place de `{RST}`. | 599 |

### Affichage

Intensité de la cascade, **luminosité** (☀), **zoom** de toute la fenêtre (aussi Ctrl + « + » / « − » / 0), police et taille du texte décodé, du skimmer et des touches de macro, **couleur du texte**, **couleur du fond**, **Grand texte** (une case pour ceux qui voient mal) et **couleurs d'après votre log** (nouveau vert, autre bande jaune, doublon gris). Les couleurs se voient tout de suite dans la fenêtre principale.

### Décodage

| Réglage | Ce qu'il fait | Par défaut |
|---|---|---|
| **Moteur** | Coché = **DeepCW** (réseau neuronal, environ 2 s de retard, beaucoup moins d'erreurs). Décoché = classique (répond tout de suite). | DeepCW |
| **Tonalité de la radio** | Utilise la tonalité CW de la radio. Laissez-le allumé. | allumé |
| **Accrochage automatique** | Le décodeur suit la station même à quelques dizaines de Hz. | allumé |
| **Centrage automatique (AFC)** | Déplace le VFO pour garder le signal sur la tonalité (aussi avec la touche AFC). | éteint |
| **Changement de fréquence** | Efface l'écran quand vous changez de fréquence ou de bande. | allumé |
| **Base d'indicatifs** | MASTER.SCP ou similaire ; vide = celle intégrée à CWK. Les indicatifs connus deviennent orange. | vide |

### Skimmer et spots

Avec l'IC-705, l'IC-905 et l'IC-9700 le skimmer utilise l'audio du filtre : **Largeur de bande**, **Spectre inversé** et les couleurs des spots sur le panorama de la radio **n'ont aucun effet** (la radio n'affiche pas de spots). Ceux-ci s'appliquent :

| Réglage | Ce qu'il fait | Par défaut |
|---|---|---|
| **Seuil de détection (dB)** | De combien un signal doit dépasser le bruit pour être décodé. | 5 |
| **Signaux avec DeepCW** | Combien de signaux décoder avec le réseau neuronal. | 48 |
| **Spots vers les logiciels de log** | Le petit DX cluster de CWK, un serveur Telnet sur localhost (port **7300**). | allumé |
| **Cluster** / **Adresse** / **Port** | Spots du DX cluster sur la cascade (Log4OM sur `127.0.0.1:7373` ou un nœud sur le réseau). | éteint |

### Contest

Numéro de série (`{NR}`), **Remettre à 001**, chiffres abrégés (0 → T, 9 → N) et les **macros de concours** F1–F8 et Maj + F1–F8 (chapitre 13).

### Log et mises à jour

| Réglage | Ce qu'il fait | Par défaut |
|---|---|---|
| **Envoi UDP** / **Format** / **Adresse** / **Port** | Envoie le QSO au logiciel de log (Log4OM, comme WSJT-X/JTDX) sur `127.0.0.1:2237`. | allumé |
| **Fichier ADIF** | Où chaque QSO est ajouté. Vide = Documents › CWKey › cwkey.adi. | vide |
| **Journal pour le développeur** | **Ouvrir le dossier du journal** et **Copier le rapport** (chapitre 20). | — |
| **Afficher de nouveau** | **Configuration initiale…** et la **fenêtre de contribution** | — |

## 18. Raccourcis et souris

| Touche ou geste | Ce qu'il fait |
|---|---|
| F1…F8 | macros de la première série (avec Contest : macros de concours) |
| Maj + F1…F8 | macros de la deuxième série |
| Entrée dans la ligne de texte | envoie le texte tapé |
| Entrée dans la case Indicatif (Contest allumé) | CQ, puis échange, puis TU et log |
| Échap | arrête l'émission |
| Ctrl + Entrée | Log QSO |
| Ctrl + Suppr | efface l'écran de décodage |
| Ctrl + « + » / « − » / 0 | agrandir / réduire / taille normale |
| Clic sur la cascade | la radio va sur ce signal |
| Molette sur la cascade | vitesse (Ctrl : intensité, Maj : blanc) |
| Clic sur la plaquette XIT | XIT allumé / éteint |
| Flèches ⌃ ⌄ ou molette sur XIT | ±10 Hz (Maj + molette : ±1 Hz) |
| Clic droit sur XIT | change le signe du split |
| Flèches ⌃ ⌄ ou molette sur WPM | ±1 WPM |
| Clic sur le panorama du skimmer | écouter sur le VFO A |
| Clic droit sur le panorama | émettre en split sur le VFO B |
| Molette sur le panorama | zoom |
| Clic sur la ligne Pile Up | émettre sur la fréquence « suivante » |
| Double-clic sur une ligne du skimmer | va sur cette station et ouvre Décodage |
| Clic sur un indicatif orange | le copie dans la case Indicatif |
| Double-clic sur un mot | le vérifie avec cty.dat et le copie si c'est un indicatif |
| Clic droit sur la ligne TX orange | efface l'historique d'émission |
| Molette ou clic sur ◐ | transparence du fond |

## 19. Problèmes fréquents

- **Point gris, « IC-705 introuvable »** : le **USB Driver** d'Icom est-il installé ? Le câble est-il un câble de **données** (pas seulement de charge) dans la prise **[micro USB]** ? La radio est-elle allumée ? Aucun autre programme (log, WSJT-X, RS-BA1…) ne doit garder le port COM ouvert. Essayez de choisir à la main le port COM « IC-705 Serial Port A (CI-V) » dans **⚙ › Connexion**.
- **IC-905 introuvable** : le câble **USB-C** va dans le **contrôleur** (RC-905), avec le **USB Driver** de l'IC-905 installé ; dans **⚙ › Connexion** il faut avoir choisi **Icom IC-905**.
- **IC-9700 introuvable** : câble dans la prise **[USB]** à l'arrière, **USB Driver** de l'IC-9700 installé, et **Icom IC-9700** choisi dans **⚙ › Connexion**.
- **Avec le transverter la fréquence est un peu fausse** : corrigez le décalage de cette bande dans **⚙ › Connexion** (décalage XVTR) (chapitre 7).
- **La radio est introuvable après avoir changé l'adresse CI-V** : CWK la cherche aussi avec d'autres adresses ; si cela ne suffit pas, remettez dans la radio **CI-V Address = A4h** (IC-705), **ACh** (IC-905) ou **A2h** (IC-9700).
- **Bonne fréquence mais pas de décodage** : dans la radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905 : **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. Dans Windows vérifiez **Paramètres › Confidentialité › Microphone › Autoriser les applications de bureau à accéder au microphone = Activé**. Dans **⚙ › Connexion › Carte son** essayez de choisir « USB Audio CODEC » à la main.
- **Le point est orange** : la radio n'est pas en CW. CWK la met en CW à la connexion ; si vous la changez à la main, remettez-la en CW.
- **Le panorama du skimmer est vide** : attendez quelques secondes après la connexion ; s'il reste vide, déconnectez et reconnectez avec **Déconnecter / Connecter**.
- **Le skimmer ne trouve pas des stations que j'entends plus loin** : c'est normal avec l'IC-705, l'IC-905 et l'IC-9700, il ne décode que dans le filtre (chapitre 1). Tournez le bouton pour les amener dans le filtre.
- **Les macros n'émettent pas** : vérifiez que la radio est en CW. Si le break-in est coupé, CWK active SEMI tout seul (il l'écrit en haut) ; si elle n'émet toujours pas, mettez **BK-IN** sur SEMI ou FULL à la main.
- **Le premier point est coupé à l'émission** : augmentez **BK-IN Delay** dans la radio.
- **Le texte décodé est plein de lettres au hasard** : la station est trop faible ou il y a du QRM ; resserrez le filtre de la radio, ou laissez **Trust** allumé dans le skimmer.

## 20. Signaler un problème et envoyer le journal

Le moyen le plus rapide de faire corriger un problème est d'envoyer au développeur le **fichier journal** de CWK, un fichier texte où CWK écrit tout ce qui se passe avec la radio.

| Système | Dossier | Fichier |
|---|---|---|
| Windows | `C:\Users\<nom>\Documents\CWKey` | **cwkey-log_…txt** |

À chaque démarrage CWK ouvre un nouveau journal, avec **indicatif, radio, date et heure** dans le nom, par exemple `cwkey-log_IZ0JNY_IC-705_2026-12-04_1325.txt` : celui qui le reçoit sait tout de suite de qui il est et de quand. CWK garde les **10 derniers** et efface les plus anciens.

Pas besoin de le chercher : dans **⚙ › Log et mises à jour** appuyez sur **Ouvrir le dossier du journal** ; le plus récent est celui avec la date et l'heure les plus récentes.

1. **Reproduisez le problème**, pour qu'il soit dans le journal.
2. Passez la souris sur le **point** et notez le message.
3. Dans ⚙ › Log et mises à jour appuyez sur **Copier le rapport** : version, système, radio et dernières lignes du journal vont dans le presse-papiers. Collez-les (Ctrl + V) dans un message.
4. **Fermez CWK** et joignez le **journal le plus récent** à une issue sur <https://github.com/IZ0JNY/CWKey/issues>, ou envoyez-le à IZ0JNY.
5. Indiquez la **radio** (IC-705, IC-905 ou IC-9700, avec sa version de firmware), le **système** (Windows 10, Windows 11), la **version de CWK** (dans ©) et **ce que vous avez fait** avant le problème.

### Journal détaillé

Dans **⚙ › Log et mises à jour** il y a la case **Journal détaillé**. Quand elle est cochée, le journal reçoit aussi chaque indicatif lu par le skimmer (fréquence, dB, WPM et texte), chaque spot envoyé sur le port Telnet, les programmes qui se connectent au port des spots et les changements d'état de la radio. Ce n'est que pour les tests : cochez-la quand le développeur vous le demande et décochez-la ensuite.

## 21. Soutenir CWK

CWK est né de la passion pour le CW. S'il vous est utile, une contribution aide Ivan IZ0JNY et Yasu JI0VIF à continuer à le développer.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribuer avec PayPal (le montant que vous voulez)</a></div>

Dans le programme, la même fenêtre s'ouvre depuis **©** (crédits) et depuis **⚙ › Log et mises à jour**.

En bas de la fenêtre de contribution et dans les crédits se trouve la liste des **Donateurs**, ceux qui ont déjà contribué : merci ! La liste est aussi dans la fenêtre de bienvenue et CWK la met à jour tout seul depuis GitHub à chaque démarrage.

Merci ! 73 de IZ0JNY.


---

CWK est fourni sans garantie. Développé par Ivan IZ0JNY, Yasu JI0VIF et Daniel DA6NEL, avec IC8TEM (parties de IP-TRX-CTRL). DeepCW est de e04 (licence MIT, <https://github.com/e04/web-deep-cw-decoder>). La liaison réseau suit le protocole Icom documenté par wfview (W6EL et M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat est de AD1C (<https://www.country-files.com>). Les captures d'écran de CWK for IC-705 / IC-905 / IC-9700 sont faites avec une radio simulée ; certains extraits viennent des autres versions de CWK et peuvent différer légèrement. Pour les questions et les problèmes, contactez-nous : <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · groupe Telegram <https://t.me/CWKeySupport>
