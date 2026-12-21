# CWK PRO 1.4 — Manuel d'utilisation

**La famille CWK PRO : CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) et CWK for Flex (FlexRadio). Décodeur, skimmer et manipulateur CW avec le moteur renforcé.**

Version 1.4 · Développé par Ivan IZ0JNY et Yasu JI0VIF, avec IC8TEM · Décodage DeepCW par e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 en mode Skimmer](manual/pro/fr/pro-skimmer.png)

<div class="toc" markdown="1">

**Sommaire**

**Partie 1 — Pour commencer**

1\. La famille CWK PRO : un programme pour chaque radio  
2\. Les nouveautés de la 1.4  
3\. Installation  
4\. Premier démarrage : bienvenue, langue, contribution  

**Partie 2 — Connecter la radio**

5\. CWK for EESDR : connecter un SunSDR avec ExpertSDR3 (TCI)  
6\. CWK for EESDR : connecter un SunSDR MB1 (TCI + CAT pour l'amplificateur SPE)  
7\. CWK for ICOM : connecter un IC-7610 ou un IC-7760 (USB)  
8\. CWK for ICOM : connecter un IC-7300 (USB)  
9\. CWK for Flex : connecter une FlexRadio (SmartSDR)  
10\. La fenêtre de CWK en un coup d'œil  

**Partie 3 — Les modes de fonctionnement**

11\. Mode Décodage : écouter et décoder une station  
12\. Mode Skimmer : toute la bande d'un coup d'œil  
13\. Mode Pile Up : contacter un DX en split  
14\. Mode Contest : Entrée, macros de concours et numéros de série  
15\. DX Alert : être averti quand un DX apparaît  
16\. AUTO : QSO CW guidés (seulement CWK for EESDR)  
17\. Émettre et macros  
18\. Log QSO, Log4OM et DX cluster  

**Partie 4 — Les réglages radio par radio**

19\. CWK for EESDR : réglages pour SunSDR avec ExpertSDR3 (TCI)  
20\. CWK for EESDR : réglages pour SunSDR MB1  
21\. CWK for ICOM : réglages pour IC-7610 / IC-7760  
22\. CWK for Flex : réglages pour FlexRadio (SmartSDR)  

**Partie 5 — Divers**

23\. Fenêtre transparente, couleur de fond et zoom  
24\. Raccourcis et souris  
25\. Problèmes fréquents  
26\. Signaler un problème et envoyer le fichier journal  
27\. Soutenir CWK  
28\. Plusieurs copies de CWK sur le même PC  

</div>

<div class="pb"></div>

<div class="pb"></div>

# Partie 1 — Pour commencer

## 1. La famille CWK PRO : un programme pour chaque radio

Depuis la 1.4, CWK n'est plus un seul programme pour toutes les radios. C'est une **famille de trois programmes**, un pour chaque marque de radio. Chacun ne montre que ce dont sa radio a besoin : il est plus simple à installer et à utiliser, et il exploite mieux ce que la radio sait faire.

Les trois ont le même cœur (**CWK Core**) : décodage DeepCW avec le **moteur renforcé**, skimmer, macros, Contest, Pile Up, DX Alert et log. Ce manuel les décrit ensemble. Quand quelque chose ne vaut que pour un programme, le titre du chapitre le dit.

| Programme | Radios | Fichier à télécharger | Dossier d'installation |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP avec ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (ou CWK-EESDR.zip) | C:\Program Files\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (ou CWK-ICOM.zip) | C:\Program Files\CWK ICOM |
| **CWK for Flex** | FlexRadio séries 6000 et 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (ou CWK-Flex.zip) | C:\Program Files\CWK Flex |

Téléchargez **seulement le programme de votre radio**. Si vous avez des radios de marques différentes, vous pouvez en installer plusieurs : chacun a son dossier et ne gêne pas les autres.

> **Yaesu FTDX10 et Thetis (Hermes Lite 2, ANAN, Red Pitaya)** : pour l'instant il n'y a pas de programme CWK PRO pour ces radios. Continuez à utiliser **CWKey 1.2**, qui fonctionne comme avant.

### Ce qui reste comme dans CWKey 1.2

- Les **réglages**, les **macros** et le **log des QSO** (cwkey.adi) sont ceux de CWKey 1.2 : si vous venez de la 1.2 vous retrouvez tout, sans rien refaire.
- Les enregistrements, le log et la base des indicatifs restent dans **Documents › CWKey**.
- Décodage, Skimmer, Pile Up, Contest, DX Alert et les macros fonctionnent de la même façon.

### Les versions

Le numéro de version se voit dans le **titre de la fenêtre**, par exemple « CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF ». Les noms des fichiers, eux, sont **toujours les mêmes** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe) : la nouvelle version s'installe par-dessus l'ancienne.

## 2. Les nouveautés de la 1.4

### Le moteur renforcé (les trois programmes)

Le nouveau moteur de décodage de CWK Core est **toujours actif** : il n'y a rien à activer. Il travaille après DeepCW et aide surtout avec les **signaux faibles** :

1. **Il lit l'indicatif entier**, pas lettre par lettre. Quand une lettre est incertaine, il choisit la lecture qui a du sens : un vrai indicatif de la base SCP (MASTER.SCP, déjà dans le programme), CQ, 5NN.
2. **Il additionne les répétitions** : une station donne son indicatif 2 ou 3 fois. Le moteur met les répétitions ensemble au lieu de les juger une par une.
3. **Il nettoie les parasites impulsionnels (QRN)** avant DeepCW.
4. Le skimmer montre aussi les stations que **seul DeepCW** arrive à lire.

La ligne au-dessus de la liste du skimmer rappelle entre parenthèses que le moteur est actif. Dans les essais avec la radio simulée, avec des signaux 3 dB au-dessus du bruit, le moteur renforcé a lu 39 stations sur 40, l'ancien moteur aucune. Le moteur utilise environ un quart de CPU en plus.

### Trust : seulement les lignes bien décodées (les trois)

À côté des filtres du skimmer il y a le bouton **Trust**, actif par défaut. Il ne montre que les lignes bien décodées : un indicatif fiable ou un texte lisible. Les lignes de bruit et de lettres éparses disparaissent. Désactivez-le pour tout voir (chapitre 12).

### Les cadres à droite (les trois)

- **CONTEST · CQ WW CW** : avec Contest actif, le nombre de QSO, les multiplicateurs, le rythme à l'heure et les points apparaissent à droite (chapitre 14).
- **DX ALERT** : le DX que vous attendez, en grand et clignotant quand il apparaît ; un clic et la radio va sur lui (chapitre 15).
- **599 · NEXT** : en Pile Up, la prochaine station à qui passer le report.

Avec Contest actif, les indicatifs prennent les couleurs des multiplicateurs : **vert** nouveau pays, **jaune** seulement nouvelle zone CQ, **blanc** pas de multiplicateur, **gris** doublon, **orange** le DX.

### AUTO (seulement CWK for EESDR)

Le bouton **AUTO** fait les QSO CW pas à pas comme WSJT-X : il appelle CQ ou répond, passe le report, reçoit celui de l'autre, salue et met le QSO dans le log. Votre indicatif devient **rouge** quand quelqu'un le transmet. Tout est au chapitre 16.

### CWK for ICOM : la barre de commandes de Yasu JI0VIF

CWK for ICOM a sa propre barre : bandes de 160 à 6 m en un clic, largeur du skimmer, Dual Watch, skimmer sur le récepteur SUB de l'IC-7760 et SPLIT à +1 kHz. Tout est au chapitre 7.

### Comment DeepCW décode

![Comment fonctionne DeepCW](manual/fr/ill-deepcw.png)

DeepCW (de e04) ne mesure pas la durée des points et des traits comme les décodeurs classiques : il transforme l'audio en image (spectrogramme) et un réseau neuronal la « lit ». C'est pourquoi il se trompe beaucoup moins avec le bruit, le QSB, la manipulation manuelle irrégulière et les stations voisines. Le prix est un retard d'environ **2 secondes** : les dernières lettres apparaissent d'abord en gris et deviennent blanches quand elles sont sûres. Si vous préférez une réponse immédiate, passez au moteur **classique** dans ⚙ › Décodage.

## 3. Installation

CWK PRO fonctionne sous **Windows 10 et 11, 64 bits**.

### Avec l'installateur (conseillé)

1. Téléchargez le fichier de votre programme : **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** ou **CWK-Flex-Setup.exe** (chapitre 1).
2. Double-cliquez sur le fichier. Si Windows affiche « Windows a protégé votre ordinateur », appuyez sur **Informations complémentaires › Exécuter quand même**.
3. Choisissez la langue de l'installation (italien, anglais ou roumain) et acceptez la licence.
4. Si vous voulez, cochez **Desktop icon**. Appuyez sur **Install**.
5. À la fin laissez **Start CWK for …** coché et appuyez sur **Finish**.

L'installateur met le programme **toujours dans le même dossier** (par exemple **C:\Program Files\CWK EESDR**) et crée l'icône dans le menu Démarrer. Pour mettre à jour, installez simplement la nouvelle version par-dessus l'ancienne : **réglages, macros et log restent**. Si le programme est ouvert, l'installateur le ferme tout seul.

Comme le dossier ne change jamais, vous pouvez faire démarrer CWK avec Windows : copiez l'icône du menu Démarrer dans le dossier **Démarrage** (touches **Windows + R**, tapez `shell:startup`, Entrée).

### Sans installer (zip)

1. Téléchargez **CWK-EESDR.zip**, **CWK-ICOM.zip** ou **CWK-Flex.zip**.
2. Ouvrez le zip et extrayez le fichier **.exe** dans un dossier de votre choix.
3. Double-cliquez sur le fichier .exe.

### Pilotes pour les radios Icom

CWK for ICOM a besoin des pilotes d'Icom : le **USB Driver** (port CI-V et audio) et, pour l'IC-7610 et l'IC-7760, le pilote IQ du paquet « USB I/Q Package for HDSDR ». Installez-les **avant** de brancher les câbles (chapitre 7). S'il manque le pilote IQ, CWK for ICOM le dit au démarrage avec un bouton qui ouvre la page d'Icom.

### Désinstaller

**Paramètres de Windows › Applications › CWK for … › Désinstaller**. Les réglages et le log restent sur le PC : si vous réinstallez, vous les retrouvez.

## 4. Premier démarrage : bienvenue, langue, contribution


### La fenêtre de bienvenue

![Fenêtre de bienvenue](manual/fr/v07-firstrun.png)

La première fois que vous ouvrez CWK, la fenêtre **Bienvenue dans CWK** apparaît. Elle ne demande que deux choses :

1. **Votre indicatif**. Pendant la saisie, votre pays et vos **zones CQ et ITU** apparaissent dessous, reconnus d'après le préfixe : vous n'avez pas à les taper.
2. **Votre radio**. Chaque programme ne montre que ses radios : CWK for EESDR **SunSDR avec ExpertSDR3 (TCI)** et **SunSDR MB1** ; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** et **Icom IC-7300 (USB)** ; CWK for Flex **FlexRadio (SmartSDR)**. Deux lignes dessous disent quoi faire sur la radio, et le champ nécessaire apparaît :
    - SunSDR et MB1 : le **port TCI** (par défaut **40001**, il doit être le même que dans ExpertSDR3) ;
    - MB1 : le port TCI comme ci-dessus ; en plus CWK active le port CAT pour l'amplificateur sur **COM1 à 4800 bauds** (port et vitesse se changent dans ⚙ › Connexion) ;
    - Flex : rien à taper, CWK trouve tout seul la radio sur le réseau (port 4992) ;
    - Icom : rien à taper, CWK trouve tout seul le port COM du câble USB (chapitre 7).
3. Cliquez sur **Commencer**.

En bas de la fenêtre vous trouvez les noms des **donateurs** qui soutiennent CWK.

Tout ce que vous choisissez ici peut être changé plus tard avec le bouton **⚙**. Pour revoir cette fenêtre : **⚙ › Log et mises à jour › Configuration initiale…**

### Langue

CWK parle **italien, anglais, espagnol, français, russe et allemand**. Dans **⚙ › Station › Langue** choisissez :

- **Automatique** : la langue du système si c'est l'une des six ; sinon celle choisie dans l'installateur (anglais s'il n'y en a pas).
- **Italiano**, **English**, **Español**, **Français**, **Русский** ou **Deutsch** : toujours cette langue.

La nouvelle langue s'applique **au prochain démarrage** de CWK.

### La fenêtre de contribution

![Fenêtre de contribution](manual/fr/v07-support.png)

Après un certain temps d'utilisation (plus de 5 utilisations du bouton Contest, ou un mois), la fenêtre de **contribution volontaire** apparaît une fois : si CWK vous plaît, vous pouvez envoyer une petite contribution avec le bouton **Contribuer avec PayPal (à votre gré)**, ou simplement la fermer. Avec **Ne plus afficher** elle ne revient plus. Elle ne bloque rien et tout le programme fonctionne dans tous les cas. On peut la rouvrir depuis **⚙ › Log et mises à jour › Fenêtre de contribution…** (chapitre 27).

<div class="pb"></div>

# Partie 2 — Connecter la radio

## 5. CWK for EESDR : connecter un SunSDR avec ExpertSDR3 (TCI)


![Connexions avec une SunSDR](manual/fr/ill-schema.png)

- **ExpertSDR3 ↔ CWK (TCI, port 40001)** : la seule liaison vraiment nécessaire. Elle transporte l'audio de réception, le flux IQ pour le skimmer, fréquence, mode et pitch. Dans l'autre sens CWK envoie la CW à émettre, le split (XIT) et les spots à dessiner sur le panorama.
- **CWK → Log4OM (UDP 2237)** : facultatif. L'indicatif que vous contactez et les QSO enregistrés.
- **Log4OM → CWK (telnet 7373)** : facultatif. Spots du DX cluster sur la cascade.
- **CWK → autres programmes (telnet localhost:7300)** : facultatif. CWK fait office de petit DX cluster avec les stations du skimmer.

### Étape 1 — Activer TCI dans ExpertSDR3

1. Dans ExpertSDR3 ouvrez **Options › TCI**.
2. Cochez **Enable**. Le port par défaut est **40001** : laissez-le, ou notez celui qui s'affiche.
3. Si CWK tourne sur un autre ordinateur, notez l'adresse IP du PC avec ExpertSDR3 (par exemple `192.168.1.20`).

### Étape 2 — Mettre la radio en CW

Choisissez le mode **CW** (CWU ou CWL) et un filtre CW normal. CWK lit tout seul fréquence, mode et **pitch** ; le pitch vient du centre du filtre de réception.

### Étape 3 — Choisir la radio dans CWK

Dans la fenêtre de bienvenue (ou dans **⚙ › Connexion**) choisissez **SunSDR avec ExpertSDR3 (TCI)**. Si ExpertSDR3 tourne sur le même PC laissez l'adresse à `127.0.0.1` ; sinon tapez l'IP de l'étape 1. Le port doit correspondre à ExpertSDR3. Cliquez sur **Enregistrer**.

### Étape 4 — Regarder le point

Le **point** en haut à gauche montre l'état de la connexion :

| Point | Signification | Que faire |
|---|---|---|
| **vert** | radio connectée et en CW | rien, tout va bien |
| **orange** | connectée, mais pas en CW (ou encore en attente) | mettez la radio en CW |
| **rouge** | vous émettez | — |
| **gris** | pas connectée | vérifiez TCI, adresse et port ; avec deux PC aussi le pare-feu |

Quand elle n'est pas connectée, une phrase à côté du point dit quoi vérifier. **Passez la souris dessus** pour l'aide complète.

### Étape 5 — Essayer de décoder et d'émettre

1. Calez une station CW et amenez-la sur la **ligne bleue** de la cascade (bouton d'ExpertSDR3, ou clic sur sa trace dans la cascade de CWK). Après quelques secondes le texte apparaît.
2. Réglez une faible puissance ou une charge fictive. Tapez `TEST` dans la ligne du bas et appuyez sur **Entrée** : la radio émet et le texte défile en orange. **Échap** ou **Stop** arrêtent tout de suite.
3. Si l'amplificateur ou le relais d'antenne commutent trop tard, augmentez **Délai PTT → CW** dans ⚙ › Connexion (par défaut 30 ms).

## 6. CWK for EESDR : connecter un SunSDR MB1 (TCI + CAT pour l'amplificateur SPE)


La **MB1** se connecte à CWK exactement comme les autres SunSDR, par le **TCI** d'ExpertSDR3 (chapitre 5, étapes 1–5). En plus CWK a un **port CAT** qui émule une radio **Kenwood** sur un port **COM** série à l'arrière de la MB1. Il sert aux appareils qui lisent fréquence et mode par un câble série, surtout les **amplificateurs** comme le **SPE Expert 1K ou 1.5K**, qui changent ainsi de bande tout seuls quand vous changez de bande dans ExpertSDR3. La fréquence arrive d'ExpertSDR3 par TCI et CWK la transmet au port COM : aucun autre programme n'est nécessaire.

![Connexion avec la MB1](manual/fr/v07-set-mb1.png)

### Étape 1 — Le câble

Reliez un port COM à l'arrière de la MB1 à la prise **CAT** de l'amplificateur avec un **câble série**. Pour trouver le numéro du port sous Windows : clic droit sur **Démarrer › Gestionnaire de périphériques › Ports (COM et LPT)**.

### Étape 2 — Les paramètres dans CWK

1. Ouvrez **⚙ › Connexion** et dans **Type de radio** choisissez **SunSDR MB1**.
2. Sous la connexion TCI apparaît la section **CAT Kenwood sur port COM (amplificateur, MB1 seulement)** :

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Port CAT** | cochez **activé (émule une radio Kenwood)** pour ouvrir le port | activé si vous avez choisi la MB1 dans la bienvenue |
| **Port COM** | le port du câble : COM1…COM4 et les autres trouvés sur le PC | COM1 |
| **Vitesse (bauds)** | de 1200 à 115200 ; toujours 8 bits, sans parité, 1 bit de stop (8N1), sans contrôle de flux | 4800 |
| **Radio émulée** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) ou TS-590SG (ID023) : choisissez celle qu'attend l'appareil | TS-2000 |
| **Envoi automatique** | envoie la fréquence d'émission (commande `IF;` ; avec split ou XIT celle du VFO B) en continu : toutes les demi-secondes et aussitôt à chaque changement de fréquence, de mode ou de bande, pour les appareils qui écoutent sans demander | activé |

3. Cliquez sur **Enregistrer** : le port s'ouvre tout de suite.

### Étape 3 — L'amplificateur

Dans le menu de l'amplificateur, pour le port CAT que vous avez branché, choisissez **KENWOOD** et la **même vitesse** que dans CWK (par exemple 4800). Puis changez de bande dans ExpertSDR3 : l'amplificateur doit suivre.

### Ce que comprend le port CAT

CWK répond aux commandes Kenwood les plus utilisées : **FA** et **FB** (fréquence VFO A et B), **IF** (état complet), **MD** (mode), **ID** (modèle), **TX**/**RX**, **FT**/**FR** (VFO d'émission et de réception), **AI** (information automatique), **KS** (vitesse CW), **KY** (texte CW), **SM** (S-mètre) et **PS** (alimentation).

### Si ça ne marche pas

- **L'amplificateur ne change pas de bande** : vérifiez que le port CAT est activé et que port COM et vitesse correspondent à l'amplificateur, réglé sur KENWOOD. Le point en haut doit être vert : sans TCI aucune fréquence n'arrive.
- **Le port ne s'ouvre pas** : un autre programme l'utilise : fermez-le, ou choisissez un autre COM.
- **Le numéro COM n'est pas dans la liste** : vérifiez dans le Gestionnaire de périphériques que Windows le voit ; un adaptateur USB-série apparaît avec son numéro une fois branché.
- **ExpertSDR3 montre SDR/PC/SPK grisés** (pas d'audio sur la MB1) : c'est un problème du pilote audio du PC, pas de CWK. Sur les cartes Realtek installez le pilote classique Realtek HD et désactivez l'audio Intel de l'écran (Intel Display Audio).

## 7. CWK for ICOM : connecter un IC-7610 ou un IC-7760 (USB)


CWK se connecte à l'**IC-7610** et à l'**IC-7760** avec **deux câbles USB**, sans câbles audio, cartes son virtuelles ni HDSDR :

- le **câble CI-V** transporte fréquence, mode, split, vitesse CW et pitch, et les **macros**, que la radio envoie avec son propre manipulateur ;
- le **câble IQ (USB 3.0)** transporte le signal IQ de la radio (1,92 MHz) : CWK en tire **l'audio du décodeur** et le **skimmer** à 48, 96 ou 192 kHz.

![Comment CWK se connecte à un Icom IC-7610 ou IC-7760](manual/fr/ill-schema-icom.png)

### Prises et câbles

| | IC-7610 | IC-7760 |
|---|---|---|
| **Câble CI-V** (fréquence, mode, macros) | prise **[USB 1]** à l'arrière, câble USB A-B | prise **[USB B]** à l'arrière du **contrôleur**, câble USB A-B |
| **Câble IQ** (décodage et skimmer) | prise **[USB 2]** à l'arrière, **câble USB 3.0** | prise **[USB]** à l'arrière du **module RF**, **câble USB 3.0** |
| **Port du PC pour l'IQ** | **USB 3.0** (en général bleu), sans hub | **USB 3.0**, sans hub |
| **Adresse CI-V d'usine** | 98h | B2h |
| **Pilotes Icom** | « USB Driver » + « IC-7610 USB I/Q Package for HDSDR » | « USB Driver » + « IC-7760 USB I/Q Package for HDSDR » |

Le câble IQ doit être **USB 3.0** et aller dans un **port USB 3.0** du PC : en USB 2.0 l'IQ à 1,92 MHz ne passe pas. Icom déconseille les **hubs USB** : utilisez un port du PC et un câble court.

### Étape 1 — Installer les pilotes Icom (avant de brancher les câbles)

1. Sur le site d'Icom (Support › Downloads, cherchez votre radio) téléchargez et installez **USB Driver** : il crée le port COM du CI-V.
2. Téléchargez et installez le **USB I/Q Package for HDSDR** de votre radio (**IC-7610** ou **IC-7760**) : il contient le pilote **FTDI D3XX** de la prise IQ. CWK **n'utilise pas HDSDR** : le paquet ne sert que pour le pilote. Si l'installateur demande HDSDR, installez-le d'abord (il est gratuit).
3. Branchez les câbles **seulement une fois l'installation terminée**, comme le demande Icom. Sur l'IC-7760 **éteignez le contrôleur** avant de brancher ou de débrancher le câble USB.
4. Dans le **Gestionnaire de périphériques**, sous **Ports (COM et LPT)**, le port COM de la radio apparaît (sur l'IC-7760 c'est « IC-7760 Serial Port A (CI-V) »).

### Étape 2 — Préparer la radio

1. **MENU › SET › Connectors › CI-V** :
    - **CI-V USB Baud Rate** (IC-7760 : **CI-V Baud Rate**) : **Auto** ;
    - **CI-V Address** : laissez celle d'usine (**98h** IC-7610, **B2h** IC-7760). Si vous l'avez changée, CWK la trouve quand même ;
    - **CI-V Transceive** : **ON** ;
    - **CI-V USB Echo Back** (IC-7760 : **CI-V USB (A) Echo Back**) : **OFF**.
2. Mettez la radio en **CW**.
3. Activez le **break-in** : bouton **BK-IN** sur **SEMI** ou **FULL**. Sans break-in la radio ne passe pas toute seule en émission avec les macros.
4. Le délai entre PTT et le premier élément et le pitch se règlent **dans la radio** (BK-IN Delay, CW Pitch) : CWK lit sur la radio le pitch et la vitesse du manipulateur.

### Étape 3 — Choisir la radio dans CWK

![⚙ › Connexion avec un Icom](manual/fr/v08-set-icom.png)

Dans la fenêtre de bienvenue, ou dans **⚙ › Connexion › Type de radio**, choisissez **Icom IC-7610 / IC-7760 (USB)** :

| Paramètre | À quoi il sert |
|---|---|
| **Port USB** | Laissez **Automatique (je le trouve)** : CWK essaie les ports COM et les vitesses et utilise celui où la radio répond. À l'adresse CI-V il reconnaît aussi le modèle (98h IC-7610, B2h IC-7760). Choisissez un port COM à la main seulement si vous voulez le fixer. |

Cliquez sur **Enregistrer**.

### Étape 4 — Vérifier et essayer

| Point | Avec un Icom | Que faire |
|---|---|---|
| **gris** | radio non trouvée sur les ports COM | câble CI-V dans la bonne prise ? « USB Driver » installé ? port utilisé par un autre programme ? |
| **orange** | connectée, mais la radio n'est pas en CW | mettez la radio en CW |
| **vert** | connectée et en CW | tout va bien |
| **rouge** | vous émettez | — |

Passez la souris sur la fréquence en haut : elle montre le modèle trouvé et le port, par exemple « IC-7610 via CI-V COM5 115200 ».

1. Calez une station CW : elle apparaît dans la cascade avec le texte dessous. **L'audio du décodeur vient du câble IQ** : sans le câble USB 3.0 CWK commande la radio et envoie les macros, mais ne décode pas.
2. Ouvrez le **Skimmer** : il se centre sur la **fréquence du récepteur Main** et couvre 48, 96 ou 192 kHz. Quand vous bougez le VFO le panorama **reste immobile** et les stations décodées restent dans la liste ; il ne se recentre que quand le VFO sort du panorama. Les derniers kHz des deux bords ne sont pas utilisés, parce que le signal réduit depuis 1,92 MHz y chute.
3. Essayez d'émettre avec une faible puissance : les macros partent avec le manipulateur de la radio. Si ça n'émet pas, vérifiez **BK-IN** (SEMI ou FULL) et le mode CW.
4. **Fermez HDSDR** s'il est ouvert : la prise IQ ne peut être utilisée que par **un seul programme à la fois**.

### Ce qui change avec un Icom

| Fonction | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Connexion | TCI, port 40001 | CI-V sur le port COM du câble USB, trouvé automatiquement |
| Audio du décodeur | flux audio TCI | tiré de l'**IQ** à la fréquence du VFO |
| Skimmer | flux IQ TCI | IQ à 1,92 MHz de la prise USB 3.0, réduit à 48/96/192 kHz |
| Émission | manipulateur d'ExpertSDR3 | **manipulateur de la radio** (texte CI-V, 30 caractères à la fois), avec BK-IN activé |
| Pitch et vitesse | d'ExpertSDR3 | lus sur la radio |
| XIT / split | VFO B = VFO A + décalage, SPLIT activé | le **SPLIT** de la radio ; la ligne rouge **B TX** est sur la fréquence d'émission que donne la radio |
| Délai PTT → CW | dans ⚙ de CWK | dans la radio (BK-IN Delay) |
| Prosignes liés | tous | tous (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) |
| Spots et 599 | sur le panorama d'ExpertSDR3 | dans CWK seulement (la radio n'accepte pas de spots) |

**IC-7760** : il utilise la même prise IQ et les mêmes commandes que l'IC-7610 (Icom « IC-7760 I/Q Output Reference Guide ») ; l'adresse CI-V (B2h) et les prises changent. CWK a été essayé sur de vrais IC-7610 et IC-7760.

### La barre de commandes de CWK for ICOM

![La barre de CWK for ICOM](manual/pro/fr/pro-icom.png)

En haut, CWK for ICOM a une barre faite exprès pour les radios Icom par Yasu JI0VIF :

- **RX BAND** : un bouton pour chaque bande de **160 à 6 m**. Un clic et la radio va sur cette bande, dans la portion CW.
- **RX SPAN** : la largeur de bande du skimmer, **48, 96 ou 192 kHz**.
- **TOOLS** : **DX Alert**, **Pile Up**, **Contest** et **599** (chapitres 13, 14 et 15).
- **SKIMMER** : les filtres **CQ only** et **New only**, le bouton **ON** qui active le skimmer, et **Trust** (chapitre 12).
- Sur la ligne du haut, radio connectée : la fréquence **RX / TX**, **SPLIT** et **DUAL-W**.

### SPLIT à +1 kHz

Appuyez sur **SPLIT** : la radio passe en split et la fréquence d'émission devient la fréquence de réception **plus 1 kHz**. Vous pouvez ensuite la déplacer avec les flèches comme d'habitude. Appuyez de nouveau sur **SPLIT** pour revenir en simplex.

### Dual Watch et skimmer sur le récepteur SUB (IC-7760)

- **DUAL-W** active et désactive le **Dual Watch** de la radio (MAIN et SUB ensemble).
- Sur l'**IC-7760**, avec Dual Watch actif et sans split, le bouton **IQ: MAIN / IQ: SUB** choisit le récepteur sur lequel travaille le skimmer. Avec **IQ: SUB** le skimmer regarde la bande du récepteur SUB, que vous pouvez accorder de son côté, pendant que vous écoutez et émettez sur le MAIN.
- Si vous activez le split ou désactivez le Dual Watch, le skimmer revient tout seul sur le MAIN.

À la connexion, CWK for ICOM met le MAIN et le SUB en **CW** et choisit le filtre **FIL3**.

## 8. CWK for ICOM : connecter un IC-7300 (USB)


Avec l'**IC-7300** un **seul câble USB** sur la prise **[USB]** à l'arrière de la radio suffit. Le **USB Driver** d'Icom crée le port COM du CI-V et la carte son **USB Audio CODEC**.

> L'IC-7300 n'a pas de sortie IQ : le décodage et le skimmer fonctionnent sur les stations **dans le filtre de la radio** (environ 3 kHz). Le panorama dans CWK est le **scope de la radio**, avec des boutons de largeur ±10, 25, 50 et 100 kHz.

### Pas à pas

1. Installez le **USB Driver** depuis le site d'Icom (Support › Downloads), branchez le câble et allumez la radio.
2. Dans la radio : **MENU › SET › Connectors › CI-V** : **CI-V USB Port** = *Unlink from [REMOTE]* et **CI-V USB Baud Rate** = *115200*. Dans **Connectors** : **ACC/USB Output Select** = *AF*.
3. Dans CWK ouvrez **⚙ › Connexion** et dans **Type de radio** choisissez **Icom IC-7300 (USB)**.
4. **Port USB** : laissez **Automatique** (CWK trouve tout seul le port où la radio répond).
5. **Carte son** : laissez **Automatique** (la «USB Audio CODEC» de la radio) ; n'en choisissez une que si l'automatique se trompe.
6. Appuyez sur **Enregistrer**. À la connexion, CWK met la radio en CW. Les macros sont émises par le keyer de la radio.

## 9. CWK for Flex : connecter une FlexRadio (SmartSDR)


CWK se connecte aux radios **FlexRadio séries 6000 et 8000** avec **SmartSDR v3 ou v4**, par le réseau, avec l'**API SmartSDR** (port 4992). Tout le reste de ce manuel vaut aussi pour la Flex ; voici la mise en route et les différences. Les procédures ont été essayées sur une **FLEX-8600** avec **SmartSDR v4.2**.

![Comment CWK se connecte à une FlexRadio](manual/fr/ill-schema-flex.png)

### Étape 1 — Préparer SmartSDR

1. Allumez la radio et ouvrez **SmartSDR** (ou utilisez le **Maestro**). Il doit rester ouvert : CWK travaille sur ses slices.
2. Mettez en **CW** la slice que vous voulez utiliser, en général celle qui a **TX** (étiquette TX rouge).
3. Activez le **break-in** (QSK ou semi break-in) dans le panneau CW : CWK émet avec le **CWX** de la radio, et sans break-in CWX n'émet pas.
4. Réglez votre **pitch CW** préféré dans SmartSDR : CWK le lit là.

Le programme **SmartSDR DAX** n'est pas nécessaire : CWK demande l'audio et l'IQ directement à la radio par le réseau. Si SmartSDR DAX est ouvert il peut occuper le **canal DAX 1** : fermez-le, ou choisissez le canal **2** dans ⚙.

### Étape 2 — Autoriser CWK dans le pare-feu Windows (obligatoire)

L'audio et l'IQ de la Flex arrivent en **UDP**. Avec le réseau Windows réglé sur **Public** le pare-feu les bloque : le point devient vert mais cascade et skimmer restent vides.

![Autoriser CWK dans le pare-feu Windows (simulée)](manual/fr/ill-firewall.png)

1. Trouvez **CWK-Flex.exe** : clic droit sur l'icône de CWK › **Ouvrir l'emplacement du fichier**.
2. Cliquez sur **Démarrer**, tapez **Autoriser une application via le Pare-feu Windows** et ouvrez-le.
3. Cliquez sur **Modifier les paramètres**.
4. Cliquez sur **Autoriser une autre application…** › **Parcourir…**, choisissez **CWK-Flex.exe** et cliquez sur **Ajouter**.
5. Dans la liste cochez **les deux** cases de **CWK** : **Privé** et **Public**.
6. Cliquez sur **OK** et **redémarrez CWK**.

Si Windows affiche de lui-même « Le Pare-feu Windows Defender a bloqué certaines fonctionnalités », cochez réseaux privés **et** publics et cliquez sur **Autoriser l'accès**.

### Étape 3 — Choisir la radio dans CWK

![Connexion avec une FlexRadio](manual/fr/v07-set-flex.png)

Ouvrez **⚙ › Connexion** et dans **Type de radio** choisissez **FlexRadio (SmartSDR)** :

| Paramètre | À quoi il sert |
|---|---|
| **Adresse de la radio** | Laissez-la **vide** : CWK trouve la radio sur le réseau local. Tapez l'IP seulement si la radio est sur un autre réseau ou n'est pas trouvée. |
| **Port** | **4992**, le port de l'API SmartSDR. Ne le changez pas. |
| **Slice** | **Automatique (slice TX)** suit la slice avec TX. Ou choisissez une slice fixe de A à H. |
| **Canal DAX** | Le canal pour l'audio. Le skimmer utilise DAX IQ avec le même numéro (1–4). Si le canal 1 est occupé, utilisez le **2**. Avec **deux opérateurs** sur la même radio chacun choisit **son** numéro (voir plus bas). |

Cliquez sur **Enregistrer**.

### Étape 4 — Regarder le point et essayer

| Point | Avec une Flex | Que faire |
|---|---|---|
| **gris** | radio non trouvée ou SmartSDR injoignable | SmartSDR ouvert ? adresse dans ⚙ ? pare-feu (étape 2) ? |
| **orange** | connectée, mais la slice n'est pas en CW | mettez la slice en CW |
| **vert** | connectée et slice en CW | tout va bien |
| **rouge** | vous émettez | — |

1. Calez une station CW : elle apparaît dans la cascade avec le texte dessous.
2. Ouvrez le **Skimmer** : il utilise **DAX IQ** et il est centré sur le **centre du panorama de SmartSDR**, pas sur la fréquence de la slice.
3. Essayez d'émettre avec une faible puissance : si ça n'émet pas, vérifiez le **break-in**, la slice avec le **TX rouge**, dans **Settings › Radio Setup › TX** que **TX Inhibit** est désactivé et que l'interlock (**TX REQ**) ne bloque pas, et que la puissance RF n'est pas à zéro. Le délai entre PTT et le premier élément se règle dans SmartSDR : **Settings › Radio Setup › TX › TX Delay**.

### Deux opérateurs sur la même radio (multi-opérateur)

Depuis la 0.8 deux opérateurs peuvent utiliser **la même Flex**, chacun avec son PC, son SmartSDR et son CWK (par exemple une station multi-opérateur avec deux postes, gauche et droit), sans qu'un CWK prenne l'IQ de l'autre.

1. Sur chaque PC ouvrez **SmartSDR** et connectez-le à la radio : chaque poste a son panadapter et sa slice.
2. Dans SmartSDR donnez à chaque panadapter un **DAX IQ différent** : par exemple **1** au poste gauche et **2** au droit.
3. Dans CWK, sur chaque PC, ouvrez **⚙ › Connexion** et réglez **Canal DAX** sur le **même numéro** que le DAX IQ de votre poste (gauche **1**, droit **2**). Laissez **Slice : Automatique**.
4. Cliquez sur **Enregistrer**.

Ce que fait CWK :

- il se rattache à la station SmartSDR **de son propre PC** (il la reconnaît au nom de l'ordinateur), pas à celle de l'autre opérateur ;
- avec **Slice : Automatique** il suit la slice du panadapter qui a déjà **votre** DAX IQ ;
- il **ne déplace jamais** un panadapter qu'un autre programme reçoit déjà : le skimmer de l'autre opérateur continue de décoder.

Si un CWK prend le mauvais canal, vérifiez que les deux numéros DAX dans ⚙ sont différents et correspondent à ceux des panadapters dans SmartSDR.

### Pile Up et split avec la Flex

Avec la Flex le split est une **vraie slice B d'émission** sur le même panadapter, comme quand vous appuyez sur **SPLIT** dans SmartSDR :

- **Pile Up activé** : CWK ouvre le **VFO B** (slice B, en CW, avec TX) **1 kHz au-dessus** de la slice A. Ensuite vous le déplacez en cliquant sur la ligne Pile Up ou par un clic droit sur le panorama (chapitre 13).
- **Pile Up désactivé** : CWK ferme la slice B et l'émission revient sur la slice A, sauf si le **XIT** est activé.
- **XIT** : utilise la même slice B, à quelques Hz de A. Si vous éteignez le XIT avec Pile Up activé, la slice B reste et revient 1 kHz plus haut.

Avec SunSDR et MB1 Pile Up fonctionne comme avant (VFO B et SPLIT d'ExpertSDR3 quand vous cliquez sur la ligne).

### Ce qui change avec une Flex

| Fonction | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Connexion | TCI, port 40001 | API SmartSDR, port 4992, radio trouvée automatiquement |
| Audio du décodeur | flux audio TCI | flux DAX par le réseau |
| Skimmer | flux IQ TCI | DAX IQ du panorama (48, 96 ou 192 kHz) |
| Émission | manipulateur d'ExpertSDR3 | **CWX** de la radio, avec break-in activé |
| Pitch | du filtre de réception | du pitch CW de SmartSDR |
| XIT / split | VFO B = VFO A + décalage, SPLIT activé | **slice B d'émission** sur le même panadapter |
| Pile Up activé | VFO B seulement quand vous cliquez sur la ligne | ouvre tout de suite la **slice B** 1 kHz plus haut |
| Deux opérateurs | — | chacun avec son DAX IQ |
| Délai PTT → CW | dans ⚙ de CWK | dans SmartSDR : TX Delay |
| Prosignes liés | tous (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) | seulement <code>&#124;AR&#124;</code> et <code>&#124;BT&#124;</code> |
| Spots et 599 | sur le panorama d'ExpertSDR3 | sur le panadapter de SmartSDR |
| Port CAT pour l'amplificateur | MB1 seulement | non |

## 10. La fenêtre de CWK en un coup d'œil


![La fenêtre avec des numéros](manual/fr/v07-ann-decode.png)

| N° | Bouton ou zone | À quoi il sert |
|---|---|---|
| 1 | **Déconnecter / Connecter** | Ferme ou rouvre la liaison avec la radio sans fermer CWK. Dessous, la **LED « Connecté »** (allumée en vert avec la radio connectée, grise sinon) et le **modèle de la radio** trouvé par CWK. |
| 2 | **Point, fréquence et mode** | État de la connexion (chapitre 5) et fréquence du VFO A. **SPLIT** apparaît avec le split activé, **TX** pendant l'émission. |
| 3 | **XIT** avec flèches **⌃ ⌄** | Petit split d'émission pour les pile-ups, jusqu'à ±50 Hz. Clic sur le badge : marche/arrêt. Flèches ou molette : ±10 Hz. Maj + molette : ±1 Hz. Clic droit : change le signe. Chapitre 12. |
| 4 | **WPM, rapport, S/B** | Vitesse de la station reçue, rapport trait/point et signal/bruit en dB. Sans signal il montre le pitch. |
| 5 | **Décodage / Skimmer / Macro** | Les trois onglets du programme. |
| 6 | **◐ 📌 © ⚙** | ◐ transparence du fond ; 📌 toujours au premier plan (bleu = activé) ; © crédits et mises à jour ; ⚙ paramètres. Quand une nouvelle version sort, le bouton vert **⬆** apparaît aussi. |
| 7 | **Cascade** | Le signal dans le temps, de gauche (passé) à droite (maintenant). Échelle à gauche en Hz audio. |
| 8 | **Ligne bleue (pitch)** | Là où écoute le décodeur. Cliquez sur une autre trace : la radio l'amène ici. |
| 9 | **Lettres sous les traits** | Chaque lettre sous les traits qui l'ont produite : blanche quand elle est sûre, grise pendant que DeepCW y travaille. |
| 10 | **Indicatifs à droite** | En vert ceux décodés, en bleu clair avec ◆ ceux du DX cluster. |
| 11 | **DX Alert · Pile Up · Contest** | Les boutons des trois modes (chapitres 13, 14, 15). Dans le skimmer ils sont à côté de 48/96/192 kHz. |
| 12 | **☀ (curseur)** | À quel point les signaux forts blanchissent dans la cascade. |
| 13 | **Cluster · AFC · ● Rec · ✕ Effacer** | Cluster : spots du cluster oui/non. AFC : centrage automatique du VFO. ● Rec : enregistre la dernière minute d'audio. ✕ Effacer (Ctrl + Suppr) : efface l'écran. |
| 14 | **Texte décodé** | Les indicatifs de la base sont **orange** : un clic les copie dans la case Indicatif. Double-clic sur un mot : vérification avec cty.dat. |
| 15 | **F1 … F8** | Les macros. En maintenant Maj elles montrent la deuxième banque. Avec Contest activé elles deviennent les macros de concours. |
| 16 | **Ligne de texte** | Tapez et appuyez sur **Entrée** pour émettre. |
| 17 | **Indicatif** | La station que vous contactez. À sa gauche il indique si elle est **déjà contactée** (« autre bande », « DOUBLON »), et la couleur dit la même chose. |
| 18 | **WPM** avec flèches **⌃ ⌄** | Votre vitesse d'émission : flèches ou molette, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Ctrl + Entrée) : enregistre le QSO. Stop (ou Échap) : arrête l'émission tout de suite. |

Le **bord gris** entre cascade et texte peut se tirer à la souris pour rendre la cascade plus haute ou plus basse.

<div class="pb"></div>

<div class="pb"></div>

# Partie 3 — Les modes de fonctionnement

## 11. Mode Décodage : écouter et décoder une station


C'est l'écran de tous les jours : vous écoutez une station, la lisez et répondez.

![Mode Décodage](manual/fr/v07-decode.png)

### Pas à pas

1. Cliquez sur l'onglet **Décodage** en haut.
2. **Amenez la station sur la ligne bleue** : tournez le bouton de la radio, ou **cliquez sur sa trace** dans la cascade. La radio bouge et met ce signal sur le pitch.
3. Après environ 2 secondes le texte apparaît sous la cascade et dans la zone de texte. Les lettres grises deviennent blanches quand DeepCW est sûr.
4. En haut vous lisez la **vitesse** de la station (WPM), le rapport trait/point et le signal/bruit.
5. L'**indicatif** de la station est orange quand il est dans la base : **un clic** et il passe dans la case Indicatif en bas.
6. Répondez avec les macros (chapitre 17) et enregistrez avec **Log QSO** (chapitre 18).

### La cascade

![La cascade expliquée](manual/fr/ill-cascata.png)

La cascade est **horizontale** : le temps va de gauche à droite et la fréquence audio est verticale. Ainsi les lettres sont juste sous les points et les traits qui les ont produites. Depuis la 0.7 le fond est plus propre et les signaux plus nets ; c'est seulement graphique et ça ne change pas le décodage.

| Ce que vous faites | Ce qui se passe |
|---|---|
| **Clic sur une trace** | la radio va sur ce signal et l'amène sur la ligne bleue |
| **Molette** | vitesse de défilement (en haut à droite : combien de secondes elle couvre) |
| **Ctrl + molette** | intensité |
| **Maj + molette** | à quel point les signaux forts blanchissent (comme le curseur ☀) |
| **Tirer le bord gris du bas** | cascade plus haute ou plus basse |

### L'indicatif : trois façons de l'obtenir

La case **Indicatif** en bas est le cœur du QSO : les macros l'utilisent pour `{CALL}`, Log QSO l'enregistre et Log4OM le reçoit tout de suite.

1. **Un clic sur un indicatif orange** dans le texte : cet indicatif, et seulement lui, va dans la case.

![Un clic sur un indicatif orange](manual/fr/scp-click.png)

2. **Double-clic sur n'importe quel mot** : CWK le vérifie avec **cty.dat**. Si c'est un indicatif valable il va dans la case et le pays apparaît en haut avec ✓ ; sinon (par exemple « CQ », « TEST », « 5NN ») un avis rouge dit pourquoi.

![Indicatif valable](manual/fr/dclick-ok.png)

3. **À la main** : tapez-le dans la case. Le texte est centré et en gras.

À côté de la case CWK vous dit si la station est **déjà dans votre journal** (fichier cwkey.adi) : rien si elle est nouvelle, « **autre bande** » si vous l'avez contactée sur une autre bande, « **DOUBLON** » si vous l'avez déjà contactée sur cette bande. La couleur de l'indicatif change aussi (par défaut vert nouveau, jaune autre bande, gris doublon ; à changer dans ⚙ › Affichage).

### XIT : le petit split pour les pile-ups

![XIT désactivé (en haut) et activé (en bas)](manual/fr/v07-xit.png)

1. **Cliquez sur le badge XIT** : il s'active (bleu) et la radio passe en **SPLIT**. Un autre clic le désactive (gris). Le badge reste toujours au même endroit.
2. **Flèche ⌃** ou **molette vers le haut** sur le badge : +10 Hz. **Flèche ⌄** ou **molette vers le bas** : −10 Hz. La molette marche sur tout le badge, sans cliquer.
3. **Maj + molette** : ±1 Hz, pour le réglage fin.
4. **Clic droit** sur le badge : change le signe (+20 ↔ −20).
5. Le maximum est ±50 Hz.

Avec une SunSDR ou une MB1 le XIT est un **vrai split** : CWK met le **VFO B** à quelques Hz du VFO A et active le SPLIT d'ExpertSDR3. Vous écoutez sur A, votre appel part sur B, et quand vous tournez le bouton B suit A. Avec une **Flex** CWK utilise le **XIT de la slice**.

### Les autres boutons de la ligne sous la cascade

- **Cluster** : montre ou cache les indicatifs du DX cluster (bleu clair avec ◆).
- **AFC** : centrage automatique. Activé, CWK bouge le VFO pour garder le signal sur le pitch. Désactivé par défaut : le décodeur suit la station tout seul.
- **● Rec** : enregistre la **dernière minute d'audio** dans un fichier WAV dans Documents › CWK. Utile pour envoyer au développeur un signal qui se décode mal.
- **✕ Effacer** (Ctrl + Suppr) : efface le texte et les lettres sous la cascade.

### Changement de fréquence

Quand vous tournez le bouton ou changez de bande (au moins 300 Hz, une fois le bouton arrêté) l'écran s'efface tout seul. Si vous allez sur un signal que le skimmer suivait déjà, l'écran commence avec le texte que le skimmer avait décodé. Les clics sur la cascade n'effacent pas. On peut le désactiver dans ⚙ › Décodage › Changement de fréquence.

## 12. Mode Skimmer : toute la bande d'un coup d'œil


Le skimmer décode **tous** les signaux CW de la bande reçue pendant que vous continuez à travailler. Il utilise le flux IQ de la radio (48, 96 ou 192 kHz).

![Skimmer avec des numéros](manual/fr/v07-ann-skimmer.png)

| N° | Bouton ou zone | À quoi il sert |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Largeur de la bande que surveille le skimmer. Un clic et il repart avec la nouvelle largeur. Plus de bande = plus de CPU. |
| 2 | **DX Alert** | Le DX que vous attendez (chapitre 15). Jaune avec l'indicatif ; clignote quand il est décodé. |
| 3 | **Pile Up** | Mode Pile Up, rouge quand il est activé (chapitre 13). |
| 4 | **Contest** | Mode Contest, bleu quand il est activé (chapitre 14). |
| 5 | **Ligne d'état** | Combien de stations trouvées, la largeur et combien de signaux sont décodés avec DeepCW. |
| 6 | **CQ only · New only** | CQ only : seulement les stations qui appellent CQ ou TEST. New only : seulement les indicatifs jamais contactés ou contactés sur une autre bande (pas de doublons). |
| 7 | **Skimmer ON** | Active et désactive le skimmer. Il reste actif aussi en Décodage et Macro. |
| 8 | **Panorama de la bande** | Spectre avec fréquences et signaux. Clic : écoute sur le VFO A. Clic droit : émission en split sur le VFO B. Molette : zoom. |
| 9 | **Flèches rouge (1) et orange (2)** | Dernier et avant-dernier « 599/5NN » décodés (avec Pile Up activé). |
| 10 | **Flèche bleu clair vide « suivant ? »** | Où le DX écoutera probablement la prochaine fois. |
| 11 | **Ligne Pile Up** | Avec Pile Up activé : DX, avant-dernier, dernier, direction et suivant (chapitre 13). |
| 12 | **Fréquence** | Fréquence de chaque signal. |
| 13 | **Indicatif** | L'indicatif reconnu, coloré selon votre journal (vert nouveau, jaune autre bande, gris doublon). |
| 14 | **Pays** | Le préfixe du pays ; passez la souris pour le nom. |
| 15 | **CQ** | Étiquette bleu clair quand la station appelle CQ ou TEST. |
| 16 | **WPM** | Vitesse de cette station. |
| 17 | **Texte** | Ce que la station envoie, mis à jour en continu. |
| 18 | **F1 … F8** | Les macros, aussi depuis le skimmer (ici celles de concours, parce que Contest est activé). |

### Pas à pas

1. Cliquez sur l'onglet **Skimmer**. Le skimmer s'active tout seul et après quelques secondes les lignes apparaissent.
2. Choisissez la largeur avec **48 / 96 / 192 kHz**. Avec une SunSDR il est centré sur la fréquence de la radio ; avec une Flex sur le centre du panorama de SmartSDR.
3. Si vous voulez moins de lignes, activez **CQ only** (seulement les stations qui appellent) et/ou **New only** (seulement les stations nouvelles pour vous).
4. **Double-clic sur une ligne** : la radio va sur cette station et CWK passe en Décodage, avec en haut le texte que le skimmer avait déjà lu.

![Du skimmer au Décodage](manual/fr/from-skimmer.png)

5. Le skimmer continue de travailler en arrière-plan quand vous revenez en Décodage. Pour l'arrêter cliquez sur **Skimmer ON**.

### Lignes cachées : bruit et balises

Le skimmer **n'affiche pas** les lignes qui sont presque sûrement du bruit : lettres isolées dispersées, seulement des éléments très courts (E, I, T, S…), le même morceau répété sans fin (une porteuse : « ESIESIESI ») et, depuis la 0.7, aussi **le même bloc répété à l'identique sans aucun indicatif dedans**. C'est ce que font les **balises automatiques** : elles répètent toujours le même message, et avec les balises FSK l'autre tonalité sort en lettres au hasard, mais toujours les mêmes. Un vrai CQ, qui contient l'indicatif, reste.

### Le panorama de la bande

Le panorama a un fond dégradé, une trace avec une légère lueur et une grille sur les graduations. **Molette** sur le panorama : zoom avant et arrière (le point sous la souris reste en place). **Clic** : la radio écoute là (VFO A). **Clic droit** : vous émettez là en split (VFO B ; avec une Flex dans le XIT de la slice, jusqu'à ±99 kHz).

### Spots sur le panorama d'ExpertSDR3 ou de SmartSDR

![Spots de CWK sur ExpertSDR3 (simulée)](manual/fr/ill-panorama.png)

CWK peut dessiner ses résultats **directement sur le panorama de la radio** :

- les **indicatifs décodés** par le skimmer comme spots (verts par défaut) ;
- le **dernier 599** comme « 599-CALL » (rouge par défaut) et l'**avant-dernier** (orange).

Un clic sur le spot dans ExpertSDR3 ou SmartSDR amène la radio sur cette station. Où les afficher et les couleurs se choisissent dans ⚙ › Skimmer et spots (chapitres 19–21).

### Trust : seulement les lignes bien décodées

Le bouton **Trust**, à droite au-dessus de la liste, est **actif par défaut**. Avec Trust, le skimmer ne montre que les lignes bien décodées : celles avec un indicatif fiable (lu par le moteur renforcé ou trouvé dans la base) ou avec un texte lisible selon la confiance de DeepCW et des mots qui ont du sens. Les lignes de bruit, avec « * » ou avec des lettres éparses, n'apparaissent pas.

Désactivez **Trust** quand vous voulez voir tout ce que le skimmer entend, même les stations les plus faibles et les plus incertaines.

## 13. Mode Pile Up : contacter un DX en split


Dans les pile-ups le DX émet sur une fréquence et écoute ceux qui l'appellent un peu plus haut (« UP »), chaque fois sur une fréquence différente. CWK aide de deux façons : avec le **XIT** pour un split serré (quelques Hz, chapitre 11) et avec le mode **Pile Up** pour un split large.

![Mode Pile Up dans le skimmer](manual/fr/v07-skimmer-pileup.png)

### Comment ça marche

Le skimmer décode aussi ceux qui appellent. La station qui envoie « 599 » ou « 5NN » est celle que le DX **vient de contacter** : c'est donc là que le DX écoutait. Avec les deux dernières fréquences CWK calcule où va le DX.

Depuis la 0.7 Pile Up ne s'active **qu'à la main** : CWK travaille pour vous quand vous le demandez, sans fausses alertes.

### Pas à pas

1. Calez le DX et ouvrez l'onglet **Skimmer**. Choisissez une largeur qui couvre aussi le split (48 kHz suffit presque toujours).
2. Cliquez sur **Pile Up** : il devient **rouge** et reste activé jusqu'à ce que vous cliquiez de nouveau.
3. Sous le panorama apparaît **une seule ligne**, par exemple :
    `PILE UP · avant-dernier 7027.40 · dernier 7028.50 · ↑ MONTE +1.10 kHz · suivant ≈ 7029.60`
    - **avant-dernier** et **dernier** : les fréquences des deux derniers 599 ;
    - **↑ MONTE** ou **↓ DESCEND** avec le décalage : dans quel sens va le DX et de combien ;
    - **suivant ≈** : où il écoutera probablement la prochaine fois.
    Tant qu'il n'a entendu aucun 599 la ligne dit « écoute : aucun 599 décodé pour l'instant ». Si vous mettez le DX dans **DX Alert**, son indicatif et sa fréquence apparaissent aussi au début de la ligne.
4. Sur le panorama : la **flèche rouge (1)** est le dernier 599, l'**orange (2)** l'avant-dernier, la **flèche bleu clair vide « suivant ? »** le prochain probable. Le bouton **599**, à côté de Contest, active ou désactive cette fonction : désactivé, pas de flèches, pas de spots 599 sur la radio et pas d'analyse des 599.
5. **Cliquez sur la ligne Pile Up** : votre émission (VFO B, split) va sur la fréquence « suivant ». Ou **clic droit sur le panorama** là où vous préférez.
6. Appelez avec **F2** (votre indicatif) et regardez le décodeur : si le DX vous répond vous voyez votre indicatif dans le texte.
7. À la fin du pile-up cliquez de nouveau sur **Pile Up** pour le désactiver, et coupez le split.

**Avec une Flex** activer Pile Up ouvre tout de suite le **VFO B** dans SmartSDR (une slice d'émission 1 kHz plus haut), et le désactiver ferme la slice B tout seul (chapitre 9). **Avec un Icom** le split utilise le VFO non sélectionné et le SPLIT de la radio, comme avec la SunSDR.

### Bouton SPLIT et ligne TX

À côté de **XIT** se trouve le bouton **SPLIT**. Il s'allume quand le split est actif dans la radio, même si vous l'avez activé depuis la radio.

- **Appuyez pour activer le split** : l'émission (VFO B) reste là où vous l'avez placée avec le clic droit sur le skimmer, si elle est à moins de 20 kHz ; sinon elle va **1 kHz au-dessus** de la réception.
- **Appuyez de nouveau pour couper le split** : le XIT se coupe aussi.
- Split activé, une **ligne rouge** sous la fréquence indique la fréquence d'émission et l'écart, par exemple `TX 14027.50 · UP 2.50` (`DOWN` si vous émettez en dessous).
- Clic gauche sur le skimmer ou la cascade : réception. Clic droit : émission.

![Bouton SPLIT allumé et ligne TX](manual/it/v12-split.png)

![Comment lire les flèches 599](manual/fr/ill-pileup.png)

CWK reconnaît aussi les comportements les plus courants du DX : **fixe**, **qui monte**, **qui descend**, **aller-retour** (comme dans cet exemple).

![Le DX fait des allers-retours](manual/fr/v07-599-pattern.png)

## 14. Mode Contest : Entrée, macros de concours et numéros de série


En concours la vitesse compte. Avec le bouton **Contest** activé, la touche **Entrée** dans la case de l'indicatif fait presque tout.

![Mode Contest](manual/fr/v07-decode-contest.png)

### Ce qui change avec Contest activé

- Le bouton **Contest** est bleu.
- **F1–F8** et **Maj + F1–F8** deviennent les **macros de concours**, que vous écrivez dans **⚙ › Contest** (chapitres 19–21). Les macros normales restent enregistrées et reviennent quand vous désactivez Contest.
- **Entrée** dans la case de l'indicatif envoie la bonne macro.
- `{NR}`, le **numéro de série**, est envoyé sur trois chiffres (001, 002…) et n'augmente **qu'après l'enregistrement**.
- Si vous voulez, **chiffres abrégés** : 0 → T et 9 → N (007 → TT7).

### Le déroulement avec Entrée

| Situation | Vous appuyez sur Entrée et CWK envoie | Macro de concours |
|---|---|---|
| Case de l'indicatif **vide** | le **CQ** | F1 (par défaut `CQ TEST {MYCALL} {MYCALL}`) |
| Vous avez tapé l'**indicatif** | l'**échange** | F2 (par défaut `{CALL} 5NN {NR}`) |
| On vous a répondu, Entrée encore | **TU**, le QSO **s'enregistre tout seul** et le numéro augmente | F3 (par défaut `TU {MYCALL}`) |

### Pas à pas pour un concours

1. Dans **⚙ › Contest** cliquez sur **Remettre à 001** pour repartir de 001, et choisissez d'utiliser ou non les **chiffres abrégés**.
2. Vérifiez les **macros de concours** (elles se modifient, chapitres 19–21). Cliquez sur **Enregistrer**.
3. Cliquez sur **Contest** sous la cascade : il devient bleu.
4. Cliquez dans la case **Indicatif** et appuyez sur **Entrée** : le CQ part.
5. Quand quelqu'un répond, tapez son indicatif. Pendant la saisie, une **suggestion** tirée de votre journal et de la base apparaît à côté de la case (en gris), et un avis rouge **DOUBLON** si vous l'avez déjà contacté sur cette bande.

![Indicatif à moitié tapé : la suggestion](manual/fr/v07-contest-partial.png)

![Station déjà contactée : DOUBLON](manual/fr/v07-contest-dupe.png)

6. Appuyez sur **Entrée** : l'échange part (`{CALL} 5NN 007`).
7. Quand il vous a passé son report, appuyez de nouveau sur **Entrée** : **TU** part, le QSO va au journal (Log4OM et cwkey.adi) et le numéro passe à 008. La case se vide, prête pour le suivant.
8. Pour les répétitions utilisez les touches : par exemple **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Maj + F1 NR** (`{NR} {NR}`).
9. À la fin du concours désactivez **Contest** : les macros normales reviennent.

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

Avec **Contest** actif, le cadre **CONTEST · CQ WW CW** apparaît à droite de la liste :

- **QSO** : les QSO faits depuis le début du contest ;
- **Mult.** : les multiplicateurs, c'est-à-dire pays plus zones CQ, comptés bande par bande ;
- **Rate** : les QSO de la dernière heure ;
- **Points** : points multipliés par les multiplicateurs.

Les comptes viennent du log (cwkey.adi). Le bouton **↺** commence un nouveau contest et remet le compte à zéro. Si vous activez Contest plus de 4 jours après la dernière fois, le compte repart tout seul.

Avec Contest actif, les indicatifs prennent les couleurs des multiplicateurs : **vert** nouveau pays, **jaune** seulement nouvelle zone CQ, **blanc** pas de multiplicateur, **gris** doublon.

## 15. DX Alert : être averti quand un DX apparaît


Vous attendez une DXpédition ou une station rare ? Tapez son indicatif dans **DX Alert** et CWK vous prévient dès qu'il la décode, **n'importe où sur le panorama du skimmer**.

![DX Alert : l'indicatif à chercher](manual/fr/v07-dxalert.png)

### Pas à pas

1. Cliquez sur **DX Alert** (sous la cascade, ou dans le skimmer à côté de 48/96/192 kHz).
2. Une petite fenêtre s'ouvre : tapez l'indicatif du DX (par exemple `9A44A`) et cliquez sur **OK**.
3. Le bouton devient **jaune** et affiche **DX Alert 9A44A**.
4. Vérifiez que le skimmer est activé (**Skimmer ON**) : c'est le skimmer qui cherche le DX sur la bande.
5. **Quand CWK décode le DX** pour la première fois, n'importe où sur le panorama :
    - le **bouton DX Alert clignote** en jaune ;
    - dans le skimmer son **indicatif clignote** en rouge et blanc dans la **colonne des indicatifs** (le texte décodé ne clignote pas).
6. **Double-clic sur sa ligne** : la radio va sur le DX et passe en Décodage.
7. Si vous activez aussi **Pile Up**, la ligne Pile Up montre le DX et sa fréquence, et les 599 du DX lui-même ne comptent pas comme appels.
8. Pour changer de DX cliquez de nouveau sur **DX Alert** et tapez un autre indicatif. Pour le désactiver, effacez l'indicatif et cliquez sur **OK** : le bouton redevient gris.

Le clignotement continue tant qu'on entend le DX ; s'il n'est pas décodé pendant deux minutes il s'arrête et le bouton reste jaune fixe.

![L'indicatif du DX clignote dans la colonne](manual/fr/v07-skimmer-pileup-b.png)

### Le cadre DX ALERT

Quand vous saisissez un DX dans **DX Alert**, le cadre **⚠ DX ALERT** avec l'indicatif en grand apparaît à droite. Quand le skimmer entend le DX, le cadre clignote ; **un clic** sur le cadre amène la radio sur sa fréquence.

## 16. AUTO : QSO CW guidés (seulement CWK for EESDR)

**AUTO** vous aide à faire des QSO CW comme WSJT-X le fait en FT8 : CWK émet, écoute, comprend la réponse et passe à l'étape suivante. C'est surtout pour ceux qui apprennent la CW. Le bouton **AUTO** est en haut, à côté de **Décodage**, et n'existe que dans **CWK for EESDR**.

Avant de commencer, saisissez votre indicatif dans **⚙ › Station**.

![AUTO pendant un QSO](manual/pro/fr/pro-auto.png)

> Le cadre **AUTO · QSO** n'existe pour l'instant qu'en italien et en anglais : avec l'interface en français il apparaît en anglais, comme sur l'image.

### Appeler CQ (F1)

1. Appuyez sur **AUTO** : il devient vert et le cadre **AUTO · QSO** avec les 5 étapes apparaît à droite du texte.
2. Appuyez sur **F1** : CWK émet votre macro F1 (par défaut **CQ CQ DE** et votre indicatif **K**) et se met à l'écoute.
3. Quand une station répond avec votre indicatif, CWK la trouve et l'écrit dans la case de l'indicatif. Il passe le report : « **INDICATIF DE VOTREINDICATIF UR 599 599 BK** ».
4. Il attend le report de l'autre, puis salue : « **TU 73 DE VOTREINDICATIF EE** ».
5. Le QSO va **tout seul dans le log**, comme avec **Log QSO**.

Si personne ne répond au CQ, AUTO le répète quelques fois puis s'arrête.

### Répondre à une station qui appelle CQ (double-clic)

1. Avec **AUTO** actif, **double-cliquez** sur l'indicatif d'une station qui appelle CQ (dans le texte ou dans le skimmer).
2. CWK l'appelle : « **INDICATIF DE VOTREINDICATIF VOTREINDICATIF K** ».
3. Quand elle répond avec le report, CWK passe le vôtre et salue : « **BK R TU UR 599 599 73 DE VOTREINDICATIF EE** ».
4. Le QSO va dans le log.

### Ce que vous voyez

- Les lignes émises par AUTO apparaissent en **bleu clair** avec « ▶ » devant.
- L'étape en cours est **verte** dans le cadre ; dessous, **What is happening** explique simplement ce que fait CWK et ce que veulent dire les abréviations (CQ, DE, K, UR, BK, 73).
- **Votre indicatif**, chaque fois que quelqu'un le transmet, apparaît en **rouge**.
- Si CWK n'est pas sûr de qui a répondu, il l'écrit (« maybe: … ») et attend : si c'est juste, double-cliquez sur l'indicatif et il continue.

### Arrêter AUTO

**Échap** ou **Stop** arrêtent tout de suite l'émission et désactivent AUTO. Une macro appuyée à la main (autre que F1) arrête aussi AUTO. Pour le désactiver, appuyez de nouveau sur **AUTO**.

> Les textes du QSO sont fixes (sauf le CQ, qui est votre macro F1). AUTO a été essayé avec la radio simulée : la première fois restez près de la radio et gardez la main sur **Échap**.

## 17. Émettre et macros


En bas il y a les touches **F1–F8**, la ligne de texte, la case **Indicatif**, la vitesse **WPM**, **Log QSO** et **Stop**.

- **Ligne de texte** : tapez et appuyez sur **Entrée** pour émettre.
- **Vitesse** : flèches **⌃ ⌄** au-dessus et en dessous du nombre, ou la **molette** sur la case WPM : ±1 WPM par clic ou cran.
- **Échap** ou **Stop** : arrête l'émission tout de suite.
- **F1…F8** : première banque. **Maj + F1…F8** : deuxième banque. En maintenant Maj, les touches montrent les noms de la deuxième banque.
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

1. Cliquez sur l'onglet **Macro**.
2. Chaque ligne a le **nom** (ce que vous lisez sur la touche) et le **texte** à envoyer. Dans le texte vous voyez les vrais mots : votre indicatif au lieu de `{MYCALL}`, « INDICATIF » au lieu de `{CALL}`, « NUMÉRO » au lieu de `{NR}`.
3. Maintenez **Maj** pour voir et modifier la deuxième banque.

![Onglet Macro, deuxième banque](manual/fr/v07-macro-shift.png)

4. Cliquez sur **Enregistrer** pour garder les changements, ou sur **Annuler** pour tout laisser comme avant. Dans les deux cas vous revenez à l'écran précédent.

Les macros de concours se modifient en revanche dans **⚙ › Contest** (chapitres 19–21).

### Ce que vous pouvez écrire dans les macros

| Écrivez | Devient |
|---|---|
| `{MYCALL}` | votre indicatif |
| `{CALL}` | l'indicatif de la case du bas |
| `{RST}` | le report (en général 599) |
| `{NR}` | le numéro de série sur trois chiffres (avec chiffres abrégés s'ils sont activés, seulement avec Contest activé) |
| `{NAME}` | votre nom |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | prosignes avec lettres liées (avec une Flex seulement AR et BT) |
| `>` | à partir de là **+2 WPM** |
| `<` | à partir de là **−2 WPM** |

![Vitesse avec > et <](manual/fr/ill-speed.png)

Avec `>` et `<` vous accélérez ou ralentissez une partie d'une macro ; à la fin la vitesse revient à la vitesse de base. Exemple : `5NN >TU<` envoie « 5NN » à vitesse normale et « TU » 2 WPM plus vite.

### Un QSO normal pas à pas

1. **Écoutez la station** : amenez-la sur la ligne bleue (clic sur sa trace ou double-clic dans le skimmer).
2. **Prenez l'indicatif** : un clic sur l'indicatif orange (ou double-clic sur le mot).
3. **Répondez** avec **F5** (Réponse). S'il y a un pile-up activez d'abord le **XIT**.
4. **Passez le report** avec **F6** (Report) ou, dans un QSO rapide, avec **F3** (599 TU).
5. **Enregistrez** avec **Ctrl + Entrée** (Log QSO) et cliquez sur **Log**.
6. **Saluez** avec **F4** (TU 73 SK).

## 18. Log QSO, Log4OM et DX cluster


### Log QSO

**Log QSO** (ou **Ctrl + Entrée**) ouvre la fenêtre du QSO avec indicatif, fréquence, reports, nom et heures. Vérifiez et cliquez sur **Log** : le QSO va à Log4OM (s'il est activé) et il est toujours ajouté au fichier **Documents › CWKey › cwkey.adi**, que tout logiciel de log peut importer. En mode Contest le QSO s'enregistre tout seul au troisième Entrée.

![Log QSO](manual/fr/logqso.png)

### Log4OM

CWK parle avec Log4OM avec le même protocole UDP que **WSJT-X et JTDX**.

1. Dans Log4OM ouvrez **Settings › Program Configuration › Software Integration › Connections**.
2. Ajoutez (si elle n'y est pas déjà) une connexion **UDP inbound** de type **JT_MESSAGE** sur le port **2237**, activez-la et enregistrez.
3. Dans CWK › ⚙ › Log et mises à jour laissez **Envoi UDP** activé, format « comme WSJT-X/JTDX », adresse `127.0.0.1`, port `2237`.

L'indicatif que vous tapez ou cliquez apparaît aussi dans Log4OM, qui recherche la station. Avec un autre logiciel de log choisissez le format « texte ADIF simple » ou importez le fichier .adi.

### DX cluster sur la cascade

CWK montre les indicatifs du **DX cluster** sur la cascade et aussi sur le panorama du skimmer, en bleu clair avec ◆ :

- **Avec Log4OM** : dans les réglages du cluster de Log4OM activez le **Cluster server** interne et entrez son port dans ⚙ › Skimmer et spots › DX cluster (par défaut 7373, adresse `127.0.0.1`).
- **Avec un cluster du réseau** : entrez l'adresse et le port telnet du nœud ; le login est votre indicatif.

Le bouton **Cluster** sous la cascade active et désactive les spots, valables 20 minutes. Dans l'autre sens CWK est un petit cluster : Log4OM et d'autres programmes peuvent se connecter à `telnet://localhost:7300` et recevoir les stations du skimmer.

<div class="pb"></div>

<div class="pb"></div>

# Partie 4 — Les réglages radio par radio

## 19. CWK for EESDR : réglages pour SunSDR avec ExpertSDR3 (TCI)


Tous les paramètres de ⚙ avec une SunSDR (SunSDR2 DX, PRO, QRP) connectée par le TCI d'ExpertSDR3 (chapitre 5).

### Station

![⚙ › Station](manual/fr/v07-set-station.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Lingua / Language / Langue** | Automatique (langue du système ou de l'installateur), Italiano, English, Español, Français, Русский ou Deutsch. S'applique au prochain démarrage. | Automatique |
| **Mon indicatif** | Votre indicatif : utilisé dans les macros pour `{MYCALL}`, dans le journal et pour le login du cluster. | — |
| **Mes zones (CQ, ITU)** | Détectées d'après l'indicatif ; changez-les seulement si vous êtes dans une autre zone que celle de votre préfixe. | d'après l'indicatif |
| **Mon nom** | Utilisé dans les macros pour `{NAME}`. | — |
| **Report** | Utilisé dans les macros pour `{RST}`. | 599 |

### Connexion

![⚙ › Connexion (SunSDR)](manual/fr/v07-set-radio.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Type de radio** | SunSDR avec ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) ou Icom IC-7610 / IC-7760 (USB). Les lignes en dessous changent selon la radio. | SunSDR |
| **Adresse** | Où tourne ExpertSDR3 : `127.0.0.1` sur le même PC, sinon son IP. | 127.0.0.1 |
| **Port** | Le port TCI, le même que dans ExpertSDR3 › Options › TCI. | 40001 |
| **Récepteur (TRX)** | Quel récepteur d'ExpertSDR3 utiliser, numéroté comme dans ExpertSDR3 (1 = le premier, 2 = le second). | 1 |
| **Délai PTT → CW (ms)** | Attente entre le passage en émission et le premier élément, pour les relais d'amplificateur et d'antenne. | 30 |

### Affichage

![⚙ › Affichage](manual/fr/v07-set-look.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Intensité de la cascade** | La luminosité de la cascade. Aussi Ctrl + molette sur la cascade. | 50 |
| **Blanc des signaux forts** | Vers la gauche les signaux très forts restent verts et n'éblouissent pas. Aussi Maj + molette ou le curseur ☀. | 40 |
| **Zoom de l'interface** | Agrandit toute la fenêtre : Automatique, 100 %…250 %. Aussi Ctrl + « + », Ctrl + « − », Ctrl + 0. | Automatique |
| **Police** | Police du texte décodé, de la liste du skimmer, des touches de macro et de la ligne d'émission. Une police à chasse fixe garde les colonnes alignées. | à chasse fixe |
| **Taille décodage** | Taille du texte décodé (8–48). | 15 |
| **Taille skimmer** | Taille de la liste du skimmer (8–36). | 12 |
| **Taille boutons macro** | Taille des étiquettes de F1–F8 (8–28). | 11 |
| **Couleur du texte** | Texte décodé et liste du skimmer : blanc, vert, jaune, ambre et d'autres. Les indicatifs orange restent orange. | blanc |
| **Couleur de fond** | Le fond de la fenêtre : noir, anthracite, gris foncé, gris ardoise, gris moyen, bleu nuit, bleu foncé, bleu marine, bleu sarcelle, vert foncé, vert forêt, violet foncé, bordeaux foncé, brun foncé. La transparence ◐ s'applique à cette couleur. | noir |
| **Grand texte** | Une coche pour ceux qui voient mal : lettres et indicatifs plus grands et en gras, cascade plus haute, texte au moins 22 et skimmer au moins 16. | désactivé |
| **Couleurs selon mon log** | Colore les indicatifs d'après votre fichier cwkey.adi (lu une fois au démarrage ; chaque QSO enregistré est ajouté tout de suite). | activé |
| **Jamais contacté** | Couleur des nouveaux indicatifs. | vert |
| **Contacté sur une autre bande** | Couleur des indicatifs déjà contactés sur une autre bande. | jaune |
| **Doublon (cette bande)** | Couleur des indicatifs déjà contactés sur cette bande. | gris |

**Les couleurs se voient tout de suite** : quand vous choisissez une couleur la fenêtre principale la prend immédiatement, ainsi vous voyez si elle vous plaît. **Enregistrer** la garde, **Annuler** (ou fermer la fenêtre) remet la précédente.

![Grand texte](manual/fr/v07-bigtext.png)

### Décodage

![⚙ › Décodage](manual/fr/v07-set-decode.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Moteur** | Coché = **DeepCW** (réseau neuronal, beaucoup moins d'erreurs, environ 2 s de retard). Décoché = **classique** (immédiat, moins robuste). | DeepCW |
| **Tonalité de la radio** | Lit le pitch du filtre de réception d'ExpertSDR3 ou du pitch CW de SmartSDR. Laissez-le activé. | activé |
| **Pitch CW (Hz)** | Le pitch à utiliser quand « Tonalité de la radio » est désactivé (200–1500). | 600 |
| **Accrochage automatique** | Le décodeur suit la station même décalée de quelques dizaines de Hz. Laissez-le activé. | activé |
| **Seuil (classique)** | Moteur classique seulement : sensibilité (0,25–0,75). | 0,45 |
| **Centrage automatique (AFC)** | Bouge le VFO pour garder le signal sur le pitch. Désactivé : le décodeur suit tout seul. Aussi avec le bouton AFC. | désactivé |
| **Vitesse RX fixe (classique)** | Classique seulement ; 0 = automatique. | 0 |
| **Changement de fréquence** | Efface l'écran quand vous tournez le bouton ou changez de bande (au moins 300 Hz). | activé |
| **Base d'indicatifs** | Le fichier MASTER.SCP, MASTER.DTA ou SCP.DB à utiliser. Vide = celui qui est dans CWK. Avec la base les indicatifs connus deviennent orange et le skimmer corrige les indicatifs à un point ou un trait près. | vide |

### Skimmer et spots

![⚙ › Skimmer et spots](manual/fr/v07-set-skim.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Largeur de bande** | 48, 96 ou 192 kHz. Comme les boutons du skimmer. | 48 kHz |
| **Seuil de détection (dB)** | De combien un signal doit dépasser le bruit pour être décodé (4–20). Plus haut = moins de signaux faibles, moins de CPU. | 5 |
| **Signaux avec DeepCW** | Combien des signaux les plus forts décoder avec le réseau neuronal (chacun environ 0,6 % d'un cœur). | 48 |
| **Spectre inversé** | Inverse I et Q, si le spectre arrive à l'envers. | désactivé |
| **Centre d'ExpertSDR3** | « Autoriser CWK à déplacer le centre du panorama » : une main apparaît sur la bande du skimmer et en faisant glisser on déplace le centre d'ExpertSDR3, par exemple pour faire commencer le skimmer de 48 kHz à 14.000. Le VFO ne change pas ; un clic sans glisser accorde comme toujours. | désactivé |
| **Indicatifs décodés** | Où montrer les indicatifs : sur CWK seulement, sur ExpertSDR3/SmartSDR seulement, ou sur les deux. | les deux |
| **Dernier et avant-dernier 599** | Où montrer les flèches 599 : sur CWK seulement, sur la radio seulement, ou sur les deux. | les deux |
| **Couleur des spots sur ExpertSDR3 / SmartSDR** | Couleur des indicatifs sur le panorama de la radio. Police et taille sont décidées par le programme de la radio. | vert |
| **Couleur dernier 599** / **Couleur avant-dernier 599** | Couleurs des deux 599 sur le panorama de la radio. | rouge / orange |
| **Spots vers les logiciels de log** | Le petit DX cluster de CWK, serveur telnet sur localhost. | activé |
| **Port telnet** | Le port de ce serveur. | 7300 |
| **Cluster** | Montre les spots du DX cluster sur la cascade (aussi avec le bouton Cluster). | désactivé |
| **Adresse** (cluster) | `127.0.0.1` = Log4OM sur ce PC, ou l'adresse d'un nœud DX cluster. | 127.0.0.1 |
| **Port telnet** (cluster) | Le port du cluster (Log4OM : le port de son Cluster server). | 7373 |

Le skimmer **cache tout seul les lignes de bruit** : quand le QRM est lu comme des lettres au hasard (beaucoup de `*` et de `<HH>`, ou presque seulement E, I, T, S, H, N, 5) la ligne n'est pas affichée, ainsi la liste ne contient que de vraies stations.

### Contest

![⚙ › Contest](manual/fr/v07-set-contest.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Numéro de série** | Le prochain numéro envoyé avec `{NR}`, sur trois chiffres (001… ; après 999 il passe à 1000). Augmente de un à chaque QSO enregistré avec Contest activé. | 1 |
| **Nouveau concours** | Le bouton **Remettre à 001** remet le numéro à 001. | — |
| **Chiffres abrégés** | Dans le numéro 0 → T et 9 → N (007 → TT7). Seulement pour `{NR}` avec Contest activé. 599 devient 5NN seulement si vous l'écrivez ainsi dans la macro. | activé |
| **Macros de concours** | Deux colonnes : à gauche **F1–F8**, à droite **Maj + F1–F8** (⇧). Pour chaque touche le nom et le texte. Avec le bouton Contest activé elles remplacent les macros normales. | voir chapitre 14 |
| **Ajouter au message** | Les boutons **+ indicatif du correspondant** et **+ numéro de série** insèrent « INDICATIF » ou « NUMÉRO » là où vous écrivez. | — |

Sous les macros il y a un rappel du déroulement : **Entrée avec Contest activé : F1 CQ, puis F2 échange, puis F3 TU et enregistrement du QSO.** Cliquez sur **Enregistrer** pour garder les macros.

### Log et mises à jour

![⚙ › Log et mises à jour](manual/fr/v07-set-log.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Envoi UDP** | Envoie le QSO au logiciel de log (Log4OM). | activé |
| **Format** | Comme WSJT-X/JTDX (Logged ADIF), comme WSJT-X (QSO Logged) ou texte ADIF simple. | WSJT-X/JTDX |
| **Adresse** | Où tourne le logiciel de log. | 127.0.0.1 |
| **Port UDP** | Le port de la connexion de Log4OM. | 2237 |
| **Fichier ADIF** | Le fichier auquel chaque QSO est ajouté. Vide = Documents › CWKey › cwkey.adi. | vide |
| **Mises à jour** | Consulte GitHub au démarrage et toutes les 2 heures pour voir s'il y a une nouvelle version. | activé |
| **Journal pour le développeur** | **Ouvrir le dossier du journal** ouvre le dossier avec les fichiers journal ; **Copier le rapport** copie dans le presse-papiers version, système, radio et les dernières lignes du journal (chapitre 26). | — |
| **Afficher de nouveau** | **Configuration initiale…** rouvre la fenêtre de bienvenue ; **Fenêtre de contribution…** rouvre la fenêtre de contribution. | — |

<div class="pb"></div>

## 20. CWK for EESDR : réglages pour SunSDR MB1


Tous les paramètres de ⚙ avec la SunSDR MB1 : le TCI d'ExpertSDR3 comme les autres SunSDR, plus le port CAT pour l'amplificateur (chapitre 6).

### Station

![⚙ › Station](manual/fr/v07-set-station.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Lingua / Language / Langue** | Automatique (langue du système ou de l'installateur), Italiano, English, Español, Français, Русский ou Deutsch. S'applique au prochain démarrage. | Automatique |
| **Mon indicatif** | Votre indicatif : utilisé dans les macros pour `{MYCALL}`, dans le journal et pour le login du cluster. | — |
| **Mes zones (CQ, ITU)** | Détectées d'après l'indicatif ; changez-les seulement si vous êtes dans une autre zone que celle de votre préfixe. | d'après l'indicatif |
| **Mon nom** | Utilisé dans les macros pour `{NAME}`. | — |
| **Report** | Utilisé dans les macros pour `{RST}`. | 599 |

### Connexion

![⚙ › Connexion (SunSDR MB1)](manual/fr/v07-set-mb1.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Type de radio** | SunSDR avec ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) ou Icom IC-7610 / IC-7760 (USB). Les lignes en dessous changent selon la radio. | SunSDR |
| **Adresse** | Où tourne ExpertSDR3 : `127.0.0.1` sur le même PC, sinon son IP. | 127.0.0.1 |
| **Port** | Le port TCI, le même que dans ExpertSDR3 › Options › TCI. | 40001 |
| **Récepteur (TRX)** | Quel récepteur d'ExpertSDR3 utiliser, numéroté comme dans ExpertSDR3 (1 = le premier, 2 = le second). | 1 |
| **Port CAT** | Active le port CAT Kenwood pour l'amplificateur. | activé si MB1 choisie à la bienvenue |
| **Port COM** | Le port série du câble vers l'amplificateur. | COM1 |
| **Vitesse (bauds)** | 1200…115200, 8N1, sans contrôle de flux. La même que l'amplificateur. | 4800 |
| **Radio émulée** | TS-2000, TS-480, TS-590S ou TS-590SG. | TS-2000 |
| **Envoi automatique** | Envoie la fréquence d'émission en continu (toutes les demi-secondes et aussitôt à chaque changement), sans attendre qu'on la demande. | activé |
| **Délai PTT → CW (ms)** | Attente entre le passage en émission et le premier élément, pour les relais d'amplificateur et d'antenne. | 30 |

### Affichage

![⚙ › Affichage](manual/fr/v07-set-look.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Intensité de la cascade** | La luminosité de la cascade. Aussi Ctrl + molette sur la cascade. | 50 |
| **Blanc des signaux forts** | Vers la gauche les signaux très forts restent verts et n'éblouissent pas. Aussi Maj + molette ou le curseur ☀. | 40 |
| **Zoom de l'interface** | Agrandit toute la fenêtre : Automatique, 100 %…250 %. Aussi Ctrl + « + », Ctrl + « − », Ctrl + 0. | Automatique |
| **Police** | Police du texte décodé, de la liste du skimmer, des touches de macro et de la ligne d'émission. Une police à chasse fixe garde les colonnes alignées. | à chasse fixe |
| **Taille décodage** | Taille du texte décodé (8–48). | 15 |
| **Taille skimmer** | Taille de la liste du skimmer (8–36). | 12 |
| **Taille boutons macro** | Taille des étiquettes de F1–F8 (8–28). | 11 |
| **Couleur du texte** | Texte décodé et liste du skimmer : blanc, vert, jaune, ambre et d'autres. Les indicatifs orange restent orange. | blanc |
| **Couleur de fond** | Le fond de la fenêtre : noir, anthracite, gris foncé, gris ardoise, gris moyen, bleu nuit, bleu foncé, bleu marine, bleu sarcelle, vert foncé, vert forêt, violet foncé, bordeaux foncé, brun foncé. La transparence ◐ s'applique à cette couleur. | noir |
| **Grand texte** | Une coche pour ceux qui voient mal : lettres et indicatifs plus grands et en gras, cascade plus haute, texte au moins 22 et skimmer au moins 16. | désactivé |
| **Couleurs selon mon log** | Colore les indicatifs d'après votre fichier cwkey.adi (lu une fois au démarrage ; chaque QSO enregistré est ajouté tout de suite). | activé |
| **Jamais contacté** | Couleur des nouveaux indicatifs. | vert |
| **Contacté sur une autre bande** | Couleur des indicatifs déjà contactés sur une autre bande. | jaune |
| **Doublon (cette bande)** | Couleur des indicatifs déjà contactés sur cette bande. | gris |

**Les couleurs se voient tout de suite** : quand vous choisissez une couleur la fenêtre principale la prend immédiatement, ainsi vous voyez si elle vous plaît. **Enregistrer** la garde, **Annuler** (ou fermer la fenêtre) remet la précédente.

![Grand texte](manual/fr/v07-bigtext.png)

### Décodage

![⚙ › Décodage](manual/fr/v07-set-decode.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Moteur** | Coché = **DeepCW** (réseau neuronal, beaucoup moins d'erreurs, environ 2 s de retard). Décoché = **classique** (immédiat, moins robuste). | DeepCW |
| **Tonalité de la radio** | Lit le pitch du filtre de réception d'ExpertSDR3 ou du pitch CW de SmartSDR. Laissez-le activé. | activé |
| **Pitch CW (Hz)** | Le pitch à utiliser quand « Tonalité de la radio » est désactivé (200–1500). | 600 |
| **Accrochage automatique** | Le décodeur suit la station même décalée de quelques dizaines de Hz. Laissez-le activé. | activé |
| **Seuil (classique)** | Moteur classique seulement : sensibilité (0,25–0,75). | 0,45 |
| **Centrage automatique (AFC)** | Bouge le VFO pour garder le signal sur le pitch. Désactivé : le décodeur suit tout seul. Aussi avec le bouton AFC. | désactivé |
| **Vitesse RX fixe (classique)** | Classique seulement ; 0 = automatique. | 0 |
| **Changement de fréquence** | Efface l'écran quand vous tournez le bouton ou changez de bande (au moins 300 Hz). | activé |
| **Base d'indicatifs** | Le fichier MASTER.SCP, MASTER.DTA ou SCP.DB à utiliser. Vide = celui qui est dans CWK. Avec la base les indicatifs connus deviennent orange et le skimmer corrige les indicatifs à un point ou un trait près. | vide |

### Skimmer et spots

![⚙ › Skimmer et spots](manual/fr/v07-set-skim.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Largeur de bande** | 48, 96 ou 192 kHz. Comme les boutons du skimmer. | 48 kHz |
| **Seuil de détection (dB)** | De combien un signal doit dépasser le bruit pour être décodé (4–20). Plus haut = moins de signaux faibles, moins de CPU. | 5 |
| **Signaux avec DeepCW** | Combien des signaux les plus forts décoder avec le réseau neuronal (chacun environ 0,6 % d'un cœur). | 48 |
| **Spectre inversé** | Inverse I et Q, si le spectre arrive à l'envers. | désactivé |
| **Centre d'ExpertSDR3** | « Autoriser CWK à déplacer le centre du panorama » : une main apparaît sur la bande du skimmer et en faisant glisser on déplace le centre d'ExpertSDR3, par exemple pour faire commencer le skimmer de 48 kHz à 14.000. Le VFO ne change pas ; un clic sans glisser accorde comme toujours. | désactivé |
| **Indicatifs décodés** | Où montrer les indicatifs : sur CWK seulement, sur ExpertSDR3/SmartSDR seulement, ou sur les deux. | les deux |
| **Dernier et avant-dernier 599** | Où montrer les flèches 599 : sur CWK seulement, sur la radio seulement, ou sur les deux. | les deux |
| **Couleur des spots sur ExpertSDR3 / SmartSDR** | Couleur des indicatifs sur le panorama de la radio. Police et taille sont décidées par le programme de la radio. | vert |
| **Couleur dernier 599** / **Couleur avant-dernier 599** | Couleurs des deux 599 sur le panorama de la radio. | rouge / orange |
| **Spots vers les logiciels de log** | Le petit DX cluster de CWK, serveur telnet sur localhost. | activé |
| **Port telnet** | Le port de ce serveur. | 7300 |
| **Cluster** | Montre les spots du DX cluster sur la cascade (aussi avec le bouton Cluster). | désactivé |
| **Adresse** (cluster) | `127.0.0.1` = Log4OM sur ce PC, ou l'adresse d'un nœud DX cluster. | 127.0.0.1 |
| **Port telnet** (cluster) | Le port du cluster (Log4OM : le port de son Cluster server). | 7373 |

Le skimmer **cache tout seul les lignes de bruit** : quand le QRM est lu comme des lettres au hasard (beaucoup de `*` et de `<HH>`, ou presque seulement E, I, T, S, H, N, 5) la ligne n'est pas affichée, ainsi la liste ne contient que de vraies stations.

### Contest

![⚙ › Contest](manual/fr/v07-set-contest.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Numéro de série** | Le prochain numéro envoyé avec `{NR}`, sur trois chiffres (001… ; après 999 il passe à 1000). Augmente de un à chaque QSO enregistré avec Contest activé. | 1 |
| **Nouveau concours** | Le bouton **Remettre à 001** remet le numéro à 001. | — |
| **Chiffres abrégés** | Dans le numéro 0 → T et 9 → N (007 → TT7). Seulement pour `{NR}` avec Contest activé. 599 devient 5NN seulement si vous l'écrivez ainsi dans la macro. | activé |
| **Macros de concours** | Deux colonnes : à gauche **F1–F8**, à droite **Maj + F1–F8** (⇧). Pour chaque touche le nom et le texte. Avec le bouton Contest activé elles remplacent les macros normales. | voir chapitre 14 |
| **Ajouter au message** | Les boutons **+ indicatif du correspondant** et **+ numéro de série** insèrent « INDICATIF » ou « NUMÉRO » là où vous écrivez. | — |

Sous les macros il y a un rappel du déroulement : **Entrée avec Contest activé : F1 CQ, puis F2 échange, puis F3 TU et enregistrement du QSO.** Cliquez sur **Enregistrer** pour garder les macros.

### Log et mises à jour

![⚙ › Log et mises à jour](manual/fr/v07-set-log.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Envoi UDP** | Envoie le QSO au logiciel de log (Log4OM). | activé |
| **Format** | Comme WSJT-X/JTDX (Logged ADIF), comme WSJT-X (QSO Logged) ou texte ADIF simple. | WSJT-X/JTDX |
| **Adresse** | Où tourne le logiciel de log. | 127.0.0.1 |
| **Port UDP** | Le port de la connexion de Log4OM. | 2237 |
| **Fichier ADIF** | Le fichier auquel chaque QSO est ajouté. Vide = Documents › CWKey › cwkey.adi. | vide |
| **Mises à jour** | Consulte GitHub au démarrage et toutes les 2 heures pour voir s'il y a une nouvelle version. | activé |
| **Journal pour le développeur** | **Ouvrir le dossier du journal** ouvre le dossier avec les fichiers journal ; **Copier le rapport** copie dans le presse-papiers version, système, radio et les dernières lignes du journal (chapitre 26). | — |
| **Afficher de nouveau** | **Configuration initiale…** rouvre la fenêtre de bienvenue ; **Fenêtre de contribution…** rouvre la fenêtre de contribution. | — |

<div class="pb"></div>

## 21. CWK for ICOM : réglages pour IC-7610 / IC-7760


Tous les paramètres de ⚙ avec un Icom IC-7610 ou IC-7760 connecté en USB (chapitre 7).

### Station

![⚙ › Station](manual/fr/v07-set-station.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Lingua / Language / Langue** | Automatique (langue du système ou de l'installateur), Italiano, English, Español, Français, Русский ou Deutsch. S'applique au prochain démarrage. | Automatique |
| **Mon indicatif** | Votre indicatif : utilisé dans les macros pour `{MYCALL}`, dans le journal et pour le login du cluster. | — |
| **Mes zones (CQ, ITU)** | Détectées d'après l'indicatif ; changez-les seulement si vous êtes dans une autre zone que celle de votre préfixe. | d'après l'indicatif |
| **Mon nom** | Utilisé dans les macros pour `{NAME}`. | — |
| **Report** | Utilisé dans les macros pour `{RST}`. | 599 |

### Connexion

![⚙ › Connexion (Icom)](manual/fr/v08-set-icom.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Type de radio** | SunSDR avec ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) ou Icom IC-7610 / IC-7760 (USB). Les lignes en dessous changent selon la radio. | SunSDR |
| **Port USB** | **Automatique** : CWK essaie les ports COM et utilise celui où la radio répond (il trouve tout seul vitesse et adresse CI-V). Ou choisissez le port COM du câble CI-V. | Automatique |
| **Délai PTT → CW (ms)** | Avec un Icom, le délai se règle dans la radio (BK-IN Delay). | dans la radio |

### Affichage

![⚙ › Affichage](manual/fr/v07-set-look.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Intensité de la cascade** | La luminosité de la cascade. Aussi Ctrl + molette sur la cascade. | 50 |
| **Blanc des signaux forts** | Vers la gauche les signaux très forts restent verts et n'éblouissent pas. Aussi Maj + molette ou le curseur ☀. | 40 |
| **Zoom de l'interface** | Agrandit toute la fenêtre : Automatique, 100 %…250 %. Aussi Ctrl + « + », Ctrl + « − », Ctrl + 0. | Automatique |
| **Police** | Police du texte décodé, de la liste du skimmer, des touches de macro et de la ligne d'émission. Une police à chasse fixe garde les colonnes alignées. | à chasse fixe |
| **Taille décodage** | Taille du texte décodé (8–48). | 15 |
| **Taille skimmer** | Taille de la liste du skimmer (8–36). | 12 |
| **Taille boutons macro** | Taille des étiquettes de F1–F8 (8–28). | 11 |
| **Couleur du texte** | Texte décodé et liste du skimmer : blanc, vert, jaune, ambre et d'autres. Les indicatifs orange restent orange. | blanc |
| **Couleur de fond** | Le fond de la fenêtre : noir, anthracite, gris foncé, gris ardoise, gris moyen, bleu nuit, bleu foncé, bleu marine, bleu sarcelle, vert foncé, vert forêt, violet foncé, bordeaux foncé, brun foncé. La transparence ◐ s'applique à cette couleur. | noir |
| **Grand texte** | Une coche pour ceux qui voient mal : lettres et indicatifs plus grands et en gras, cascade plus haute, texte au moins 22 et skimmer au moins 16. | désactivé |
| **Couleurs selon mon log** | Colore les indicatifs d'après votre fichier cwkey.adi (lu une fois au démarrage ; chaque QSO enregistré est ajouté tout de suite). | activé |
| **Jamais contacté** | Couleur des nouveaux indicatifs. | vert |
| **Contacté sur une autre bande** | Couleur des indicatifs déjà contactés sur une autre bande. | jaune |
| **Doublon (cette bande)** | Couleur des indicatifs déjà contactés sur cette bande. | gris |

**Les couleurs se voient tout de suite** : quand vous choisissez une couleur la fenêtre principale la prend immédiatement, ainsi vous voyez si elle vous plaît. **Enregistrer** la garde, **Annuler** (ou fermer la fenêtre) remet la précédente.

![Grand texte](manual/fr/v07-bigtext.png)

### Décodage

![⚙ › Décodage](manual/fr/v07-set-decode.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Moteur** | Coché = **DeepCW** (réseau neuronal, beaucoup moins d'erreurs, environ 2 s de retard). Décoché = **classique** (immédiat, moins robuste). | DeepCW |
| **Tonalité de la radio** | Lit le pitch du filtre de réception d'ExpertSDR3 ou du pitch CW de SmartSDR. Laissez-le activé. | activé |
| **Pitch CW (Hz)** | Le pitch à utiliser quand « Tonalité de la radio » est désactivé (200–1500). | 600 |
| **Accrochage automatique** | Le décodeur suit la station même décalée de quelques dizaines de Hz. Laissez-le activé. | activé |
| **Seuil (classique)** | Moteur classique seulement : sensibilité (0,25–0,75). | 0,45 |
| **Centrage automatique (AFC)** | Bouge le VFO pour garder le signal sur le pitch. Désactivé : le décodeur suit tout seul. Aussi avec le bouton AFC. | désactivé |
| **Vitesse RX fixe (classique)** | Classique seulement ; 0 = automatique. | 0 |
| **Changement de fréquence** | Efface l'écran quand vous tournez le bouton ou changez de bande (au moins 300 Hz). | activé |
| **Base d'indicatifs** | Le fichier MASTER.SCP, MASTER.DTA ou SCP.DB à utiliser. Vide = celui qui est dans CWK. Avec la base les indicatifs connus deviennent orange et le skimmer corrige les indicatifs à un point ou un trait près. | vide |

### Skimmer et spots

![⚙ › Skimmer et spots](manual/fr/v10-set-skim-icom.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Largeur de bande** | 48, 96 ou 192 kHz. Comme les boutons du skimmer. | 48 kHz |
| **Seuil de détection (dB)** | De combien un signal doit dépasser le bruit pour être décodé (4–20). Plus haut = moins de signaux faibles, moins de CPU. | 5 |
| **Signaux avec DeepCW** | Combien des signaux les plus forts décoder avec le réseau neuronal (chacun environ 0,6 % d'un cœur). | 48 |
| **Spectre inversé** | Inverse I et Q, si le spectre arrive à l'envers. | désactivé |
| **Indicatifs décodés** | Où montrer les indicatifs : sur CWK seulement, sur ExpertSDR3/SmartSDR seulement, ou sur les deux. | les deux |
| **Dernier et avant-dernier 599** | Où montrer les flèches 599 : sur CWK seulement, sur la radio seulement, ou sur les deux. | les deux |
| **Couleur des spots sur ExpertSDR3 / SmartSDR** | Couleur des indicatifs sur le panorama de la radio. Police et taille sont décidées par le programme de la radio. | vert |
| **Couleur dernier 599** / **Couleur avant-dernier 599** | Couleurs des deux 599 sur le panorama de la radio. | rouge / orange |
| **Spots vers les logiciels de log** | Le petit DX cluster de CWK, serveur telnet sur localhost. | activé |
| **Port telnet** | Le port de ce serveur. | 7300 |
| **Cluster** | Montre les spots du DX cluster sur la cascade (aussi avec le bouton Cluster). | désactivé |
| **Adresse** (cluster) | `127.0.0.1` = Log4OM sur ce PC, ou l'adresse d'un nœud DX cluster. | 127.0.0.1 |
| **Port telnet** (cluster) | Le port du cluster (Log4OM : le port de son Cluster server). | 7373 |

Le skimmer **cache tout seul les lignes de bruit** : quand le QRM est lu comme des lettres au hasard (beaucoup de `*` et de `<HH>`, ou presque seulement E, I, T, S, H, N, 5) la ligne n'est pas affichée, ainsi la liste ne contient que de vraies stations.

Avec un Icom, les spots restent seulement dans CWK : la radio ne les affiche pas, donc les choix pour le panorama de la radio sont sans effet.

### Contest

![⚙ › Contest](manual/fr/v07-set-contest.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Numéro de série** | Le prochain numéro envoyé avec `{NR}`, sur trois chiffres (001… ; après 999 il passe à 1000). Augmente de un à chaque QSO enregistré avec Contest activé. | 1 |
| **Nouveau concours** | Le bouton **Remettre à 001** remet le numéro à 001. | — |
| **Chiffres abrégés** | Dans le numéro 0 → T et 9 → N (007 → TT7). Seulement pour `{NR}` avec Contest activé. 599 devient 5NN seulement si vous l'écrivez ainsi dans la macro. | activé |
| **Macros de concours** | Deux colonnes : à gauche **F1–F8**, à droite **Maj + F1–F8** (⇧). Pour chaque touche le nom et le texte. Avec le bouton Contest activé elles remplacent les macros normales. | voir chapitre 14 |
| **Ajouter au message** | Les boutons **+ indicatif du correspondant** et **+ numéro de série** insèrent « INDICATIF » ou « NUMÉRO » là où vous écrivez. | — |

Sous les macros il y a un rappel du déroulement : **Entrée avec Contest activé : F1 CQ, puis F2 échange, puis F3 TU et enregistrement du QSO.** Cliquez sur **Enregistrer** pour garder les macros.

### Log et mises à jour

![⚙ › Log et mises à jour](manual/fr/v07-set-log.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Envoi UDP** | Envoie le QSO au logiciel de log (Log4OM). | activé |
| **Format** | Comme WSJT-X/JTDX (Logged ADIF), comme WSJT-X (QSO Logged) ou texte ADIF simple. | WSJT-X/JTDX |
| **Adresse** | Où tourne le logiciel de log. | 127.0.0.1 |
| **Port UDP** | Le port de la connexion de Log4OM. | 2237 |
| **Fichier ADIF** | Le fichier auquel chaque QSO est ajouté. Vide = Documents › CWKey › cwkey.adi. | vide |
| **Mises à jour** | Consulte GitHub au démarrage et toutes les 2 heures pour voir s'il y a une nouvelle version. | activé |
| **Journal pour le développeur** | **Ouvrir le dossier du journal** ouvre le dossier avec les fichiers journal ; **Copier le rapport** copie dans le presse-papiers version, système, radio et les dernières lignes du journal (chapitre 26). | — |
| **Afficher de nouveau** | **Configuration initiale…** rouvre la fenêtre de bienvenue ; **Fenêtre de contribution…** rouvre la fenêtre de contribution. | — |

<div class="pb"></div>

## 22. CWK for Flex : réglages pour FlexRadio (SmartSDR)


Tous les paramètres de ⚙ avec un FlexRadio des séries 6000 ou 8000 et SmartSDR (chapitre 9).

### Station

![⚙ › Station](manual/fr/v07-set-station.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Lingua / Language / Langue** | Automatique (langue du système ou de l'installateur), Italiano, English, Español, Français, Русский ou Deutsch. S'applique au prochain démarrage. | Automatique |
| **Mon indicatif** | Votre indicatif : utilisé dans les macros pour `{MYCALL}`, dans le journal et pour le login du cluster. | — |
| **Mes zones (CQ, ITU)** | Détectées d'après l'indicatif ; changez-les seulement si vous êtes dans une autre zone que celle de votre préfixe. | d'après l'indicatif |
| **Mon nom** | Utilisé dans les macros pour `{NAME}`. | — |
| **Report** | Utilisé dans les macros pour `{RST}`. | 599 |

### Connexion

![⚙ › Connexion (FlexRadio)](manual/fr/v07-set-flex.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Type de radio** | SunSDR avec ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) ou Icom IC-7610 / IC-7760 (USB). Les lignes en dessous changent selon la radio. | SunSDR |
| **Adresse de la radio** | Vide = CWK trouve la radio sur le réseau. Tapez l'IP seulement si elle n'est pas trouvée. | vide |
| **Port** | Le port de l'API SmartSDR. | 4992 |
| **Slice** | Automatique (celle avec TX) ou une slice fixe de A à H. | Automatique |
| **Canal DAX** | Le canal DAX pour l'audio ; le skimmer utilise DAX IQ avec le même numéro (1–4). Avec deux opérateurs sur la même radio, chacun le sien. | 1 |
| **Délai PTT → CW (ms)** | Avec un Flex, le délai se règle dans SmartSDR : Settings › Radio Setup › TX › TX Delay. | dans SmartSDR |

### Affichage

![⚙ › Affichage](manual/fr/v07-set-look.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Intensité de la cascade** | La luminosité de la cascade. Aussi Ctrl + molette sur la cascade. | 50 |
| **Blanc des signaux forts** | Vers la gauche les signaux très forts restent verts et n'éblouissent pas. Aussi Maj + molette ou le curseur ☀. | 40 |
| **Zoom de l'interface** | Agrandit toute la fenêtre : Automatique, 100 %…250 %. Aussi Ctrl + « + », Ctrl + « − », Ctrl + 0. | Automatique |
| **Police** | Police du texte décodé, de la liste du skimmer, des touches de macro et de la ligne d'émission. Une police à chasse fixe garde les colonnes alignées. | à chasse fixe |
| **Taille décodage** | Taille du texte décodé (8–48). | 15 |
| **Taille skimmer** | Taille de la liste du skimmer (8–36). | 12 |
| **Taille boutons macro** | Taille des étiquettes de F1–F8 (8–28). | 11 |
| **Couleur du texte** | Texte décodé et liste du skimmer : blanc, vert, jaune, ambre et d'autres. Les indicatifs orange restent orange. | blanc |
| **Couleur de fond** | Le fond de la fenêtre : noir, anthracite, gris foncé, gris ardoise, gris moyen, bleu nuit, bleu foncé, bleu marine, bleu sarcelle, vert foncé, vert forêt, violet foncé, bordeaux foncé, brun foncé. La transparence ◐ s'applique à cette couleur. | noir |
| **Grand texte** | Une coche pour ceux qui voient mal : lettres et indicatifs plus grands et en gras, cascade plus haute, texte au moins 22 et skimmer au moins 16. | désactivé |
| **Couleurs selon mon log** | Colore les indicatifs d'après votre fichier cwkey.adi (lu une fois au démarrage ; chaque QSO enregistré est ajouté tout de suite). | activé |
| **Jamais contacté** | Couleur des nouveaux indicatifs. | vert |
| **Contacté sur une autre bande** | Couleur des indicatifs déjà contactés sur une autre bande. | jaune |
| **Doublon (cette bande)** | Couleur des indicatifs déjà contactés sur cette bande. | gris |

**Les couleurs se voient tout de suite** : quand vous choisissez une couleur la fenêtre principale la prend immédiatement, ainsi vous voyez si elle vous plaît. **Enregistrer** la garde, **Annuler** (ou fermer la fenêtre) remet la précédente.

![Grand texte](manual/fr/v07-bigtext.png)

### Décodage

![⚙ › Décodage](manual/fr/v07-set-decode.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Moteur** | Coché = **DeepCW** (réseau neuronal, beaucoup moins d'erreurs, environ 2 s de retard). Décoché = **classique** (immédiat, moins robuste). | DeepCW |
| **Tonalité de la radio** | Lit le pitch du filtre de réception d'ExpertSDR3 ou du pitch CW de SmartSDR. Laissez-le activé. | activé |
| **Pitch CW (Hz)** | Le pitch à utiliser quand « Tonalité de la radio » est désactivé (200–1500). | 600 |
| **Accrochage automatique** | Le décodeur suit la station même décalée de quelques dizaines de Hz. Laissez-le activé. | activé |
| **Seuil (classique)** | Moteur classique seulement : sensibilité (0,25–0,75). | 0,45 |
| **Centrage automatique (AFC)** | Bouge le VFO pour garder le signal sur le pitch. Désactivé : le décodeur suit tout seul. Aussi avec le bouton AFC. | désactivé |
| **Vitesse RX fixe (classique)** | Classique seulement ; 0 = automatique. | 0 |
| **Changement de fréquence** | Efface l'écran quand vous tournez le bouton ou changez de bande (au moins 300 Hz). | activé |
| **Base d'indicatifs** | Le fichier MASTER.SCP, MASTER.DTA ou SCP.DB à utiliser. Vide = celui qui est dans CWK. Avec la base les indicatifs connus deviennent orange et le skimmer corrige les indicatifs à un point ou un trait près. | vide |

### Skimmer et spots

![⚙ › Skimmer et spots](manual/fr/v10-set-skim-flex.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Largeur de bande** | 48, 96 ou 192 kHz. Comme les boutons du skimmer. | 48 kHz |
| **Seuil de détection (dB)** | De combien un signal doit dépasser le bruit pour être décodé (4–20). Plus haut = moins de signaux faibles, moins de CPU. | 5 |
| **Signaux avec DeepCW** | Combien des signaux les plus forts décoder avec le réseau neuronal (chacun environ 0,6 % d'un cœur). | 48 |
| **Spectre inversé** | Inverse I et Q, si le spectre arrive à l'envers. | désactivé |
| **Indicatifs décodés** | Où montrer les indicatifs : sur CWK seulement, sur ExpertSDR3/SmartSDR seulement, ou sur les deux. | les deux |
| **Dernier et avant-dernier 599** | Où montrer les flèches 599 : sur CWK seulement, sur la radio seulement, ou sur les deux. | les deux |
| **Couleur des spots sur ExpertSDR3 / SmartSDR** | Couleur des indicatifs sur le panorama de la radio. Police et taille sont décidées par le programme de la radio. | vert |
| **Couleur dernier 599** / **Couleur avant-dernier 599** | Couleurs des deux 599 sur le panorama de la radio. | rouge / orange |
| **Spots vers les logiciels de log** | Le petit DX cluster de CWK, serveur telnet sur localhost. | activé |
| **Port telnet** | Le port de ce serveur. | 7300 |
| **Cluster** | Montre les spots du DX cluster sur la cascade (aussi avec le bouton Cluster). | désactivé |
| **Adresse** (cluster) | `127.0.0.1` = Log4OM sur ce PC, ou l'adresse d'un nœud DX cluster. | 127.0.0.1 |
| **Port telnet** (cluster) | Le port du cluster (Log4OM : le port de son Cluster server). | 7373 |

Le skimmer **cache tout seul les lignes de bruit** : quand le QRM est lu comme des lettres au hasard (beaucoup de `*` et de `<HH>`, ou presque seulement E, I, T, S, H, N, 5) la ligne n'est pas affichée, ainsi la liste ne contient que de vraies stations.

### Contest

![⚙ › Contest](manual/fr/v07-set-contest.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Numéro de série** | Le prochain numéro envoyé avec `{NR}`, sur trois chiffres (001… ; après 999 il passe à 1000). Augmente de un à chaque QSO enregistré avec Contest activé. | 1 |
| **Nouveau concours** | Le bouton **Remettre à 001** remet le numéro à 001. | — |
| **Chiffres abrégés** | Dans le numéro 0 → T et 9 → N (007 → TT7). Seulement pour `{NR}` avec Contest activé. 599 devient 5NN seulement si vous l'écrivez ainsi dans la macro. | activé |
| **Macros de concours** | Deux colonnes : à gauche **F1–F8**, à droite **Maj + F1–F8** (⇧). Pour chaque touche le nom et le texte. Avec le bouton Contest activé elles remplacent les macros normales. | voir chapitre 14 |
| **Ajouter au message** | Les boutons **+ indicatif du correspondant** et **+ numéro de série** insèrent « INDICATIF » ou « NUMÉRO » là où vous écrivez. | — |

Sous les macros il y a un rappel du déroulement : **Entrée avec Contest activé : F1 CQ, puis F2 échange, puis F3 TU et enregistrement du QSO.** Cliquez sur **Enregistrer** pour garder les macros.

### Log et mises à jour

![⚙ › Log et mises à jour](manual/fr/v07-set-log.png)

| Paramètre | Ce qu'il fait | Par défaut |
|---|---|---|
| **Envoi UDP** | Envoie le QSO au logiciel de log (Log4OM). | activé |
| **Format** | Comme WSJT-X/JTDX (Logged ADIF), comme WSJT-X (QSO Logged) ou texte ADIF simple. | WSJT-X/JTDX |
| **Adresse** | Où tourne le logiciel de log. | 127.0.0.1 |
| **Port UDP** | Le port de la connexion de Log4OM. | 2237 |
| **Fichier ADIF** | Le fichier auquel chaque QSO est ajouté. Vide = Documents › CWKey › cwkey.adi. | vide |
| **Mises à jour** | Consulte GitHub au démarrage et toutes les 2 heures pour voir s'il y a une nouvelle version. | activé |
| **Journal pour le développeur** | **Ouvrir le dossier du journal** ouvre le dossier avec les fichiers journal ; **Copier le rapport** copie dans le presse-papiers version, système, radio et les dernières lignes du journal (chapitre 26). | — |
| **Afficher de nouveau** | **Configuration initiale…** rouvre la fenêtre de bienvenue ; **Fenêtre de contribution…** rouvre la fenêtre de contribution. | — |

<div class="pb"></div>

<div class="pb"></div>

# Partie 5 — Divers

## 23. Fenêtre transparente, couleur de fond et zoom


![CWK transparent sur le panorama (simulée)](manual/fr/ill-trasparenza.png)

CWK est fait pour rester **au-dessus** d'ExpertSDR3 ou de SmartSDR sans les cacher.

- **Couleur de fond** : **noir** par défaut. Choisissez parmi 14 couleurs sombres dans ⚙ › Affichage ; vous la voyez tout de suite.
- **◐** : règle la **transparence** du fond, sur la couleur choisie. Clic : un cran (15 %) plus transparent ; après le minimum il redevient opaque. Molette sur ◐ : plus ou moins transparent. Texte, lettres et boutons restent nets.
- **📌** : garde la fenêtre **toujours au premier plan** (bleu = activé).
- **Zoom** : maintenez **Ctrl** et appuyez sur **+** pour tout agrandir, **−** pour réduire, **0** pour revenir à la normale. Ou ⚙ › Affichage › Zoom de l'interface.

La position et la taille de la fenêtre sont mémorisées.

## 24. Raccourcis et souris


| Touche ou geste | Ce qu'il fait |
|---|---|
| F1…F8 | macros de la première banque (avec Contest activé : macros de concours) |
| Maj + F1…F8 | macros de la deuxième banque |
| Entrée dans la ligne de texte | envoie le texte tapé |
| Entrée dans la case Indicatif (Contest activé) | CQ, puis échange, puis TU et enregistrement |
| Échap | arrête l'émission |
| Ctrl + Entrée | Log QSO |
| Ctrl + Suppr | efface l'écran de décodage |
| Ctrl + « + » / « − » / 0 | agrandir / réduire / taille normale |
| Clic sur la cascade | la radio va sur ce signal |
| Molette sur la cascade | vitesse (Ctrl : intensité, Maj : blanc) |
| Clic sur le badge XIT | XIT marche / arrêt |
| Flèches ⌃ ⌄ ou molette sur XIT | ±10 Hz (Maj + molette : ±1 Hz) |
| Clic droit sur XIT | change le signe du split |
| Flèches ⌃ ⌄ ou molette sur WPM | ±1 WPM |
| Clic sur le panorama du skimmer | écoute sur le VFO A |
| Clic droit sur le panorama | émission en split sur le VFO B |
| Molette sur le panorama | zoom |
| Clic sur la ligne Pile Up | émission sur la fréquence « suivant » |
| Double-clic sur une ligne du skimmer | va sur cette station et ouvre Décodage |
| Clic sur un indicatif orange | le copie dans la case Indicatif |
| Double-clic sur un mot | le vérifie avec cty.dat et le copie si c'est un indicatif |
| Clic droit sur la ligne TX orange | efface l'historique d'émission |
| Molette ou clic sur ◐ | transparence du fond |

## 25. Problèmes fréquents


- **SunSDR ou MB1 : le point reste gris** : le TCI d'ExpertSDR3 n'est pas activé, ou adresse et port dans ⚙ › Connexion sont faux (le port doit correspondre à ExpertSDR3, en général 40001). Avec deux PC vérifiez aussi le pare-feu.
- **Le point est orange** : la radio n'est pas en CW, ou ExpertSDR3 n'a pas encore envoyé son état.
- **Rien ne se décode** : le signal doit être près de la ligne bleue. Enregistrez l'audio avec **● Rec** et envoyez-le.
- **Les lettres arrivent en retard** : normal avec DeepCW (environ 2 s). Pour une réponse immédiate choisissez le moteur classique.
- **Le premier point est coupé à l'émission** : augmentez **Délai PTT → CW** (avec une Flex le TX Delay de SmartSDR).
- **Le skimmer ralentit le PC** : utilisez 48 kHz, montez le seuil de détection ou baissez les signaux avec DeepCW.
- **Une station que j'entends manque dans le skimmer** : elle est peut-être sous le seuil de détection, ou c'est une balise ou une ligne répétée sans indicatif (chapitre 12). Désactivez CQ only et New only.
- **MB1 : l'amplificateur ne change pas de bande** : voir chapitre 6, « Si ça ne marche pas ».
- **Le QSO n'arrive pas à Log4OM** : vérifiez la connexion UDP 2237 JT_MESSAGE dans Log4OM et « Envoi UDP » dans CWK. Le QSO est de toute façon dans le fichier .adi.
- **Pas d'indicatifs du cluster** : Cluster server de Log4OM activé, port dans ⚙ et bouton **Cluster** activé.
- **Pas de spots sur ExpertSDR3 ou SmartSDR** : dans ⚙ › Skimmer et spots choisissez la radio ou « les deux », et gardez le skimmer activé.
- **Contest : le numéro n'augmente pas** : il n'augmente qu'après l'enregistrement, avec Contest activé (troisième Entrée ou Log QSO).
- **Contest : les mauvaises macros partent** : avec Contest activé ce sont les macros de ⚙ › Contest ; désactivez Contest pour les normales.
- **DX Alert ne clignote pas** : le skimmer doit être activé et le DX dans la bande surveillée (48/96/192 kHz).
- **Le programme est en anglais mais je le veux en français** : choisissez Français dans ⚙ › Station et redémarrez.
- **Flex : point gris** : SmartSDR ouvert et connecté ? Essayez de taper l'IP de la radio dans ⚙. Vérifiez le pare-feu (chapitre 9).
- **Flex : point vert mais cascade et skimmer vides** : le pare-feu bloque l'UDP. Suivez l'étape 2 du chapitre 9.
- **Flex : les macros n'émettent pas** : activez le break-in et vérifiez la slice avec TX.
- **Flex : pas d'audio** : le canal DAX est occupé ; fermez SmartSDR DAX ou utilisez le canal 2.
- **Flex avec deux opérateurs : un CWK arrête le décodage de l'autre** : les deux valeurs de **Canal DAX** dans ⚙ doivent être différentes et correspondre au DAX IQ des deux panadapters dans SmartSDR (chapitre 9).
- **Icom : point gris, « non trouvée sur les ports COM »** : câble dans la bonne prise ([USB 1] IC-7610, [USB B] du contrôleur IC-7760), « USB Driver » d'Icom installé, aucun autre programme (log, WSJT-X…) n'occupe le port COM. Essayez de choisir le port COM à la main dans ⚙.
- **Icom : bonne fréquence mais pas de décodage et skimmer vide** : l'IQ manque. Câble USB 3.0 dans la prise [USB 2] (IC-7610) ou [USB] du module RF (IC-7760), un port USB 3.0 du PC sans hub, « USB I/Q Package » installé, **HDSDR fermé** (chapitre 7).
- **Icom : les macros n'émettent pas** : mettez **BK-IN** sur SEMI ou FULL et vérifiez que la radio est en CW.

## 26. Signaler un problème et envoyer le fichier journal


Le moyen le plus rapide de faire corriger un problème est d'envoyer au développeur le **fichier journal** de CWK, un fichier texte où CWK écrit tout ce qui se passe avec la radio.

| Système | Dossier | Fichier |
|---|---|---|
| Windows | `C:\Users\<nom>\Documents\CWKey` | **cwkey-log_…txt** |

À chaque démarrage CWK ouvre un nouveau journal, avec **indicatif, radio, date et heure** dans le nom, par exemple `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt` : celui qui le reçoit sait tout de suite à qui il est et de quand. CWK garde les **10 derniers** et efface les plus anciens.

Pas besoin de le chercher : dans **⚙ › Log et mises à jour** cliquez sur **Ouvrir le dossier du journal** ; le plus récent est celui avec la date et l'heure les plus récentes.

1. **Reproduisez le problème**, pour qu'il soit dans le journal.
2. Passez la souris sur le **point** et notez le message.
3. Dans ⚙ › Log et mises à jour cliquez sur **Copier le rapport** : version, système, radio et les dernières lignes du journal vont dans le presse-papiers. Collez-les (Ctrl + V) dans un message.
4. **Fermez CWK** et joignez le **journal le plus récent** à une issue sur <https://github.com/IZ0JNY/CWKey/issues>, ou envoyez-le à IZ0JNY.
5. Indiquez la **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), le **système** (Windows 10, Windows 11), la **version de CWK** (dans ©) et **ce que vous avez fait** avant le problème.

### Journal détaillé

Dans **⚙ › Log et mises à jour** il y a la case **Journal détaillé**. Activée, le journal reçoit aussi chaque indicatif lu par le skimmer (fréquence, dB, WPM et texte), chaque spot envoyé sur le port Telnet, les programmes qui se connectent au port de spots, les changements d'état de la radio et l'IQ reçu chaque minute. Elle ne sert que pour les essais : activez-la quand le développeur vous le demande et désactivez-la ensuite. Chaque copie de CWK (chapitre 28) écrit son propre fichier, avec le nom de la session dans le nom du fichier.

## 27. Soutenir CWK


CWK est né de la passion pour la CW. Si vous le trouvez utile, une contribution aide Ivan IZ0JNY et Yasu JI0VIF à continuer à le développer.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribuer avec PayPal (à votre gré)</a></div>

Dans le programme la même fenêtre s'ouvre depuis **©** (crédits) et depuis **⚙ › Log et mises à jour › Fenêtre de contribution…**

En bas de la fenêtre de contribution et dans les crédits il y a la liste des **Donateurs**, ceux qui ont déjà contribué : merci ! La liste est aussi dans la fenêtre de bienvenue et CWK la met à jour tout seul depuis GitHub à chaque démarrage.

![Crédits](manual/fr/v09-credits.png)

Merci ! 73 de IZ0JNY.

## 28. Plusieurs copies de CWK sur le même PC


Vous pouvez ouvrir **plusieurs copies de CWK en même temps**, par exemple deux skimmers sur deux récepteurs ou sur deux radios. Chaque copie est une **session** avec ses réglages et son **port de spots**.

1. Ouvrez CWK comme d'habitude.
2. Ouvrez-le **une deuxième fois** : la fenêtre **«Ouvrir une autre copie de CWK ?»** apparaît.
3. Choisissez une session existante ou tapez le nom d'une **nouvelle session** (par exemple *Skimmer2*) et appuyez sur **Ouvrir**.
4. La nouvelle session démarre avec une **copie des réglages** de la session principale et avec le **premier port de spots libre** (7301, 7302…). Changez radio, récepteur ou port dans ⚙ comme vous voulez : les autres copies ne changent pas.

Le nom de la session apparaît dans le titre de la fenêtre et dans le nom du fichier journal. Le fichier des QSO (cwkey.adi) est commun à toutes les copies. Pour ouvrir directement une session, créez un raccourci avec `CWK-EESDR.exe --session Skimmer2` (`CWK-ICOM.exe`, `CWK-Flex.exe`).

### Port de spots ouvert au réseau

Dans **⚙ › Skimmer et spots**, à côté du port Telnet, la case **Depuis le réseau** (désactivée par défaut) permet **aussi aux autres PC du réseau** de se connecter au port de spots, par exemple un programme qui rassemble les spots de plusieurs skimmers. La première fois Windows demande l'autorisation dans le pare-feu : autorisez l'accès.


---

CWK est fourni sans garantie. Développé par Ivan IZ0JNY et Yasu JI0VIF, avec IC8TEM (parties de IP-TRX-CTRL). DeepCW est de e04 (licence MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat est de AD1C (<https://www.country-files.com>). Certaines images viennent de CWKey 1.2 et peuvent différer un peu ; celles indiquées comme « simulées » sont des reconstructions de l'interface. Signalements : <https://github.com/IZ0JNY/CWKey/issues>
