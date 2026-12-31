# Verification and device checklist

## Executed in development environment

- Python backend tests: 4 test methods passed. No external API credentials used.
- JavaScript syntax: node --check passed.
- FastAPI server startup: successful.
- Browser automated UI test: blocked by missing Chromium executable. Layout and interaction visually unverified.
- Unity and Android builds: not attempted because Unity Editor, SDK/NDK and C# build tools were not available.

## Run after installing Unity

1. Open project, create playable scene, resolve any editor compile errors, press Play.
2. Register user A, track workout, switch avatars and room colors, confirm XP badge at level 2; verify reload.
3. Record basketball shot, verify only virtual score changes, not steps or workout minutes.
4. Enter height/shape changes, verify model scale and independent stored weight, switch between mini and athlete.
5. Add/import schedule using a transcript, confirm exercise list before save, mark complete; actual duration must be logged separately.
6. Add Pinterest/source URL and image URL, verify image rendering and external opening.
7. Build development APK. On supported Android, enable Android step permission, walk, reopen track and compare observed sensor delta. Test unsupported device and permission denial.
8. Schedule a workout a few minutes ahead; grant notifications, verify approximate delivery and cancellation. Enable/disable daily reminder. Test OS delay and app background.
9. Set backend with HTTPS and Supabase project, test email confirmation, per-user access, token expiry, and state reset. Confirm RLS denies another user's record. Set AI API key and validate response quality, safe content, extraction and network failures. 
10. Check screen sizes, accessibility, frame rate, battery, networking and data handling prior to release.

## Known MVP design decisions
- Procedural geometry prioritizes runnable code over professional asset quality.
- Body shape is manually controlled; height/weight do not yield anatomically accurate body predictions.
- Cloud persistence replaces whole state, so simultaneous edits can conflict.
- No automatic YouTube caption retrieval, Pinterest sync, Health Connect, voice, outfit try-ons, home customization, or commercial release claims.
