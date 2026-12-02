# EQLogParser

This is an EverQuest log file parser application that can scan an Everquest log file and generate fight summaries to help players analyze their gameplay.

This central goal here is to provide a reusable parser library that can be used with various front ends like a windows app or a web app.

There are several projects in this repository.

The **LogSync** project is a Windows app that is used to collect and send log parses to the www.raidloot.com/logs website for sharing with group and guild members. It has just enough of a user interface to let you see basic fight info, but it's meant to be used alongside the website.

The **Sample** project is a console app that demonstrates some minimalist usage of the parser.

The **RetroLog** project is a DOS-like, green-screen parser app. Probably more fun than useful. It just needs some MUD elements to go full meta.

The **EQLogParser** project is a .NET library containing parsing code without any UI. All projects in this repository use it to do their parsing.

# Building

All projects target .NET 10, so you'll need the [.NET 10 SDK](https://dotnet.microsoft.com/download). LogSync is a Windows Forms app and can only be built and run on Windows. The other projects are cross-platform.

You can open `eqlogparser.sln` in Visual Studio, or build from the command line:

```
dotnet build eqlogparser.sln
```

To run the unit tests (xUnit):

```
dotnet test parser/tests/EQLogParserTests.csproj
```

To run one of the apps:

```
dotnet run --project logsync/LogSync.csproj
dotnet run --project retro/RetroLog.csproj
dotnet run --project sample/Sample.csproj
```

# Web Based Parser

If you would prefer not to install the **LogSync** application, you can use a web based version of this parser by uploading your logs directly to www.raidloot.com/logs.

Your logs will be published to your own private channel.

For example, this is my channel: https://www.raidloot.com/channel/x

# Limitations

The parser is compatible with log files from The Burning Lands expansion (December 2018) and later.

Although the TBL expansion vastly improved EQ logging, additional improvements could still be made. These quirks affect logging accuracy and are difficult to correct through heuristics:

-   Defenses (other than riposte) are not reported on a strikethrough.
-   Mobs with the same name cannot be distinguished. An ID suffix would be useful.
-   Charmed mobs are not identified. Some kind of "(Charmed)" suffix would be helpful.
-   Buff names, duration and wearing off are not reported.
-   Pets should either automatically "/pet leader" on spawn/unsuspend or have a suffix. Adding "/who pet" might also be helpful.

# Differences from GamParse

When comparing to GamParse please keep these differences in mind:

-   The total of all melee hits should be the same as the GamParse total, but they're broken down into subcategories a little differently.
-   Any melee hit that is a riposte will be listed as "riposte" rather than its weapon skill.
-   Any melee hit that is a finishing blow will be listed as "finishing" rather than its weapon skill.
-   Any melee hit that is a headshot, assassinate, decapitate, or slay undead will be listed by its special skill rather than its weapon skill.
-   Any spell that does both DD and DoT damage is combined into a single total. GamParse will list the two parts separately on the DD/DoT tabs.
-   DPS numbers are calculated as: total damage / fight duration. I believe GamParse uses: total damage / player active duration.
-   This parser groups damage into 6 second intervals. This means any charts it displays will be averaged out compared to GamParse.
-   This parser treats a fight as starting as soon as a hit or miss occurs. I believe GamParse may delay the starting timestamp until a player hits the mob.

# Structure

This log parser separates the functionality of reading log files, parsing the content of each line and accumulating their information into distinct modules. This approach allows for flexibility to reuse and repurpose parts of the parser without being inhibited by functionality you don't need. As a result, it can be used as a command-line app, a Windows GUI app, or even a web app that accepts uploaded log files.

![Structure](parser-struct.png)

At the root of the parser is the LogParser class. This class converts log lines into structured event objects. This class doesn't do any sort of state tracking; it is limited to handling EQ log syntax weirdness and converting it to a more useful data structure.

First, as an input, it takes a log line like this:

```
[Fri Dec 28 16:30:41 2018] A tree snake bites Lenantik for 470 points of damage.
```

And converts it to a LogRawEvent like this:

```cs
public class LogRawEvent : LogEvent
{
    public string Text = "A tree snake bites Lenatik for 470 points of damage.";
    public DateTime Timestamp = DateTime.Parse("Fri Dec 28 16:30:41 2018").ToUniversalTime();
}
```

LogRawEvent represents the common traits every log line has: a date and a text string. This is not very useful yet but it serves as an input for further parsing. The LogParser class is a dispatcher for over 30 individual handlers that each parse exactly one type of log message and emit a result if successful. In this case, the LogHitEvent parser will recognize the above message and return a new LogHitEvent event:

```cs
public class LogHitEvent : LogEvent
{
    public string Source = "A tree snake";
    public string Target = "Lenantik";
    public int Amount = 470;
    public string Type = "bites";
    public DateTime Timestamp = rawEvent.Timestamp;
}
```

This is better. At this point, the LogHitEvent is useful for building some kind of fight information, but we don't want to do that in the parser. That would be mixing multiple concerns in the parser class.

Instead, we hand this LogHitEvent off to the FightTracker class. The FightTracker consumes hit and other events to build out some stateful fight information. When the FightTracker detects a mob has died it emits a fight summary, which is what most people want when they think of a log parser. These completed fight summaries can then be sent to some sort of UI or console output for display.

There are a few additional tracker classes available:

The CharTracker class keeps track of who is a friend or foe. This functionality is mostly useful to the FightTracker because EQ logs don't include context to indicate if a third party is a friend or foe.

The LootTracker class keeps track of which mobs dropped what loot. This is used to collect data that can increase the accuracy of information on the raidloot.com website.

The BuffTracker class keeps track of which buffs players and pets have received.

# Copyright

Copyright 2026 Rumstil / raidloot.com

# License

This project is licensed under Apache License 2.0

# Contact

I can be reached at raidloot@gmail.com
