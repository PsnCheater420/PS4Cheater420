# PS4 firmware / jailbreak compatibility notes

These entries are project notes, not independently verified compatibility
claims. The included `WebKitty/README.md` is the source for the WebKitty row.
Check upstream release notes before relying on a version.

| Firmware | Jailbreak / WebKit notes | GoldHEN | ps4debug-NG |
|---|---|---|---|
| 14.02 | Included WebKitty source README lists Slopkit Afterglow for 14.00–14.02; user also reports WebKitty loaded on this firmware | User reports running v2.4b18.10 on this firmware; keep this as a user-tested report, not an official compatibility claim | Project notes previously listed 1.3.4+; verify against upstream |
| 14.00 | Public WebKit route (source claim; verify upstream) | Verify upstream | Project notes list 1.3.3+; verify upstream |
| 13.52 and earlier | Multiple routes (source claim; verify upstream) | Verify upstream | Project notes list 1.3.2+; verify upstream |

## Port configuration notes

The project currently describes three different network ports:

- `9020`: the WebKitty host notes describe this as a payload-loader listener.
- `9090`: `PS4DebugConnect` uses this as its default payload-send destination.
- `744`: `PS4DebugConnect` uses this for its ps4debug-NG debug-protocol TCP connection.

The `9020` vs. `9090` discrepancy is unresolved. Do not assume the payload
sender and selected host are compatible until their actual listener settings
are checked. Port `744` is a separate debug-protocol connection and is not
the payload-loader port.

## Version tracking

Keep the user's reported combination separate from upstream release support:

- Console firmware: 14.02
- WebKit host: WebKitty (user reports it loaded on 14.02)
- GoldHEN: v2.4b18.10 (user reports running it on 14.02)

This records the user's test report; it does not certify the complete exploit
chain or establish official support.
