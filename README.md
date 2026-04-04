# Roundabout Traffic

A tiny Unity WebGL mini‑game where you play as a car and collect money.

Play now:
https://d-davison.github.io/Unity-Roundabout-Traffic-Game/Game/

<img src="media/cover.gif" alt="Roundabout Traffic gameplay" width="720">

![Roundabout Traffic gameplay](media/cover.gif)

## How to Play
- Use your mouse to hover over the area within the circle, and your car (circled
- Goal: collect more money than the NPCs

## Features
- Short, replayable runs
- Simple controls
- Increasing difficulty
- Runs in the browser (WebGL)

## Browser Support
- Desktop: latest Chrome, Edge, Firefox, Safari.

## Build From Source (Unity 6000.3.12f1)
1) Open the project in Unity.
2) File → Build Settings → Switch Platform → WebGL.
3) Player Settings → WebGL → Publishing:
   - Compression: Gzip (or Brotli with “Decompression Fallback” enabled).
   - Threads: Off (GitHub Pages can’t set cross‑origin isolation headers).
5) Build: File → Build Settings → WebGL → Build to the Game/ folder

## Credits
- Code and programmer art: @d-davison
- Middleware/tools:
  - DOTween (Demigiant): https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676
  - TextMeshPro (Unity)

Note: Do not commit or redistribute DOTween source/package files in this public repo (Asset Store EULA). It’s used at runtime in the built game.

## License
- Code: MIT (see LICENSE).
- Assets: Programmer art by @d-davison. DOTween and TextMeshPro are used under their respective licenses and are not redistributed here.

## Contributing
Issues and PRs welcome. If reporting a bug, include:
- Browser + OS
- Steps to reproduce
- Console errors (screenshot or copy/paste)
