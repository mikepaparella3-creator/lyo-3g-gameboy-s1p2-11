# Organisation du projet

Tout ce qui est créé spécifiquement pour le jeu doit être rangé dans `Assets/_Game`.
Les packs importés restent dans leurs dossiers d'origine afin de séparer clairement le contenu du jeu des dépendances externes.

## Dossiers principaux

- `Animations` : contrôleurs et overrides propres au jeu.
- `Data` : configurations de salles, tables de loot et définitions d'armes.
- `Materials` : matériaux créés pour le jeu.
- `Prefabs/Player` : prefab principal du joueur.
- `Prefabs/Enemies` : prefabs des ennemis jouables.
- `Prefabs/Items/Weapons` : prefabs visuels des armes.
- `Prefabs/Items/Projectiles` : flèches et projectiles ennemis.
- `Prefabs/Items/Pickups` : objets ramassables, dont les potions.
- `Scenes` : scènes du jeu. `Level.unity` est la scène principale.
- `Scripts` : code de gameplay.
- `Scripts/DungeonGeneration` : génération, salles, corridors, spawners et éléments du donjon.
- `Settings` : réglages URP et profils de rendu.

## Règles simples

1. Ne jamais déplacer ou supprimer un asset Unity sans son fichier `.meta`.
2. Ne pas ajouter de nouveau code de jeu directement à la racine de `Assets`.
3. Ne pas modifier les packs tiers si une surcharge dans `_Game` suffit.
4. Placer les nouveaux prefabs de gameplay dans `_Game/Prefabs` et leurs données dans `_Game/Data`.
5. Vérifier `Level.unity` et la compilation après chaque déplacement important.
