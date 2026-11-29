Music Score Manager ROADMAP :

Urgent bloquant ou bugs :
Aucun pour le moment

Faisables rapidement (fort impact, faible complexité) :

    Sauvegarde/Restauration Cloud via Android (SAF) : Export/import d'un .zip via le sélecteur natif Android (compatible Google Drive, pCloud, USB) tout en gardant le statut « 100 % local / zéro collecte ».
    -> RETENU

    Liens de saut de page (Da Capo, Coda) : Ajout de pastilles cliquables entre deux pages via votre base SQLite existante (↩ D.S. ou ⊕ Coda pointant vers la page cible en un tap).
    -> RETENU

    Recadrage automatique des marges blanches (Auto-Crop) : Détection automatique de la zone utile non-blanche du PDF (avec ajustement manuel si souhaité, mémorisé par partition sans altérer l'original) pour agrandir les portées sur tablette.
    -> A CONFIRMER l'utilité suivant retours des utilisateurs

    Pilotage MIDI (Program Change) : Envoi d'un changement de programme vers un clavier ou multi-effets à l'ouverture d'une partition via l'API native Android.Media.Midi.
    -> RETENU : à voir l'intérêt et comment mettre en œuvre simplement

    Boucle A–B & Ralentisseur de vitesse sans changer la tonalité (Lecteur Audio) : Sélecteur de vitesse (0.5x, 0.75x, 0.85x, 1.0x, 1.15x via MediaElement.Speed avec conservation de la hauteur) et boutons [A et B] dans le lecteur audio pour boucler un passage précis en répétition.
    -> A STATUER

    Filtres d'affichage Scène (Mode Nuit, Sépia & Contraste renforcé) : Sélecteur rapide appliquant un rendu non destructif à la volée : Original, Papier ivoire / Sépia, Mode Nuit / Scène (fond noir, portées/notes blanches sans éblouissement) et Contraste renforcé pour les scans pâles.
    -> A STATUER

Plus complexes (chantiers lourds ou bloquants) :

    Demi-tours de page (Half-page turns) : Refonte du lecteur pour afficher simultanément la moitié haute de la page suivante en haut et la moitié basse de la page actuelle en bas (séparées par une fine ligne bleue) et recalibrer le placement des annotations.
    -> A ETUDIER : si les utilisateurs sont fortement demandeurs

    Portage Windows : Réécriture nécessaire de toutes les briques liées au matériel Android (Wi-Fi Direct P2P, scanner caméra, gestion des fichiers).
    -> A ETUDIER : actuellement une partie de l'application fonctionne complètement sous Windows.

    Synchronisation Cloud temps réel : Gestion complexe des conflits de fusion SQLite/PDF hors ligne et obligation de modifier la déclaration de confidentialité Google Play.
    -> NON RETENU POUR LE MOMENT : les utilisateurs préfèrent avoir une solution locale