# HSL-home-design

Hamsa Sambalakshmi Nilayam: three designs of a two-bedroom house (up to 600 sq ft plinth, 750 sq ft slab) to walk through at real size, in Telugu and English.

Open it in the browser: https://hamsasambalakshmi-house-design.web.app

## Work on it

- Open this folder in Unity 6000.6.5f1 with the Android and Web modules.
- Design-1 is `Assets/House/IndirammaHouse_E.unity`, Design-2 is `Assets/House/IndirammaHouse_F.unity`, Design-3 (20 x 30 ft) is `Assets/House/IndirammaHouse_G.unity`. Unity menus **Indiramma > Design-1**, **Design-2** and **Design-3** build them again.
- Another house design: add its scene to the build, a line to the list `houses` in `Assets/House/Scripts/HouseHome.cs` and in `Assets/WebGLTemplates/Indiramma/index.html`, then Unity menu **Indiramma > Write the 2D plans**. It then appears in the row on the home screen.
- Phone app: Unity menu **Indiramma > Build Android app**.
- Web app: Unity menu **Indiramma > Build web app**, try it with `python3 Tools/web_test.py`, then publish:

```bash
cd WebApp && firebase deploy --only hosting
```

Finished builds are not kept in this repository. Furniture, textures and sky are CC0, see `Assets/House/ASSET_CREDITS.md`.
