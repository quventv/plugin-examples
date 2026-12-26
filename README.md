<p><img src="docs/assets/header.svg" alt="Television test card of the Quven Server plugin examples" width="100%"></p>

# Quven Server plugin examples

[![SDK](https://img.shields.io/nuget/v/Quven.Plugins.Sdk?label=SDK)](https://www.nuget.org/packages/Quven.Plugins.Sdk)
[![Tool](https://img.shields.io/nuget/v/Quven.Plugins.Tool?label=tool)](https://www.nuget.org/packages/Quven.Plugins.Tool)
[![Templates](https://img.shields.io/nuget/v/Quven.Plugins.Templates?label=templates)](https://www.nuget.org/packages/Quven.Plugins.Templates)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
![Windows, Linux and macOS](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-555555)
![Last commit](https://img.shields.io/github/last-commit/quventv/plugin-examples)

Three example plugins and the project template for [Quven Server](https://quven.tv), a self-hosted media server. A plugin is
a .NET 11 assembly that the server runs in a process of its own. That process cannot write files, open network connections
or start programs, so the plugin asks the server for web requests and for storage.

- [Examples](#examples)
- [Get started](#get-started)
- [Announcements](#announcements)
- [Subtitle index](#subtitle-index)
- [Publishing](#publishing)
- [Help and licence](#help-and-licence)

## Examples

| Folder | What it does | What it declares |
|---|---|---|
| [`template`](template) | Writes a log line for each title added to a library | `library.added` |
| [`announcements`](announcements) | Sends every event to a web address as JSON and announces new titles in a Discord channel | Four events, `discord.com`, three settings |
| [`tvmaze`](tvmaze) | Offers series information from TVmaze for a title matched by hand, and credits TVmaze (CC BY-SA) in each synopsis | An information source, `api.tvmaze.com`, `static.tvmaze.com` |
| [`subtitle-library`](subtitle-library) | Offers the subtitles that an administrator publishes on a web server of their own | A subtitle source, one address setting |

## Get started

| | |
|---|---|
| To build | The .NET 11 SDK |
| To run | Quven Server 1.6.3 or later on Windows 10 version 1809 or later (x64), Linux 5.13 or later with Landlock (x64 or ARM64) or a Mac with Apple silicon |

### 1. Install the tool

```
dotnet tool install --global Quven.Plugins.Tool
```

```text
You can invoke the tool using the following command: quven-plugin
Tool 'quven.plugins.tool' (version '1.0.0') was successfully installed.
```

### 2. Create a project

`--handle` is your author handle on quven.tv.

```
dotnet new install Quven.Plugins.Templates
dotnet new quven-plugin --handle yourhandle -n LibraryLog
```

```text
The template "Quven plugin" was created successfully.
```

The plugin class registers what it offers. This one hears the titles that enter a library
([`MyPlugin.cs`](template/MyPlugin.cs)):

```csharp
public sealed class Plugin : QuvenPlugin
{
    public override void Configure(IPluginBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.On(new TitleLog(builder.Context.Loggers.CreateLogger<TitleLog>()));
    }
}
```

### 3. Build the package

In the project folder, restore once to create `packages.lock.json`, and commit that file. `pack` restores exactly what it
names.

```
dotnet restore
quven-plugin pack . --output ../packages --repository https://github.com/you/your-plugin --commit <40 characters>
```

```text
Packed 2 files: ...\packages\yourhandle-librarylog-1.0.0.zip
```

### 4. Try it on your server

Stop the server, then start it from a terminal, with the same account and data folder, and name the folder with your
packages:

```
Quven.Local.Server --plugin-development <folder>
```

These packages are not signed, and the server forgets your choices about them when it stops. A plugin starts switched off:
before turning it on, an administrator reads what it receives and which hosts it calls.

### 5. Check the source

Delete `bin` and `obj`, then run the check that a submission goes through:

```
quven-plugin check-source .
```

```text
. passed the check.
```

To build one of the examples, clone this repository and name its folder:

```
quven-plugin pack tvmaze --output packages --repository https://github.com/quventv/plugin-examples --commit <40 characters>
```

```text
Packed 2 files: ...\packages\example-tvmaze-1.0.0.zip
```

## Announcements

| Setting | Use |
|---|---|
| Webhook address | Receives every event as JSON |
| Discord webhook address | A channel webhook, created under Integrations in the channel settings |
| Announce finished titles | Off unless the administrator turns it on |

> [!WARNING]
> The webhook address receives every event, with what the chosen profiles watch. Everybody in the Discord channel can read
> what is announced there.

## Subtitle index

`subtitle-library` reads `index.json` from the address the administrator writes, and the files beside it:

```json
[
  { "file": "my-film.en.srt", "language": "en", "imdbId": "tt0000001" },
  { "file": "my-series.s01e02.it.srt", "language": "it", "imdbId": "tt0000002", "season": 1, "episode": 2 }
]
```

For an episode, `imdbId` is the identifier of the series. A film or episode is matched by identifier and language, so an
entry without `imdbId` is never offered.

## Publishing

Put your handle in `author` and at the start of `key` in `quven-plugin.json`. The source stays in a public GitHub
repository, with every `packages.lock.json` committed. In your
[developer area](https://accounts.quven.tv/account/developer), which needs a confirmed email address and two-step
verification, you send the repository, the commit, the folder and the version. Quven compiles the source without network
access, reviews it and signs each version it approves, under the
[conditions for authors](https://quven.tv/legal/plugin-authors).

## Help and licence

The [guide for developers](https://quven.tv/developers/docs) describes the SDK, the manifest and the tool. Questions and
problems go to [quven.tv/support](https://quven.tv/support).

The library, the tool, the template and these examples are licensed to write, build, check and distribute plugins for
Quven, under any licence you choose for your own code ([LICENSE.txt](LICENSE.txt)). No right is granted to the Quven
software, its name or its marks, beyond saying that a plugin works with Quven. Quven Technologies S.R.L.
