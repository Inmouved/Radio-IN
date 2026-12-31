# Radio IN

L’application officielle pour écouter **Radio IN en direct**, consulter les derniers titres diffusés et demander vos morceaux depuis un lecteur compact.

**[Écouter la radio dans le navigateur](https://radio-in.duckdns.org/public/radio_in)** · **[Téléchargements et notes de version](https://github.com/Inmouved/Radio-IN/releases)** · **[Signaler un problème](https://github.com/Inmouved/Radio-IN/issues/new)**

## Télécharger

| Plateforme | Version et disponibilité |
| --- | --- |
| **Windows** | **1.1 stable** disponible — installateur ou version portable |
| **Android** | **Bêta 1.3.1 Android** disponible — APK universel (Android 8+) |

### Android — Bêta 1.3.1

- **[Télécharger l’APK Android](https://github.com/Inmouved/Radio-IN/releases/download/android-v1.3.1-beta/RadioIN-Beta-1.3.1-Android.apk)**
- **[Vérifier le fichier téléchargé (SHA-256)](https://github.com/Inmouved/Radio-IN/releases/download/android-v1.3.1-beta/RadioIN-Beta-1.3.1-Android.apk.sha256)**
- **[Lire les notes du correctif et les instructions d’installation](https://github.com/Inmouved/Radio-IN/releases/tag/android-v1.3.1-beta)**
- **[Consulter le code source Android](android/README.md)**

Android Auto avec direct, file des titres à venir, favoris, demandes de titres, ajout aux favoris, commandes vocales et messages de reconnexion. L’application propose aussi la reprise après perte réseau, l’économie de données pour les pochettes, la gestion des interruptions audio et un widget d’accueil. Installation hors Google Play, compatible Android 8.0 ou supérieur sur appareils 32 et 64 bits. Android Auto nécessite Android 9 ou supérieur.

### Windows — 1.1

- **[Télécharger l’installateur Windows (.exe)](https://github.com/Inmouved/Radio-IN/releases/download/windows-v2.1.0/RadioIN-1.1-Setup.exe)**
- **[Télécharger la version portable (.zip)](https://github.com/Inmouved/Radio-IN/releases/download/windows-v2.1.0/RadioIN-1.1-Windows.zip)**
- **[Lire les notes de la version 1.1](https://github.com/Inmouved/Radio-IN/releases/tag/windows-v2.1.0)**
- **[Consulter le code source Windows](windows/README.md)**

**Configuration requise :** Windows 10 ou 11, 64 bits, avec .NET Framework 4.8 ou supérieur et une connexion Internet. Le moteur audio est inclus : VLC n’a pas besoin d’être installé.

## Fonctionnalités Windows

### Partager son écoute sur Discord

Le partage est **désactivé par défaut**. Ouvrez Discord sur le PC, autorisez le partage d’activité et lancez la lecture. Dans **⋯ → Paramètres → Discord**, choisissez **RADIO IN uniquement** ou **RADIO IN, titre, artiste et pochette**.

Le mode détaillé affiche aussi le nom de l’album ou « 🔴 En direct sur Radio IN » si le nom manque ou reprend le titre. Vos amis peuvent ouvrir le direct avec le bouton **Écouter Radio IN**. L’activité disparaît à l’arrêt de la lecture.

### Écouter et retrouver les titres

- Écoute du direct avec le titre, l’artiste et la pochette du morceau.
- Progression et temps restant quand la durée est connue, avec le prochain titre annoncé en modes Compact et Large. Ces deux options se règlent dans **Paramètres → Apparence**.
- Alerte facultative lorsqu’un favori apparaît dans la file, à activer dans **Paramètres → Notifications**.
- Recherche du morceau sur Spotify, YouTube Music ou Deezer depuis **⋯** ou par clic droit dans le catalogue et les dernières diffusions.
- Derniers titres diffusés par la station et historique personnel avec filtre de session, jusqu’à 1 000 écoutes conservées et recherche par titre, artiste ou date.
- File **À venir** : pochettes, artistes, demandes auditeur et horaires estimés, actualisés toutes les 15 secondes.
- Accès à **À venir** depuis le menu **⋯** et directement depuis les modes Compact et Large.
- Catalogue avec recherche et demandes de titres.
- **Mes demandes** avec suivi des demandes acceptées, heure estimée si disponible et alerte facultative lors de l’annonce dans la file.
- Le cœur et Ctrl+F ajoutent ou retirent le titre en cours dans les quatre modes. Les favoris proposent aussi la recherche, le tri et la copie du titre.
- Messages de confirmation, de refus et d’erreur de demande intégrés au lecteur.
- Export et import des favoris et des réglages.
- Sauvegardes automatiques des favoris : les 20 dernières copies sont conservées, avec restauration par fusion.
- Avertissement avant de redemander un titre déjà présent dans la file annoncée.

### Personnaliser le lecteur

Quatre modes d’affichage :

| Mode | Affichage |
| --- | --- |
| **Compact** | Lecteur et accès à l’historique et aux demandes |
| **Réduit** | Nom de la radio et titre diffusé ; commandes accessibles au survol et au clavier |
| **Large** | Lecteur, historique et catalogue de demandes affichés ensemble |
| **Pochette** | Grande couverture carrée avec commandes au survol et au clavier |

Six designs sont disponibles : **Actuel, Sombre, Flamme, Vert, Bleu et Auto**. Auto est le design par défaut lors d’une première installation.

L’opacité est réglable de **70 à 100 %**, avec trois tailles de titres et de listes et des animations normales, discrètes ou désactivées. Chaque mode mémorise sa position et le mode Compact adapte ses commandes à la largeur disponible.

Le lecteur propose également des transitions douces, des titres défilants, une animation discrète pendant l’écoute, un logo de remplacement lorsqu’une pochette manque et une option pour garder la fenêtre au premier plan.

### Garder le contrôle de l’écoute

- Pochette, titre, artiste et commandes de lecture dans le panneau multimédia Windows.
- Fondu au démarrage et à l’arrêt du direct. Le fondu et le panneau Windows se règlent dans **Paramètres → Écoute**.
- Réglage du volume à la position choisie dans la barre et bouton **Son/Muet**, avec conservation du volume.
- Indicateur de connexion : arrêté, chargement, connexion stable, muet ou reconnexion.
- Minuterie de sommeil personnalisable de **1 à 1 440 minutes**.
- Baisse progressive du volume avant l’arrêt : désactivée, 15, 30 ou 60 secondes.
- Reconnexion automatique avec compte à rebours et bouton **Réessayer maintenant**.
- Touches multimédias Lecture/Pause et Arrêt, avec option d’utilisation en arrière-plan.
- Réduction et recentrage de la fenêtre depuis l’icône près de l’horloge Windows.
- Notifications de changement de titre et options de lancement configurables.

Les demandes dépendent du catalogue et des règles de la radio. Une demande acceptée n’entraîne pas une lecture immédiate. Le délai observé est d’environ **10 à 15 minutes**, à titre indicatif. Les horaires de la file peuvent évoluer et toutes les demandes acceptées n’y figurent pas nécessairement déjà.

## Installer sur Windows

### Avec l’installateur

1. Fermez l’ancienne version de Radio IN si elle est ouverte.
2. Téléchargez **RadioIN-1.1-Setup.exe**.
3. Lancez le fichier et suivez l’assistant.
4. Ouvrez Radio IN depuis le menu Démarrer ou le raccourci choisi.

L’installation concerne votre compte Windows et ne demande pas de droits administrateur. Le raccourci Bureau est facultatif.

### En version portable

1. Téléchargez **RadioIN-1.1-Windows.zip**.
2. Extrayez **tout le contenu** dans un dossier accessible en écriture.
3. Lancez **RadioIN.exe** depuis ce dossier.

Conservez les fichiers DLL et le dossier `plugins` avec le programme. Ne lancez pas le lecteur directement depuis l’archive ZIP.

Pour télécharger l’application, choisissez les fichiers joints à la release. Les archives automatiques **Source code (zip)** et **Source code (tar.gz)** proposées par GitHub ne sont pas les versions portables du lecteur.

## Mettre à jour

Depuis la version 1.0, ouvrez **⋯ → Paramètres → Mises à jour**. Depuis la Bêta 1.4.1, ouvrez **⋯ → Mises à jour → Rechercher une mise à jour**.

La vérification au démarrage est activée par défaut et peut être désactivée. Le téléchargement laisse la radio jouer ; l’application vérifie le fichier avant de proposer son installation.

- **Version installée :** l’installateur EXE est privilégié.
- **Version portable à partir de la Bêta 1.2 :** les prochaines mises à jour peuvent utiliser le ZIP, avec copie de secours et restauration des fichiers remplacés si une erreur survient pendant l’opération.
- **Depuis la Bêta 1.1 :** utilisez l’installateur EXE.
- **Ancienne version sans recherche intégrée :** téléchargez la nouvelle version depuis les releases et installez-la manuellement.

Vos favoris et réglages sont conservés lors des mises à jour.

## Raccourcis clavier

| Raccourci | Action |
| --- | --- |
| `Ctrl + E` | Lecture / arrêt |
| `Ctrl + ↑` / `Ctrl + ↓` | Ajuster le volume |
| `Ctrl + M` | Passer au mode d’affichage suivant |
| `Ctrl + D` | Passer au design suivant |
| `Ctrl + F` | Ajouter ou retirer le titre en cours des favoris |
| `Ctrl + L` | Ouvrir les favoris |
| `Ctrl + H` | Ouvrir l’historique |
| `Ctrl + R` | Ouvrir les demandes de titres |
| `Ctrl + N` | Activer ou désactiver les notifications de titre |
| `Tab` | Afficher et parcourir les commandes en modes Réduit et Pochette |

Le bouton **−** réduit le lecteur près de l’horloge. Le bouton **×** ferme l’application et arrête le son.

## Favoris, réglages et diagnostic

Les données Windows sont conservées localement dans :

```text
%LOCALAPPDATA%\RadioIN
```

Ouvrez **⋯ → Paramètres → Sauvegardes** pour exporter ou importer une sauvegarde. La réinitialisation des réglages conserve les favoris.

Les journaux de diagnostic restent sur votre PC : aucun envoi automatique. **Menu ⋯ → À propos** permet de copier le diagnostic et d’ouvrir les dossiers utiles. La désinstallation Windows conserve les favoris et les réglages personnels.

## Signaler un problème ou proposer une idée

Ouvrez une **[issue GitHub](https://github.com/Inmouved/Radio-IN/issues/new)** en précisant :

- La version de Radio IN et votre version de Windows.
- Les étapes pour reproduire le problème.
- Le résultat attendu et ce qui se produit réellement.
- Une capture d’écran si elle aide à comprendre le problème.

Si vous joignez un journal, retirez les informations personnelles que vous ne souhaitez pas publier. Ne publiez jamais de mot de passe ni de clé API.

---

**Radio IN** · **[Écouter en ligne](https://radio-in.duckdns.org/public/radio_in)** · **[Toutes les versions](https://github.com/Inmouved/Radio-IN/releases)**
