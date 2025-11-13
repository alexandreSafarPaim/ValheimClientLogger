# ValheimClientLogger

A BepInEx client-side plugin for Valheim that detects and logs important gameplay events including player login/logout, mob kills, and skill level ups. Works in conjunction with a server-side mod to send events to webhook endpoints for external tracking and notifications.

## Features

- 🎮 **Player Login/Logout Tracking** - Detects when players join or leave the server
- ⚔️ **Mob Kill Logging** - Captures creature defeats with internal English names
- 📈 **Skill Level Up Detection** - Tracks skill progression (only logs integer level increases)
- 🌐 **Webhook Integration** - Works with server mod to forward events to external webhooks
- 🎯 **Clean Data** - All names use internal English identifiers (no localization keys)
- ⚡ **Lightweight** - Minimal performance impact, only logs significant events

## Requirements

- Valheim (latest version)
- [BepInEx 5.4.2202+](https://github.com/BepInEx/BepInEx)
- [ValheimServerLogger](https://github.com/alexandreSafarPaim/ValheimServerLogger) (server-side companion mod)

## Installation

### Via r2modman (Recommended)
1. Install [r2modman](https://github.com/ebkr/r2modmanPlus)
2. Search for "ValheimClientLogger"
3. Click Install
4. Launch the game through r2modman

### Manual Installation
1. Download the latest release from [Thunderstore](https://thunderstore.io/c/valheim/p/alexandreSafarPaim/ValheimClientLogger/)
2. Extract and copy `ValheimClientLogger.dll` to `BepInEx/plugins/`
3. Launch the game

## How It Works

1. **Client Mod** (this mod) detects gameplay events using Harmony patches
2. Events are sent to the server via custom RPC (`com.paim.valheimlogger.LogEvent`)
3. **Server Mod** receives events and forwards them to configured webhook endpoint
4. Your webhook receives JSON payloads with event data

## Events Logged

### Player Login
```json
{
  "eventType": "player_login",
  "playerName": "PlayerName",
  "playerID": "12345",
  "timestamp": "2025-11-13T12:00:00Z",
  "details": {
    "position": {"x": 100, "y": 50, "z": 200}
  }
}
```

### Player Logout
```json
{
  "eventType": "player_logout",
  "playerName": "PlayerName",
  "playerID": "12345",
  "timestamp": "2025-11-13T12:30:00Z",
  "details": {
    "position": {"x": 150, "y": 50, "z": 250},
    "playTime": 1800
  }
}
```

### Mob Kill
```json
{
  "eventType": "mob_kill",
  "playerName": "PlayerName",
  "playerID": "12345",
  "timestamp": "2025-11-13T12:15:00Z",
  "details": {
    "mobName": "Neck",
    "mobDisplayName": "Lagarto",
    "mobLevel": 1,
    "isBoss": false,
    "position": {"x": 120, "y": 50, "z": 210}
  }
}
```

### Skill Level Up
```json
{
  "eventType": "skill_level_up",
  "playerName": "PlayerName",
  "playerID": "12345",
  "timestamp": "2025-11-13T12:20:00Z",
  "details": {
    "skillType": "WoodCutting",
    "newLevel": 16,
    "previousLevel": 15
  }
}
```

## Technical Details

### Architecture
- Uses **Harmony patches** to intercept game methods
- Custom **JSON serialization** (no external dependencies)
- **RPC communication** with server mod using ZRoutedRpc
- **Skill level tracking** prevents duplicate events for same level

### Patches Applied
- `Player.OnSpawned` - Detects player login
- `Game.Logout` - Detects player logout
- `Character.OnDeath` - Detects mob kills
- `Skills.RaiseSkill` - Detects skill level ups

### Performance
- Minimal CPU usage (only triggers on actual events)
- No continuous polling or background threads
- Item pickup logging disabled by default to reduce event spam

## Configuration

This mod works automatically once installed. All configuration is done server-side via the **ValheimServerLogger** mod, including:
- Webhook URL
- Authentication tokens
- Batch size and intervals

## Compatibility

- Works with dedicated servers and local games
- Compatible with most other mods
- Requires server to have companion mod installed

## Development

### Building from Source
```bash
# Clone repository
git clone https://github.com/alexandreSafarPaim/ValheimClientLogger.git

# Build with .NET SDK
cd ValheimClientLogger
dotnet build -c Release

# DLL output: bin/Release/net48/ValheimClientLogger.dll
```

### Dependencies
- BepInEx 5.4.2202+
- Valheim game assemblies (publicized)

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for version history.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Related Projects

- [ValheimServerLogger](https://github.com/alexandreSafarPaim/ValheimServerLogger) - Server-side companion mod

## Support

For issues, questions, or feature requests, please open an issue on GitHub.

## Credits

Created by Alexandre Safar Paim

Built with:
- [BepInEx](https://github.com/BepInEx/BepInEx)
- [HarmonyX](https://github.com/BepInEx/HarmonyX)
