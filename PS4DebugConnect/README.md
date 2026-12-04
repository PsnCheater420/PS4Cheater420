# PS4DebugConnect

A small Windows console client for [ps4debug-NG](https://github.com/Pharaoh2k/ps4debug-NG)
by Pharaoh2k (firmware 5.05-14.02).

## Build

Requires only the C# compiler built into Windows (no Visual Studio needed):

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /out:PS4DebugConnect.exe Program.cs
```

## Usage

Send the ps4debug-NG payload to a PS4 running GoldHEN:

```
PS4DebugConnect.exe send <PS4_IP> ps4debug-ng.bin
```

The sender's default payload-loader port is 9090 (an optional port argument can override it).

Connect once the ps4debug-NG service is available. The client uses TCP port 744 for its debug-protocol connection:

```
PS4DebugConnect.exe <PS4_IP>
```

Or run with no arguments to auto-discover the PS4 on your LAN.

## Commands

| Command | Description |
|---|---|
| `info` | protocol version, firmware, payload branding |
| `list` | running processes |
| `fg` | foreground game (pid, titleid, version) |
| `pinfo <pid>` | process details |
| `maps <pid>` | memory map |
| `read <pid> <addr> <len>` | dump memory as hex |
| `write <pid> <addr> <hex>` | write bytes (content-verified by the server) |
| `alloc <pid> <len>` | allocate memory |
| `free <pid> <addr> <len>` | free memory |
| `kbase` | kernel base address |
| `notify <text>` | push a system notification to the PS4 |

See [ps4debug-NG's PROTOCOL.md](https://github.com/Pharaoh2k/ps4debug-NG/blob/master/PROTOCOL.md)
for the full wire protocol if you want to extend this.
