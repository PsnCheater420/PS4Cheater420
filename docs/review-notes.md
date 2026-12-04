# Static project review

## Confirmed from the submitted archive

- The archive contains documentation and `PS4DebugConnect/Program.cs`.
- The WebKitty folder contains notes and links; it does not contain WebKitty
  exploit source.
- The ps4debug-NG folder is a placeholder; the payload binary is not included.
- The client source uses TCP port 744 for the ps4debug-NG protocol connection.
- The client source defaults its payload-send mode to port 9090.
- The host README describes a payload-loader listener on port 9020.
- Therefore, the documentation's previous statement that the host and sender
  use the same port was inaccurate.

## Not established by this archive

- A complete WebKit-to-kernel exploit implementation.
- A verified kernel component for firmware 14.02.
- Whether a particular upstream WebKitty build supports the complete requested
  configuration.
- Official GoldHEN compatibility for v2.4b18.10 on firmware 14.02.
- Runtime behavior on a physical console.

## Scope

This is a static documentation/configuration review only. No exploit code,
payload, or console execution procedure has been added.
