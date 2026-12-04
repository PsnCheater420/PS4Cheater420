# ps4debug-NG (not included - download separately)

This folder is a placeholder. The actual payload belongs to
[Pharaoh2k/ps4debug-NG](https://github.com/Pharaoh2k/ps4debug-NG) (GPL-3.0),
and isn't copied into this repo - download it yourself and drop it here:

1. Go to the [Releases page](https://github.com/Pharaoh2k/ps4debug-NG/releases).
2. Grab the latest `ps4debug-ng.bin` (v1.3.4+ for firmware 14.02 support).
3. Place it in this folder as `ps4debug-ng.bin`.

Then from [`PS4DebugConnect`](../PS4DebugConnect):

```
PS4DebugConnect.exe send <PS4_IP> ps4debug-ng.bin
PS4DebugConnect.exe <PS4_IP>
```

## Supported firmware

5.05 - 14.02 (39 versions total - see upstream README for the full table).

## Credits

All credit for ps4debug-NG goes to **Pharaoh2k** and contributors (golden,
Ctn, SiSTR0, DeathRGH, OSR). This repo only links to and documents it.
