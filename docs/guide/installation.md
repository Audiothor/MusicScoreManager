# Description, Installation & Prérequis

## 1.1 Présentation Générale & Philosophie

**Music Score Manager** est une application multiplateforme développée avec **.NET 10 MAUI**, principalement conçue pour les tablettes et smartphones **Android** (ainsi que les postes de travail **Windows**). Conçue par des musiciens pour des musiciens, elle répond aux exigences les plus strictes de la pratique musicale : répétitions de pupitre, travail personnel, cours de musique, répétitions générales et exécution scénique en concert live.

L'application élimine définitivement les classeurs papier volumineux et remplace les visualiseurs PDF généralistes inadaptés à la scène. Elle offre une expérience taillée sur mesure :

- **100% Hors-Ligne & Sans Dépendance Réseau** : L'ensemble de la bibliothèque, de la base de données, des métadonnées, des annotations et des fichiers audio est stocké localement sur l'appareil. Aucun accès Internet n'est requis sur scène.
- **Réactivité Instantanée (< 50 ms)** : Architecture optimisée sans copie de fichiers superflue (*zero-copy*), avec pré-rendu hors-écran (*offscreen canvas double-buffering*) pour des tournes de page sans saccade ni latence.
- **Confort Visuel Scénique** : Interface native sombre (Dark Mode `#121212`) prévenant tout éblouissement sur scène et éliminant tout flash blanc lors du chargement des partitions.
- **Contrôle Mains-Libres Intégral** : Prise en charge native des pédaliers tourne-page sans fil Bluetooth (profils HID et clavier) ainsi que des contrôleurs MIDI (USB-OTG et Bluetooth MIDI).
- **Écosystème d'Annotations Professionnel** : Stylet, crayon à main levée, surligneurs Stabilo translucides, textes typographiés et plus de 100 stickers musicaux intégrés.

***Recommandations***
*L'application est optimisée pour fonctionner sur des tablettes de type A4 (14 pouces ou plus). En effet ce type de taille de tablette conviendra parfaitement pour l'affichage de partitions.
Evidement un format inférieur peut tout à fait convenir, c'est juste une histoire de confort et de budget même si à présent on trouve facilement des tablettes de type Androïd à des tarifs relativement accessibles. (contrairement aux tablettes Apple qui sont à des prix que je trouve prohibitifs !)*

---

## 1.2 Les Points Forts Incontournables de Music Score Manager

1. **Visualiseur de Scène Sécurisé & Immersif** : Verrouillage strict anti-fausses manipulations (`🔒`), maintien de l'écran éveillé, affichage 2 pages en paysage, et mode sombre / inversion des couleurs (partition blanche sur fond noir pour jouer en fosse d'orchestre sans éblouir).
2. **Accordeur Multi-Instruments Intégré (Algorithme YIN)** : Accordeur de scène flottant et déplaçable, doté du moteur DSP de pointe YIN ($\theta = 0.15$), d'un filtrage passe-bas 1200 Hz et d'une correction d'harmoniques pour tous les instruments (guitares, basses, cordes, quatuor de saxophones, cuivres, flûte, hautbois La 440 Hz, chant).
3. **Organisation par Dossiers & Catégories Physiques** : Double mode d'affichage Vue Liste ⇄ Vue Dossiers, synchronisation physique des répertoires sur le disque de stockage, et attribution fluide en un clic.
4. **Scanner de Partitions Papier Haute Définition** : Numérisation directe depuis le pupitre avec caméra ou galerie, filtres d'amélioration N&B haute visibilité et compilation PDF multi-pages immédiate.
5. **Gestion Puissante des Setlists avec Dérouleur Live** : Enchaînement continu automatique entre morceaux, duplication instantanée (`⧉`), profil de pédalier dédié par setlist, et volet scénique rétractable avec centrage automatique sur le morceau en cours.
6. **Partage P2P sans fil en Wi-Fi Direct & Hotspot (Sans Internet)** : Échange direct de tablette à tablette en coulisses sans box ni routeur, transmission complète avec annotations et fichiers audio, et mode Leader avec QR Code.
7. **Prise en Charge Totale des Pédales Bluetooth / Tourne-Pages & MIDI** : Compatibilité universelle (AirTurn, PageFlip, Donner, Joyo, contrôleurs MIDI USB/Bluetooth...) avec apprentissage direct et protection anti-rebond.
8. **Atelier d'Annotations Musicales & Bibliothèque de Stickers (+100 symboles)** : Surligneur fluo biseauté translucide, crayon fin/opaque, texte libre, réglette tactile de taille, plus de 100 stickers classés (doigtés, nuances, reprises, respirations) et historique Undo/Redo illimité.
9. **Métronome Haute Précision à Dérive Nulle** : Horloge temps-réel régulée thread-safe (`Stopwatch` + `SpinWait`), son Android basse latence (`SoundPool`), pulsation LED synchronisée et coupure du son à la volée.
10. **Lecteur Audio Synchronisé & Atelier d'Assemblage PDF** : Pistes d'accompagnement rattachées (MP3, WAV, AAC, FLAC), atelier complet pour réordonner, pivoter, dupliquer ou insérer des pages blanches dans vos PDF.
11. **Classification Dynamique & Filtrage Multi-Étiquettes (Tags)** : Pastilles colorées personnalisables, recherche instantanée par titre ou compositeur, et filtrage croisé rapide.

---

## 1.3 Prérequis Système & Matériels

| Composant                  | Prérequis Minimum                        | Recommandé pour la Scène                                                               |
|:-------------------------- |:---------------------------------------- |:-------------------------------------------------------------------------------------- |
| **Système d'exploitation** | **Android 12.0** (API 31) ou supérieur   | **Android 13 / 14 / 15 / 16** (Target SDK 36)                                          |
| **Alternative Desktop**    | **Windows 10** (build 19041+)            | **Windows 11** avec écran tactile ou stylet                                            |
| **Écran & Affichage**      | Écran 8 pouces tactile                   | **Tablette 10.5 à 13.3 pouces** (haute définition, ratio 4:3 ou 16:10)                 |
| **Stockage**               | 200 Mo d'espace libre pour l'application | 4 Go+ selon l'envergure de votre bibliothèque PDF/Audio                                |
| **Mémoire Vive (RAM)**     | 3 Go de RAM                              | 4 Go à 8 Go de RAM                                                                     |
| **Contrôleurs Pédalier**   | Écran tactile                            | **Pédalier Bluetooth HID** (AirTurn, PageFlip, Joyo, Donner...) ou **Contrôleur MIDI** |
| **Connexion Réseau**       | Aucune connexion Internet requise        | Carte Wi-Fi active uniquement pour le partage direct P2P entre musiciens               |

---

## 1.4 Installation & Déploiement

### 📱 Pour Android

#### Méthode 1 : Installation via le Google Play Store (Recommandé)

C'est la méthode la plus simple, rapide et sécurisée pour installer et maintenir à jour **Music Score Manager** :

1. Ouvrez l'application **Google Play Store** sur votre tablette ou smartphone Android.
2. Recherchez **Music Score Manager** (par *Audiothor*) ou accédez directement à la fiche du store :  
   👉 [**Music Score Manager sur Google Play Store**](https://play.google.com/store/apps/details?id=com.audiothor.musicscoremanager)
3. Appuyez sur **Installer**.
4. L'application est installée en quelques secondes et recevra automatiquement toutes les futures mises à jour officielles.

#### Méthode 2 : Installation Manuelle via le Package APK (Hors-Ligne)

Pour les musiciens ne disposant pas des services Google ou souhaitant une installation autonome hors-ligne :

1. Téléchargez la dernière version du fichier APK signé (`MusicScoreManager-vX.Y.Z.apk`) depuis les [Releases officielles sur GitHub](https://github.com/Audiothor/MusicScoreManager/releases).
2. Sur votre tablette ou smartphone Android, autorisez l'installation d'applications provenant de sources inconnues pour votre navigateur ou explorateur de fichiers (*Paramètres > Sécurité > Installer applications inconnues*).
3. Ouvrez le fichier APK téléchargé et validez l'installation.
4. Au premier lancement, accordez les permissions requises pour l'accès aux fichiers multimédias, le Bluetooth (pour les pédaliers) et la détection d'appareils locaux (pour le Wi-Fi Direct).

---

### 💻 Pour Windows (PC, Portables & Tablettes Surface)

**Music Score Manager** fonctionne nativement sur **Windows 10** (build 19041+) et **Windows 11** avec support complet des écrans tactiles, du stylet, de la souris et des raccourcis clavier :

#### Méthode 1 : Téléchargement Direct de la Version Windows

1. Rendez-vous sur les [Releases GitHub](https://github.com/Audiothor/MusicScoreManager/releases) et téléchargez la dernière archive Windows (ex. `MusicScoreManager-Windows-vX.Y.Z.zip` ou l'exécutable d'installation).
2. Extrayez le contenu du fichier ZIP dans le dossier de votre choix (par exemple dans `C:\Programmes\MusicScoreManager` ou dans votre dossier utilisateur).
3. Double-cliquez sur `MusicScoreManager.exe` pour lancer l'application.  
   *(Optionnel : faites un clic droit sur l'exécutable pour créer un raccourci sur le Bureau ou l'épingler à la Barre des tâches).*
4. **Remarque Windows SmartScreen** : Si un écran bleu « Windows a protégé votre ordinateur » s'affiche au premier démarrage, cliquez sur **« Informations complémentaires »** puis sur le bouton **« Exécuter quand même »**.

> **ℹ️ Compatibilité & spécificités de la version Windows :**  
> La version Windows propose l'essentiel complet de Music Score Manager (bibliothèque, dossiers, étiquettes, visualiseur PDF 1 & 2 pages, annotations, métronome, lecteur audio multi-pistes, enregistreur de prises micro, setlists, exports `.msmscore`/`.msmsetlist`, sauvegardes `.zip`, atelier PDF et partage Wi-Fi sur réseau local en autorisant le pare-feu Windows).  
> **Deux fonctions restent pour l'instant réservées à Android** (et sont clairement indiquées comme telles dans l'interface Windows) :
> - L'**écoute microphone en direct de l'accordeur** *(le diapason de référence `🔊` reste pleinement fonctionnel sous Windows)*.
> - Le pilotage par **pédaliers Bluetooth HID / contrôleurs MIDI**.
> *(Pour le Scanner papier sur PC sans caméra, utilisez le bouton « Choisir une image ».)*

---

### 🛠️ Pour les Développeurs : Compilation depuis les Sources (.NET MAUI)

Pour les développeurs souhaitant compiler et personnaliser l'application pour Android ou Windows :

1. Installez le **SDK .NET 10** et les charges de travail .NET MAUI :
   
   ```powershell
   dotnet workload install maui
   dotnet workload install maui-android
   dotnet workload install maui-windows
   ```

2. Clonez le dépôt Git officiel :
   
   ```powershell
   git clone https://github.com/Audiothor/MusicScoreManager.git
   cd MusicScoreManager
   ```

3. Compilez selon la cible souhaitée :
   
   ```powershell
   # Pour Android : exécution directe sur tablette Android connectée en USB
   dotnet build -t:Run -f net10.0-android
   
   # Pour Android : génération du package Release APK signé
   dotnet publish -f net10.0-android -c Release
   
   # Pour Windows : compilation de la version exécutable Windows
   dotnet build -f net10.0-windows10.0.19041.0 -c Release
   
   # Pour Windows : publication du binaire complet autonome
   dotnet publish -f net10.0-windows10.0.19041.0 -c Release
   ```

---

### ***Contribution / Disclamer***

- L'application a évolué et continue d'évoluer d'après les remarques des musiciens.
  Elle n'est évidement pas parfaite et vous pouvez soumettre des propositions, bugs ou remarques sur Github !
  Merci !
  

- L'application a été développée avec mes connaissances en C# et Python mais aussi avec l'aide de l'IA Gemini sans laquelle je n'aurais pu réaliser ce projet de manière aussi aboutie et avec autant de fonctionnalités.
  Outils de dev : Visual Studio Code + Antigravity IDE + Python 3.13

- Le code de l'application est totalement transparent et accessible sous Github

- L'application est garantie qu'aucune information n'est collectée.
  Elle est sans publicité, sans limitation et totalement gratuite.
