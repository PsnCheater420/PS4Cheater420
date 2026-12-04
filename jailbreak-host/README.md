# Jailbreak host (WebKitty)

Personal setup notes for self-hosting [WebKitty](https://github.com/ArabPixel/WebKitty)
(AGPL-3.0-or-later) - a WebKit exploit host for jailbreaking PS4 consoles.
This folder does NOT contain the exploit code itself; it links to and
documents the upstream project, per its own license terms.

## What it does

1. Serves a WebKit exploit chain (PSFree / Bad Hoist / CSSFontFace / slopkit,
   auto-picked by firmware) to the PS4's browser.
2. Escalates to kernel level (Lapse / Netctrl / Sleirsgoevy's 6.7x, depending
   on firmware).
3. The host notes describe a payload-loader listener on port 9020. This is separate
   from PS4DebugConnect's current default send port (9090) and its debug-protocol
   connection port (744). Confirm the listener port used by the actual host build
   before treating these settings as compatible.

## Options

- **PC-hosted:** clone the repo and run it per its own README (usually
  Node/Python depending on version) on your PC, connect the PS4 to the same
  network, and point its browser's User Guide / custom DNS at your PC's IP.
- **ESP32-S3 standalone:** Vegueta1's offline port runs the whole thing on an
  ESP32-S3 (MON16R8 WROOM-1) with no PC or internet needed - flash via the
  [web flasher](https://vegueta-1.github.io/PS4-WebKitty-V2-Offline-Jailbreak-Server-ESP32-S3-MON16R8-WROOM-1/),
  then connect the PS4 to the ESP32's Wi-Fi AP.

## My setup

- [ ] Which option: PC / ESP32
- [ ] Firmware: 14.02
- [ ] Notes / issues hit:

## Flow for my setup

1. Jailbreak with WebKitty → GoldHEN loads.
2. Check the payload-loader port configured by the selected host and the sender.
3. The sender's documented default is 9090; the host notes mention 9020. These
   values currently disagree and must not be assumed to work together.
4. The debug client connects separately to the ps4debug-NG service on TCP port 744.

## Credits / license

WebKitty is AGPL-3.0-or-later, by ArabPixel and contributors (and the
"anonymous" group credited in its LICENSE). The ESP32 port is by Vegueta1.
Nothing in this folder modifies or redistributes their code - see their repos
for the actual source and license text.
