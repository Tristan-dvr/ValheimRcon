### 2.0.0
- `list` now shows only a short description of each command, sorted by name, so the whole list fits in the RCON client
- Added `-help` to every command: `<command> -help` shows detailed usage with all arguments, options and examples
- Unknown commands now suggest using `list`
- Removed the `-tag-old <tag>` option of `findObjects` for tags set before version 1.3.1
- `addGlobalKey` and `removeGlobalKey` now apply changes to all online players right away, and keys with values are supported (`addGlobalKey playerdamage 70`)
- `globalKeys` now lists all active keys with their values and the world modifier keys saved in the world settings, add `-detailed` to see each value separately
- Added `worldModifiers`, `setWorldPreset`, `setWorldModifier` and `resetWorldModifiers` commands to view and change world modifiers and presets
- Added `findLocation` command to find locations by name, optionally near a point or only generated ones
- Added `prefabs` command to list prefabs by name (prefab or in-game name) and type
- Added `countObjects` command to count objects in the world by prefab or by zone, with the same search criteria as `findObjects`
- Added `persistentEvents`, `startPersistentEvent` and `stopPersistentEvent` commands to view, start and stop persistent world events
- Added `whisper` command to send a private chat message to one player
- Added `worldInfo` command to see biome, terrain height, zone, location and active event at any point of the world
- Added `-crafter <name>` and `-crafter-id <id>` options to `give` and `addItemToContainer` to set who crafted the item, use quotes for names with spaces
- Breaking changes for mod developers, custom commands built for 1.x must be updated and rebuilt:
    - `IRconCommand` now has a `Usage` property, commands that implement `IRconCommand` directly must add it (commands based on `RconCommand` are not affected)
    - `ISearchCriteria` is now generic, use `ISearchCriteria<ZDO>`

### 1.6.5
- Fixed `logs -lines <number>` being ignored and always showing the default 10 lines

### 1.6.4
- Fixed items added with `addItemToContainer` disappearing from the container
- `logs` command now shows the last 10 lines by default (was 5)
- Fixed `logs -lines <number>` showing one extra line

### 1.6.3
- Added a Discord webhook name setting so you can customize the bot display name, or leave it empty to keep the webhook's default name and avatar

### 1.6.2
- Fixed container inventory commands (show/add/remove/clear) after the latest Valheim update
- Fixed item names on item stands and armor stands in object info
- Fixed item quality when spawning items with `-level`

### 1.6.1
- Fixed an error when players connect to the server

### 1.6.0
- Fixed compatibility with new game version

### 1.5.1
- Added `-zone <x> <y>` parameter to `findObjects` and `deleteObjects` commands for searching/deleting objects by zone coordinates
- Added `-prefab <prefab name>` option to `modifyObject` command to change object prefab
- Added `-detailed` flag to `findObjects` command to show/hide detailed object information (like rotation, support, extra item information etc.)
- Fixed an issue when sending large files to Discord (could occur when using -findObjects if more than 100k objects were found and the file size exceeded 10mb, which exceeds Discord's file upload limit)
    - Such files are now not sent to Discord and are instead saved to disk on the server
- Improved object information display with better formatting and type-specific details
- Enhanced ZDO info system:
	- More detailed and structured object information display
	- For mod developers, the ability to add custom object information providers has been added. These will be used everywhere object information is displayed (e.g. findObjects, deleteObjects, etc.) - `ZDOInfoUtil.RegisterInfoProvider()`

### 1.5.0
- Added security improvements:
	- IP address filtering with CIDR mask support (whitelist/blacklist)
		- Configure allowed/blocked IP addresses or IP ranges using CIDR notation
		- Whitelist: if empty, all IPs allowed (except blacklisted)
		- Blacklist: always blocks specified IPs/ranges (takes priority over whitelist)
	- Security incident logging to Discord
		- Reports failed login attempts, unauthorized access, IP filter rejections, and other security events
		- Configurable webhook URL and message prefix for security reports
	- Empty password protection: plugin is disabled if password is empty to prevent insecure configurations

### 1.4.1
- Added container inventory management commands:
  - `showContainer <id:userid>` - display inventory contents with item indices `[index]` for each item
  - `addItemToContainer <id:userid> <item_name> [options]` - add items to container
    - options: `-count <count>` `-quality <quality>` `-variant <variant>` `-data <key> <value>` `-nocrafter` `-durability <durability>` `-force`
    - Default durability is set to maximum for the specified quality level
  - `removeItemFromContainer <id:userid> [options]` - remove items from container
    - options: `-index <index>` (recommended) or `-item <name>`, `-count <count>`, `-force`
    - Use `-index` to precisely target items when multiple items with the same name exist
  - `clearContainer <id:userid> [options]` - clear container inventory
    - options: `-force`
- Added `-durability <durability>` option to `give` command
  - Default durability is set to maximum for the specified quality level
  - Use `-durability` to override the default value

### 1.4.0
- Changed custom object tag ZDO key to avoid conflict with portal tag (breaking: existing tagged objects created with older versions will not be found by tag)
- Removed `findObjectsNear` command; use `findObjects -near <x> <y> <z> <radius>` instead
- Expanded `findObjects` with `-near` filter to search within a radius around a position
- Added `-tag-old <tag>` to `findObjects` to search objects that use the old tag key
- Added `modifyObject` command to modify properties of persistent objects
  - Supports changing position, rotation, health and custom tag
  - Will not modify non-persistent objects or objects owned by online players unless `-force` is used to bypass safety checks
  - Note: changes to position, rotation or health of objects currently owned by players may not be immediately visible to those players
- Added `disconnectAll` command to disconnect all connected players from the server
- Added Random Events commands:
  - `eventsList` - list all available random events
  - `startEvent <event_name> <x> <y> <z>` - start a random event at the specified position
  - `stopEvent` - stop the currently active random event
  - `currentEvent` - show the currently active random event and position

### 1.3.0
- deleteObjects: added `-force` flag to bypass safety checks; use with extreme caution as it can delete critical game objects (zones, dungeons, player models)
- Simplified object id to `id:userid` format

### 1.2.2
- Fixed rcon packet size limit issue (huge thanks to **ourbob** for finding the issue)

### 1.2.1
- Improved give command

### 1.2.0
- Improved command execution result delivery to RCON clients and Discord
- Fixed errors when RCON clients disconnect (huge thanks to **ourbob** for finding and fixing the issue)
- Added deleteObjects command for removing objects by selected criteria
- Improved interface of some commands, added optional arguments

### 1.1.0
- Added new commands
    - to manage global keys
    - to show server time
    - to find objects by name and creator id and get their information
    - to execute Valheim console commands on the server
    - to get player information
    - to show all available commands

### 1.0.1 
- Fixed updating server time while no players online

### 1.0.0 
Public release