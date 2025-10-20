# FactorioMod_RCON

Test Factorio RCON

## Le principe

Le mod ajoute des commandes dans Factorio pour les interrogations.

Le `rcon.print( message )` retourne le resultat

https://lua-api.factorio.com/latest/classes/LuaRCON.html

Le test consiste à demander le contenu d'une recette.

Charge au Dev de formater le retour et les commandes nécessaires.

Il doit être mossible de réagir aux événements du jeu.

Le client en C# sert à tester les commandes

## Configuration Factorio

Editer le fichier `Factorio_Dir\config\config.ini`

Renseigner le socket et le password

```
; Socket to host RCON on when lauching MP server from the menu.
local-rcon-socket=127.0.0.1:55001

; Password for RCON when launching MP server from the menu.
local-rcon-password=test
```

## Ajouter le mod dans Factorio

Le plus simple est d'utilisé un lien symbolique

Sous windows exécuter la ligne de command ci dessous dans le dossier `Factorio_Dir\mods`

```
mklink /J HelfimaRCON_1.0.0 D:\Workspaces\HelfimaRCON\src
```

## Test

Attention l'outil est sensible au crash :)

Démarrer une partie multi-joueur dans Factorio en oubliant pas d'activer le mod

Ouvrir le projet `D:\Workspaces\FactorioMod_RCON\client\FactorioRCon.sln` dans Visual Studio

* Exécuter le projet
* Faire Connect
* Exécuter la commande `/get_recipe wooden-chest`
* Faire Disconnect

![client-1.png](/client/client-1.png)