# WebKitty integration notes

- Source: user-uploaded `WebKitty-main.zip`.
- Included at: `WebKitty/`.
- The upstream README describes WebKit userland entry points and kernel exploit
  routes as part of its exploit chains.
- The upstream compatibility table lists **Slopkit Afterglow** for PS4 firmware
  **14.00–14.02**, which includes the user's reported firmware 14.02.
- The upstream firmware metadata in `WebKitty/includes/js/firmware.js` also
  declares the Afterglow chain range as 14.00–14.02.
- This is a source/documentation inspection only. It does not prove that the
  full chain runs on a particular console, nor does it verify GoldHEN
  compatibility or the PS4DebugConnect port configuration.
- The upstream source and its license are preserved; see `WebKitty/LICENSE`.
