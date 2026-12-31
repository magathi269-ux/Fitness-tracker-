# Better Me — playable web edition

Open the repository root through a static host or run `python -m http.server 8000` from the repository root and open http://localhost:8000/play/. No dependencies or account are needed to play. Chrome with WebGL enabled is recommended; Android Chrome can offer Add to Home screen / Install app after deployment over HTTPS.

## Controls
- Tap Explore my world; select a world-map destination to enter its 3D space.
- WASD / arrow keys or the touch movement pad; drag to orbit; scroll to zoom.
- Choose mini-me or athlete; manually scale body proportions and height in Profile.
- Play basketball using shot power on the court. Virtual baskets are separate from real-life workouts.
- Train starts a real-life workout timer and animates the character; finish to log.
- Today logs activities, water, sleep, meals, mood, measurements and steps. Progress shows goals and XP.
- Boards save personal photo uploads, HTTPS image URLs, Pinterest/source links and notes.
- Coach responds locally unless a FastAPI backend is connected and configured. Workout import needs a transcript or exercise description; review before saving to the schedule.
- Profile changes theme/appearance, exports backups, enables in-app reminders or connects an HTTPS backend for explicit cloud upload/download.

The original Unity project and backend remain in the repository. This independent WebGL implementation is mobile-first, so it does not need Unity or an Android package to run. Later, package `play/` as Capacitor's webDir and use Android Studio for native modules. Browser data is local, not encrypted against people with browser access. Clearing storage removes it. In-app reminders only work while open. Steps are manual until native integration. The procedural avatars are stylized, not a realistic body scan; weight is a measurement record, not a predicted visual transformation. No automatic YouTube transcript extraction without the configured backend and user-supplied transcript; no real Pinterest service integration. Live AI and cloud remain optional and require your configured backend.

GitHub Pages: Settings → Pages → Build and deployment → Deploy from a branch → main → /(root) → Save. Once deployment finishes open the Pages URL. If you prefer GitHub Actions, select GitHub Actions as the source and run the Deploy website workflow. No APK is produced by this website-only release.
