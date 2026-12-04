# PS4 Jailbreak Hub

Personal collection of PS4 jailbreak/homebrew tools and notes. PS4 scene, for
jailbroken consoles only.

## Contents

- [`PS4DebugConnect/`](./PS4DebugConnect) - Windows client for Pharaoh2k's
  [ps4debug-NG](https://github.com/Pharaoh2k/ps4debug-NG). Connects over the
  network, reads/writes process memory, lists processes, shows the foreground
  game, etc.
- [`ps4debug-ng/`](./ps4debug-ng) - Placeholder + instructions for the actual
  ps4debug-NG payload (download separately; not redistributed here).
- [`WebKitty/`](./WebKitty) - Included copy of the user-provided WebKitty
  repository, including its upstream source, browser host, firmware metadata,
  and license.
- [`jailbreak-host/`](./jailbreak-host) - Notes on self-hosting a WebKit host.
- [`docs/`](./docs) - General jailbreak/firmware notes (GoldHEN setup, payload
  loading, firmware compatibility).

## Disclaimer

For use on consoles you own, on firmware you've chosen to stay on for
homebrew purposes. Nothing here is affiliated with Sony. Respect the license
of each upstream project (see individual folders).

## Credits

- [Pharaoh2k](https://github.com/Pharaoh2k) - ps4debug-NG
- [SiSTR0](https://github.com/GoldHEN) - GoldHEN
- jogolden / Ctn / OpenSourcereR - original ps4debug lineage


## WebKitty integration

The WebKitty source is included under `WebKitty/` as supplied. Its upstream README describes WebKit userland entry points and several kernel exploit routes. The upstream firmware table lists Slopkit Afterglow for PS4 firmware 14.00–14.02. This is an upstream repository claim, not a runtime test of this hub or your console. Review `WebKitty/README.md` and `WebKitty/LICENSE` for upstream details and terms.
