# ValheimRcon - Available Commands

This document contains a complete description of all available RCON commands for the ValheimRcon mod.

Run `list` to see all commands with a short description, and `<command> -help` to see detailed usage of a specific command.

---

## Player Management Commands

### kick
Kicks a player from the server  
**Usage:** `kick <playername or steamid>`  
```
kick PlayerName
kick 76561198000000000
```

### banSteamId
Bans a player by their Steam ID  
**Usage:** `banSteamId <steamid>`  
```
banSteamId 76561198000000000
```

### ban
Bans a player by their name or Steam ID  
**Usage:** `ban <playername or steamid>`  
```
ban PlayerName
ban 76561198000000000
```

### unban
Unbans a player from the server  
**Usage:** `unban <playername or steamid>`  
```
unban PlayerName
```

### addAdmin
Adds a player to the admin list  
**Usage:** `addAdmin <steamid>`  
```
addAdmin 76561198000000000
```

### removeAdmin
Removes a player from the admin list  
**Usage:** `removeAdmin <steamid>`  
```
removeAdmin 76561198000000000
```

### addPermitted
Adds a player to the permitted list  
**Usage:** `addPermitted <steamid>`  
```
addPermitted 76561198000000000
```

### removePermitted
Removes a player from the permitted list  
**Usage:** `removePermitted <steamid>`  
```
removePermitted 76561198000000000
```

### adminlist
Shows the list of server administrators  
**Usage:** `adminlist`

### banlist
Shows the list of banned players  
**Usage:** `banlist`

### permitted
Shows the list of permitted players  
**Usage:** `permitted`

### disconnectAll
Disconnects all connected players from the server  
**Usage:** `disconnectAll` 

---

## Player Interaction Commands

### give
Gives an item to a player  
**Usage:** `give <steamid> <item_name> [options]`

**Options:**
- `-count <count>` - number of items to give (default: 1)
- `-quality <quality>` - item quality level (default: 1)
- `-variant <variant>` - item variant (default: 0)
- `-durability <durability>` - item durability value (default: maximum durability for the quality level)
- `-data <key> <value>` - custom data for the item
- `-crafter <name>` - crafter name shown on the item (default: server name), use quotes for names with spaces
- `-crafter-id <id>` - crafter player ID (default: -1)
- `-nocrafter` - removes crafter information from the item

```
give 76561198000000000 SwordBlackmetal
give 76561198000000000 SwordBlackmetal -count 5 -quality 4
give 76561198000000000 ShieldWood -quality 3 -variant 1
give 76561198000000000 OnionSoup -count 10 -data org.bepinex.plugins.cooking#Cooking.Cooking+CookingSkill 099 // gives 10 Onion Soups with 99 Cooking Skill
give 76561198000000000 SwordIron -nocrafter // gives item without crafter information
give 76561198000000000 SwordIron -crafter "Old Smith" -crafter-id 12345
give 76561198000000000 SwordIron -quality 3 -durability 50 // gives item with custom durability
```

### heal
Heals a player to a specified health value  
**Usage:** `heal <steamid> <value>`  
```
heal 76561198000000000 100
```

### damage
Damages a player by a specified amount  
**Usage:** `damage <steamid> <amount>`  
```
damage 76561198000000000 50
```

### teleport
Teleports a player to a specified position  
**Usage:** `teleport <steamid> <x> <y> <z>`  
```
teleport 76561198000000000 100 50 200
```

### findPlayer
Finds a player and shows their details  
**Usage:** `findPlayer <playername or steamid>`  
```
findPlayer PlayerName
```

### players
Shows all online players with their positions and zones  
**Usage:** `players`

---

## Object Management Commands

### spawn
Creates the specified number of objects at the given position  
**Usage:** `spawn <prefabName> <x> <y> <z> [options]`

**Options:**
- `-count` or `-c <count>` - number of objects to spawn (default: 1)
- `-level` or `-l <level>` - object level (default: 0)
- `-tag` or `-t <tag>` - tag for the object
- `-rotation` or `-rot <x> <y> <z>` - object rotation
- `-radius` or `-rad <radius>` - spawn radius for random placement
- `-tamed` - tame spawned creatures

```
spawn Boar 90 31 90 -count 3 -level 4 -tamed
spawn Rock 100 50 200 -count 5 -radius 10
```

### findObjects
Finds objects matching the provided search criteria (at least one criteria must be provided)  
**Usage:** `findObjects [options]`

**Options:**
- `-near <x> <y> <z> <radius>` - limit search to a radius around position
- `-prefab <prefab>` - search by object type
- `-creator <creator_id>` - search by creator ID (character ID, not Steam ID)
- `-id <id:userid>` - search by specific object ID
- `-tag <tag>` - search by tag
- `-tag-old <tag>` - search by old tag key (before 1.3.1)

```
findObjects -prefab Boar
findObjects -creator 193029
findObjects -tag my_tag
findObjects -near 100 50 200 50 -prefab Boar
findObjects -tag-old battle_boars
```

### deleteObjects
Deletes objects matching the provided search criteria (at least one criteria must be provided)  
**Usage:** `deleteObjects [options]`

**Options:**
- `-creator <creator_id>` - delete by creator ID
- `-id <id:userid>` - delete by specific object ID
- `-tag <tag>` - delete by tag
- `-tag-old <tag>` - delete by old tag key (before 1.3.1)
 - `-force` - bypass safety checks and force deletion

```
deleteObjects -creator 193029
deleteObjects -id 12345:67890
deleteObjects -tag temp_objects
deleteObjects -id 12345:67890 -force
```

### countObjects
Counts objects in the world grouped by prefab or by zone, largest groups first  
**Usage:** `countObjects <criteria> [options]`

**Criteria** (at least one, objects must match all of them):
- `-near <x> <y> <z> <radius>` - within a radius around a position
- `-zone <x> <y>` - in a zone
- `-prefab <prefab>` - by prefab name
- `-creator <creator_id>` - built by a player (character ID, not Steam ID)
- `-id <id:userid>` - by object ID
- `-tag <tag>` - by tag
- `-tag-old <tag>` - by old tag key (before 1.3.1)

**Options:**
- `-zones` - group by zone instead of prefab

```
countObjects -near 100 50 200 100
countObjects -prefab Wood -zones
countObjects -creator 193029
```

### modifyObject
Modifies properties of a persistent object.  
**Usage:** `modifyObject <id:userid> [options]`

**Options:**
- `-position <x> <y> <z>` - set object position
- `-rotation <x> <y> <z>` - set object rotation
- `-health <value>` - set object health (if applicable)
- `-tag <tag>` - set custom tag for the object
- `-force` - bypass ownership and modification safety checks

Notes:
- The command will refuse to modify non-persistent objects (completely controlled by players).
- By default the command will not modify objects owned by online players or protected by the server; use `-force` to override these checks.
- Changes to position, rotation or health of objects currently owned by players may not be immediately visible to those players.

```
modifyObject 12345:67890 -position 100 50 200 -rotation 0 90 0
modifyObject 12345:67890 -health 250
modifyObject 12345:67890 -tag my_new_tag
modifyObject 12345:67890 -position 100 50 200 -force
```

### findLocation
Finds locations in the world by name  
**Usage:** `findLocation <name> [options]`

**Options:**
- `-exact` - match the whole name only (by default any location whose name contains the text is found)
- `-near <x> <z> <radius>` - only locations within a radius around a point, sorted by distance
- `-placed` - only locations that are already generated

```
findLocation Vendor_BlackForest
findLocation crypt -near 0 0 2000 -placed
```

### prefabs
Lists prefabs filtered by name and type  
**Usage:** `prefabs [options]`

**Options:**
- `-name <text>` - prefab name or in-game name contains the text
- `-exact` - with `-name`, match the whole name only
- `-item`, `-character`, `-piece`, `-pickable`, `-container`, `-destructible`, `-aoe`, `-projectile` - prefab types, can be combined (a prefab matching any of them is shown)
- `-type <itemType>` - item type, e.g. Helmet or OneHandedWeapon

```
prefabs -name sword -item
prefabs -name "iron sword"
prefabs -item -type Helmet
prefabs -character -name troll
```

---

## Chat and Message Commands

### say
Sends a message to the chat as a shout  
**Usage:** `say <message>`  
```
say Hello everyone!
```

### showMessage
Displays a message in the center of the screen for all players  
**Usage:** `showMessage <message>`  
```
showMessage Server restart in 5 minutes!
```

### ping
Sends a ping message to all players at the specified coordinates  
**Usage:** `ping <x> <y> <z>`  
```
ping 100 50 200
```

### whisper
Sends a private chat message to an online player, only this player sees it  
**Usage:** `whisper <player> <message>`

- `<player>` - player name or Steam ID

```
whisper PlayerName Please move your base away from the spawn
```

---

## Container Management Commands

### showContainer
Shows inventory contents of a container by object ID  
**Usage:** `showContainer <id:userid>`  
```
showContainer 12345:67890
```

### addItemToContainer
Adds an item to a container's inventory  
**Usage:** `addItemToContainer <id:userid> <item_name> [options]`

**Options:**
- `-count <count>` - number of items to add (default: 1)
- `-quality <quality>` - item quality level (default: 1)
- `-variant <variant>` - item variant
- `-durability <durability>` - item durability value (default: maximum durability for the quality level)
- `-data <key> <value>` - custom data key-value pair
- `-crafter <name>` - crafter name shown on the item (default: server name), use quotes for names with spaces
- `-crafter-id <id>` - crafter player ID (default: -1)
- `-nocrafter` - don't set crafter info
- `-force` - bypass ownership checks when container is not in use

**Notes:**
- The command will refuse to modify containers that are currently in use.
- By default the command will not modify containers owned by online players; use `-force` to override this check (only works when container is not in use).

```
addItemToContainer 12345:67890 SwordIron -count 1 -quality 3
addItemToContainer 12345:67890 Wood -count 50
addItemToContainer 12345:67890 ShieldWood -variant 1 -nocrafter
addItemToContainer 12345:67890 Wood -count 10 -force
addItemToContainer 12345:67890 SwordIron -quality 3 -durability 50
addItemToContainer 12345:67890 SwordIron -crafter "Old Smith"
```

### removeItemFromContainer
Removes an item from a container's inventory  
**Usage:** `removeItemFromContainer <id:userid> [options]`

**Options:**
- `-index <index>` - remove item by index (recommended when multiple items with the same name exist)
- `-item <name>` - remove item by name
- `-count <count>` - number of items to remove (default: 1)
- `-force` - bypass ownership checks when container is not in use

**Notes:**
- **It is recommended to use `-index` instead of `-item`** to avoid ambiguity when multiple items with the same name exist in the container.
- Use `showContainer` to see item indices.
- Either `-index` or `-item` must be specified (but not both).
- The command will refuse to modify containers that are currently in use.
- By default the command will not modify containers owned by online players; use `-force` to override this check (only works when container is not in use).

```
removeItemFromContainer 12345:67890 -index 0
removeItemFromContainer 12345:67890 -index 2 -count 5
removeItemFromContainer 12345:67890 -item Wood -count 10
removeItemFromContainer 12345:67890 -item Wood -count 5 -force
```

### clearContainer
Clears all items from a container's inventory  
**Usage:** `clearContainer <id:userid> [options]`

**Options:**
- `-force` - bypass ownership checks when container is not in use

**Notes:**
- The command will refuse to modify containers that are currently in use.
- By default the command will not modify containers owned by online players; use `-force` to override this check (only works when container is not in use).

```
clearContainer 12345:67890
clearContainer 12345:67890 -force
```

---

## Random Events Commands

Commands for controlling Valheim's random event system.

### eventsList
Prints all available random events  
**Usage:** `eventsList`


### startEvent
Starts a random event at the specified position  
**Usage:** `startEvent <event_name> <x> <y> <z>`  
```
startEvent Bats 100 50 200
```

### stopEvent
Stops the currently active random event  
**Usage:** `stopEvent`  

### currentEvent
Displays the currently active random event  
**Usage:** `currentEvent` 

---

## Persistent Events Commands

Persistent events are long-lasting world areas with their own position and radius, several of them can be active at once.

### persistentEvents
Shows available persistent events (how many can be active at once and their duration) and active events with their id, position, zone, radius and time left  
**Usage:** `persistentEvents`

### startPersistentEvent
Starts a persistent event  
**Usage:** `startPersistentEvent <name>`

**Notes:**
- The game picks a suitable place for the event by itself, the position cannot be set.
- The event is not started if the limit of active events of this type is reached or no place is found.
- Objects the event creates in the world stay there after the event is stopped.

```
startPersistentEvent jotun_invasion
```

### stopPersistentEvent
Stops an active persistent event by its id from `persistentEvents`  
**Usage:** `stopPersistentEvent <id>`

```
stopPersistentEvent 3
```

---

## Server Commands

### serverStats
Shows server statistics including player count, FPS, memory usage, and world information  
**Usage:** `serverStats`

### time
Shows current server time and day  
**Usage:** `time`

### save
Saves the current world state  
**Usage:** `save`

### worldInfo
Shows information about a point of the world  
**Usage:** `worldInfo <x> <z>`

Shows the zone and distance from the world center, biome (and whether the point is on the biome edge), biome sector and its modifiers, terrain height from world generation (player terrain changes are not included) and water level, whether the zone is generated, the location in this zone and an active persistent event at the point.

```
worldInfo 1200 -350
```

### logs
Gets the last lines of the server log and attaches the full log file  
**Usage:** `logs [options]`

**Options:**
- `-lines <number>` - number of last lines to show (default: 10)

```
logs
logs -lines 50
```

### consoleCommand
Executes a console command on the server  
**Usage:** `consoleCommand <command>`  

---

## Global Key Commands

### addGlobalKey
Adds a global key, optionally with a value  
**Usage:** `addGlobalKey <key> [value]`

**Notes:**
- The key is applied on the server and sent to all online players right away.
- Setting a key that already exists replaces its value.
- World modifier keys (`playerdamage`, `nomap` etc.) are also saved to the world settings and kept after restart.

```
addGlobalKey defeated_bonemass
addGlobalKey playerdamage 70
addGlobalKey nomap
```

### removeGlobalKey
Removes a global key by name, the value is not needed  
**Usage:** `removeGlobalKey <key>`

**Notes:**
- The change is sent to all online players right away.
- World modifier keys are also removed from the world settings.

```
removeGlobalKey defeated_bonemass
removeGlobalKey playerdamage
```

### globalKeys
Shows all active global keys with their values and the world modifier keys saved in the world settings  
**Usage:** `globalKeys [options]`

**Options:**
- `-detailed` - also show each key value separately and the known key types

---

## World Modifier Commands

### worldModifiers
Shows the current world preset, the value of each modifier with its possible values, toggles and available presets  
**Usage:** `worldModifiers`

### setWorldPreset
Applies a world modifier preset  
**Usage:** `setWorldPreset <preset>`

Available presets: Easy, Hard, Hardcore, Casual, Hammer, Immersive

**Notes:**
- All world modifiers and toggles are reset before the preset is applied.

```
setWorldPreset hard
```

### setWorldModifier
Changes one world modifier  
**Usage:** `setWorldModifier <modifier> <value>`

**Modifiers and values:**
- `Combat` - VeryEasy, Easy, Default, Hard, VeryHard
- `DeathPenalty` - Casual, VeryEasy, Easy, Default, Hard, Hardcore
- `Resources` - MuchLess, Less, Default, More, MuchMore, Most
- `Raids` - None, MuchLess, Less, Default, More, MuchMore
- `Portals` - Casual, Default, Hard, VeryHard

**Notes:**
- Other modifiers keep their values.
- Toggles such as `nomap` or `passivemobs` are turned on and off with `addGlobalKey` and `removeGlobalKey`.

```
setWorldModifier combat hard
setWorldModifier raids none
```

### resetWorldModifiers
Resets all world modifiers to default  
**Usage:** `resetWorldModifiers`

**Notes:**
- Removes all world modifier keys, toggles and the preset key.
- Progression keys like `defeated_eikthyr` are not affected.

---

## Notes

1. **Steam ID** - unique player identifier in Steam (64-bit number)
2. **Creator ID** - unique character identifier on the server (not Steam ID), visible on objects built by the player
3. **Prefabs** - object names in the game (e.g., Boar, Rock, SwordBlackmetal). See [complete list of Valheim prefabs](https://valheim-modding.github.io/Jotunn/data/prefabs/overview.html)
4. **Specific Object ID** - consists of `id:userid` (colon-separated). `userid` can be negative. Visible on objects found through `findObjects`
5. **Coordinates** - position in Valheim world (x, y, z)
6. **Tags** - custom labels for objects
7. **Global Keys** - game system flags (e.g., defeated_bonemass)