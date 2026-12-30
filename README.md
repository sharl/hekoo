## hekoo

**No plugins. No DLLs. No injection. If it can POST JSON, it can live on your taskbar.**

![hekoo](Assets/icon.png)

hekoo is a thin host that draws a strip of segments on the Windows taskbar.
It runs nobody's code. Anything that can send an HTTP request - a shell
script, a cron job, a program on another machine - can post text and images
to the strip, and they appear on the taskbar.

Widget frameworks usually ask you to move in: your code runs inside the
host as a plugin, a script, or a DLL, or the host injects itself into
Explorer. hekoo asks for none of that. The whole contract is a JSON shape.
Posters stay where they already live, in any language, on any host -
including a different computer. The host just receives, orders, and draws.

Segments are leased, not installed: each post carries a TTL and quietly
expires. A poster that dies leaves nothing behind. A poster that keeps
posting stays. The host keeps no configuration and no state beyond what
is on screen.

### What lives on the band

From daily use, all of it posted from outside:

- Weather transcribed from AMeDAS every five minutes (icon + temperature and snow depth)
- YouTube upcoming-stream countdowns
  - channel icon + time remaining until the scheduled delivery time
  - switching to the stream thumbnail at start
- A hallway camera snapshot (RTSP -> ffmpeg -> one frame -> thumbnail), posted from other machine on the LAN
- Version numbers of other tools - a changed number means a new release
- The angry face of a tray app, leased ten seconds at a time while it is angry,
  deleted when it calms down

Text and images are the whole vocabulary.
So far, they have been enough.

### What does 'hekoo' mean?

'hekoo' is a coined term inspired by the 'heko-obi' (兵児帯), a soft sash.  
Picture a band made of software - the image comes from an association
with the lost 'deskband'.

proof of concept with Muse inspired by the amazing invention by @KrisGfx
https://git.krisgfx.com/krisgfx/Wireless-Device-Battery-Monitor
(formerly on GitHub: https://github.com/krisgfx9/Wireless-Device-Battery-Monitor)

## Run

```powershell
git clone https://github.com/sharl/hekoo.git
cd hekoo
python -m venv .venv
.\.venv\Scripts\activate
pip install -r requirements.txt
pythonw hekoo.py
```

### Re-run

```powershell
cd hekoo
.\.venv\Scripts\activate
pythonw hekoo.py
```

## Usage

### add text

```bash
$ jo text="hello, hekoo" | curl --json @- 192.168.0.1:19876/segments/hekoo
{"ok": true, "name": "hekoo"}
```

![hekoo image](Assets/image.png)

### add text with TTL

TTL default is 900

```bash
$ jo text="$(date +'%m/%d %a')" ttl=86400 | curl -s --json @- 192.168.0.1:19876/segments/calendar
{"ok": true, "name": "calendar"}
```

![hekoo calendar](Assets/calendar.png)

### add image with text

```bash
$ jo segment=$(jo image="$(base64 -w0 emoji_u2603.png)" text=$(jo -a "\-10度" 2cm 1cm/h) ) | curl -s --json @- 192.168.0.1:19876/segments/weather
{"ok": true, "name": "weather"}
```

![hekoo weather](Assets/weather.png)

### add text to the left zone

Segments live in the right zone by default. `zone=left` grows a segment from the left edge of the taskbar instead.

```bash
$ jo text="158.0.8127.88/.89" zone=left | curl --json @- 192.168.0.1:19876/segments/chrome
{"ok": true, "name": "chrome"}
```

### offset

The strip seats itself behind existing residents and follows them as they grow and shrink. The
start offset is a declaration, for residents the strip cannot observe (a pinned clock overlay, for
example):

```bash
$ jo offset=152 | curl -s --json @- 192.168.0.1:19876/offset
{"ok": true, "offset": 152}
```

### gap

Some residents need a little room at their edge to stay in their seat.
If the strip touches such a resident, the resident may yield and move
away. A gap declaration keeps the strip that many pixels short of the
boundary, without changing the observed anchor or wall:

```bash
$ jo gap=10 | curl -s --json @- 192.168.0.1:19876/gap/right
{"ok": true, "zone": "right", "gap": 10}
```

The left zone takes the same declaration at `/gap/left`. Both gaps
default to 0 and live in memory only, so declare them again after a
restart - a periodic declaration, like the offset, works well. The
right gap can also be picked from the strip's right-click menu, under
"Gap right", while looking at the result.

### reset placement

If the seating order gets tangled, placement can be reset without
restarting hekoo. Both strips hide for one tick, drop their seating
state, and sit down again as they did at startup. Segments and the
offset and gap declarations are kept:

```bash
$ curl -s -X POST 192.168.0.1:19876/reset
{"ok": true, "reset": 1}
```

"Reset placement" in the right strip's right-click menu does the
same thing.

### get segments

```bash
$ curl -s 192.168.0.1:19876/segments | jq .
{
  "ok": true,
  "segments": {
    "weather": {
      "text": "6.7度 11/26 Thu",
      "image": "72x72"
    },
    "ollama": {
      "text": "v0.40.18",
      "zone": "left"
    }
  }
}
```

### remove segment

```bash
$ curl -s -X DELETE 192.168.0.1:19876/segments/weather
{"ok": true, "name": "weather"}
```

### get territory

GET /territory shows where each zone may grow:

```bash
$ curl -s 192.168.0.1:19876/territory | jq .
{
  "ok": true,
  "left": {
    "zone": [
      0,
      1016
    ],
    "offset": 0,
    "start": 298,
    "wall": null,
    "gap": 0,
    "territory": [
      298,
      1016
    ]
  },
  "right": {
    "zone": [
      1545,
      1856
    ],
    "anchor": 1856,
    "gap": 0,
    "territory": [
      1545,
      1856
    ]
  }
}
```

### Notes

- The strip shares the taskbar politely: it seats itself behind existing
  residents, follows them as they grow and shrink, and never covers a
  neighbour. When space runs out, segments degrade in a fixed order
  instead of pushing anyone aside.
- hekoo listens on the LAN so posters on other machines can reach it.
  There is no authentication - it is built for personal use on a trusted
  network.

### SEE ALSO

Examples use [jo](https://github.com/jpmens/jo) to build JSON from shell arguments.  
Plain JSON works too: curl --json '{"text": "hello, hekoo"}' ...

https://github.com/jpmens/jo

## Sample Script

**ytliveup**

Script that shows how much time remains until YouTube Live stream begins.

This displays the time until next scheduled live stream in the left-hand zone.

![sample image](Assets/script-sample-image.png)

```
$ ytliveup hololive
2026/12/14 20:19:56 [86591] ====== script start ======
2026/12/14 20:19:57 [86591] is_live check start
2026/12/14 20:19:57 [86591] is_live check miss
2026/12/14 20:19:57 [86591] WAIT_IDS=1hEmuJOxNTI
2026/12/14 20:19:57 [86591] WAIT_ID=1hEmuJOxNTI
2026/12/14 20:19:57 [86591] is_upcoming check start TARGET_URL=https://www.youtube.com/watch?v=1hEmuJOxNTI
2026/12/14 20:19:59 [86591] ERROR: [youtube] 1hEmuJOxNTI: This live event will begin in 16 days.
2026/12/14 20:19:59 [86591] POST aft=16d OK hololive
2026/12/14 20:19:59 [86591] cond [dh] exit
2026/12/14 20:19:59 [86591] ====== script end ======
```

It is designed to be executed at 10-minute intervals.

## Build

```powershell
pip install pyinstaller
pyinstaller "hekoo.py" "--onefile" "--noconsole" "--icon=Assets/sample.ico" "--exclude-module=PIL._imagingcms" "--exclude-module=PIL._imagingtk" "--add-data=Assets/version.txt;Assets"
```
