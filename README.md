# Spider-Man 2D (prototipo Unity)

> **Nota / Note:** Este README se preparó para presentación en portafolio. Completa los marcadores `TODO` antes de publicarlo.

## Español

### Descripción
Prototipo de juego 2D inspirado en Spider-Man, desarrollado con Unity y C#. El proyecto incluye un menú principal, una escena de ciudad, un combate final contra Venom y una escena final.

Este repositorio contiene el proyecto de Unity (código, escenas y assets). La demo de Windows se publicará como un archivo ZIP adjunto en GitHub Releases (no se versiona la carpeta de build en Git).

### Tecnologías
- **Motor:** Unity `6000.3.27f1` (ver `ProjectSettings/ProjectVersion.txt`)
- **Lenguaje:** C#
- **Paquetes relevantes (según `Packages/manifest.json`):** Universal Render Pipeline (URP), Cinemachine, Input/Physics 2D/UGUI de Unity, TextMesh Pro.

### Escenas incluidas en la build de demo
La build de Windows se configuró con estas escenas, en este orden:
1. `Assets/Scenes/MenuScene.unity`
2. `Assets/Scenes/CityScene.unity`
3. `Assets/Scenes/FinalBossScene.unity`
4. `Assets/Scenes/FinalScene.unity`

Escenas excluidas de la build de demo: `ControlsScene` y `TutorialScene` (siguen en el proyecto).

### Controles (según la configuración/código del proyecto)
- **Moverse:** `A/D` o flechas izquierda/derecha (`Horizontal`)
- **Saltar:** `Espacio`
- **Trepar (en superficies escalables):** `W/S` o flechas arriba/abajo (`Vertical`) + `X` para agarrarse/soltarse
- **Lanzar telaraña / balancearse:** `C` (cerca de un punto de enganche)
- **Mirar arriba/abajo (en reposo):** mantener flecha arriba/abajo
- **Pausa:** `Esc`
- **Menú de controles:** botón "Controles" en el menú / opción de controles en pausa

> Nota: los controles se han documentado a partir del código y la configuración del proyecto; conviene verificarlos en una ejecución final.

### Abrir el proyecto
1. Instala **Unity Hub** y Unity Editor **6000.3.27f1** (misma versión del proyecto).
2. Clona o descarga este repositorio.
3. En Unity Hub, usa **Add / Open** y selecciona la carpeta raíz del proyecto (`spider-fake`).
4. Abre la escena `Assets/Scenes/MenuScene.unity` y pulsa Play.

### Descargar y ejecutar la demo (Windows)
- **Repositorio:** https://github.com/IvanGilC/spider-fake
- **Descarga de demo (Release):** <!-- TODO: sustituir por el enlace real del Release cuando se publique --> `PENDIENTE - publicar GitHub Release y pegar aquí el enlace (ej.: https://github.com/IvanGilC/spider-fake/releases/latest)`

Pasos para ejecutar la demo (cuando esté publicada):
1. Descarga el ZIP de la demo desde la página de Releases.
2. Extrae el ZIP en una carpeta local.
3. Ejecuta `SpidermanJoc.exe`.

### Capturas / GIF de gameplay
<!-- TODO: añade capturas o un GIF. No se incluyen imágenes inventadas. -->
- [ ] Añadir captura del menú (`docs/screenshots/menu.png`)
- [ ] Añadir captura de la escena de ciudad (`docs/screenshots/city.png`)
- [ ] Añadir captura/GIF del jefe final (`docs/screenshots/boss.gif`)

Ejemplo de formato (una vez añadidas):

```md
![Menú](docs/screenshots/menu.png)
![Ciudad](docs/screenshots/city.png)
![Jefe final](docs/screenshots/boss.gif)
```

### Mi contribución
<!-- Información aportada por el autor del proyecto. -->
- Toda la escena del jefe final (`FinalBossScene`): sprites/arte y código.
- Cambios realizados en este repositorio de GitHub (según lo indicado por el autor).
- `TODO (recomendado): detallar cambios concretos y separar trabajo propio vs. compañeros para que quede más claro en el CV.`

### Créditos y licencias de terceros
Recursos identificados en el proyecto (revisar antes de publicar):

- **Sprites/imágenes del juego**: según lo indicado por el autor, fueron creados por él o por sus compañeros, inspirados en Spider-Man. `TODO: confirmar autoría concreta por asset/carpeta y revisar que no haya material copiado directamente.`
- **Audio/música**: el autor indicó que son gratuitos. **Revisión rápida por nombre/origen probable (pendiente de verificación final):** hay archivos con riesgo de copyright que conviene revisar/sustituir antes de una publicación pública:
  - `Assets/Resources/Sounds/Comun/Marvel's Spider-Man (PS4) - Pause (Menu) Theme Music_Song.mp3` — por nombre parece música del juego *Marvel's Spider-Man* (PS4, Sony/Insomniac; compositor John Paesano). **No asumir uso libre para redistribución.**
  - `Assets/Resources/Sounds/Comun/Uh minecraft Dead Sound effect_3Iv4rGPmUZk.mp3` — por nombre parece efecto de *Minecraft* (Mojang/Microsoft). **Copyright probable; no asumir uso libre.**
  - `Assets/Resources/Sounds/FinalBossScene/Creepy Wind - Sound Effect [Perfect Cut]_-bYltbDJDVQ.mp3` y otros con nombres tipo YouTube/ID — **origen/licencia por confirmar**.
  - `Assets/Resources/Sounds/FinalBossScene/most-stormy-howling-wind-110211.mp3` y `Assets/Resources/Sounds/CityScene/running-on-small-gravel-97640.mp3` — los nombres coinciden con efectos de Pixabay (Liecio / AudioPapkin). Pixabay permite uso bajo sus términos; **guardar comprobante de fuente/licencia al publicar**.
  - El resto de audios (`coche*.mp3`, `frenos.mp3`, `bocina.mp3`, `campana.mp3`, `Final Boss.mp3`, `sewer_drain.mp3`, `Acid Sound Effect.mp3`, `Música y Ambiente juego.mp3`, `fondoCiudad.mp3`, etc.) — **origen/licencia pendiente de confirmar**.
- **TextMesh Pro / Liberation Sans**: fuentes/recursos incluidos con TextMesh Pro. `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` incluye licencia SIL Open Font License 1.1.
- **JMO Assets - Cartoon FX (legacy) / Cartoon FX Remaster FREE**: incluidos en `Assets/JMO Assets/`. Los readmes incluidos indican autoría de Jean Moreno y remiten a la licencia/EULA de Unity Asset Store (https://unity.com/legal/as-terms) en Remaster FREE. **Confirmar la licencia/condiciones aplicables a la versión exacta importada antes de la publicación pública.**
- **EmojiOne (muestra en TextMesh Pro Sprites)**: `Assets/TextMesh Pro/Sprites/EmojiOne Attribution.txt` indica procedencia de https://www.emojione.com/ y solicita revisar sus términos de licencia. **Pendiente de comprobar.**

Pendiente de confirmar (dime y lo documento):
- **Vídeo** `Assets/Resources/Videos/intro_v1.mp4`: autor/fuente/licencia.
- **Fuentes en `Assets/Resources/Fonts/`**: origen/licencia.
- **Sprites por carpeta/autor** (qué hizo cada persona): para créditos más precisos.
- **Cualquier asset descargado de Asset Store, itch.io, webs de assets, etc.**: origen y licencia.

Si algún recurso no tiene licencia clara para redistribución, sustitúyelo o elimina su uso antes de publicar la demo/repositorio.

### Estado de la build local (preparación de portafolio)
- Build de Windows generada localmente en: `Builds/Demo-Windows/` (no incluida en Git).
- ZIP local preparado para Release: `Builds/SpiderFake-Demo-Windows.zip` (no incluido en Git).
- Configuración de build ajustada para incluir solo las 4 escenas indicadas.
- Verificación manual indicada por el autor: correcta.

---

## English

### Description
2D Spider-Man-inspired game prototype built with Unity and C#. The project includes a main menu, a city scene, a final boss fight against Venom, and a final scene.

This repository contains the Unity project (code, scenes, and assets). The Windows demo is intended to be published as a ZIP file attached to a GitHub Release (the build folder is not committed to Git).

### Technologies
- **Engine:** Unity `6000.3.27f1` (see `ProjectSettings/ProjectVersion.txt`)
- **Language:** C#
- **Relevant packages (from `Packages/manifest.json`):** Universal Render Pipeline (URP), Cinemachine, Unity 2D/Physics/UGUI packages, TextMesh Pro.

### Scenes included in the demo build
The Windows build was configured with these scenes, in this order:
1. `Assets/Scenes/MenuScene.unity`
2. `Assets/Scenes/CityScene.unity`
3. `Assets/Scenes/FinalBossScene.unity`
4. `Assets/Scenes/FinalScene.unity`

Scenes excluded from the demo build: `ControlsScene` and `TutorialScene` (they remain in the project).

### Controls (based on project code/config)
- **Move:** `A/D` or Left/Right arrows (`Horizontal`)
- **Jump:** `Space`
- **Climb (on climbable surfaces):** `W/S` or Up/Down arrows (`Vertical`) + `X` to grab/release
- **Web / swing:** `C` (near an attach point)
- **Look up/down (while idle):** hold Up/Down arrow
- **Pause:** `Esc`
- **Controls screen:** "Controles" button in menu / controls option in pause menu

> Note: controls were documented from project code/configuration and should be verified in a final playthrough.

### Open the project
1. Install **Unity Hub** and Unity Editor **6000.3.27f1** (same project version).
2. Clone or download this repository.
3. In Unity Hub, use **Add / Open** and select the project root folder (`spider-fake`).
4. Open `Assets/Scenes/MenuScene.unity` and press Play.

### Download and run the demo (Windows)
- **Repository:** https://github.com/IvanGilC/spider-fake
- **Demo download (Release):** <!-- TODO: replace with the real Release link once published --> `PENDING - publish a GitHub Release and paste the link here (e.g. https://github.com/IvanGilC/spider-fake/releases/latest)`

Steps to run the demo (once published):
1. Download the demo ZIP from the Releases page.
2. Extract the ZIP to a local folder.
3. Run `SpidermanJoc.exe`.

### Screenshots / gameplay GIF
<!-- TODO: add screenshots or a GIF. No placeholder/fake images were invented. -->
- [ ] Add menu screenshot (`docs/screenshots/menu.png`)
- [ ] Add city scene screenshot (`docs/screenshots/city.png`)
- [ ] Add final boss screenshot/GIF (`docs/screenshots/boss.gif`)

Example format (after adding files):

```md
![Menu](docs/screenshots/menu.png)
![City](docs/screenshots/city.png)
![Final boss](docs/screenshots/boss.gif)
```

### My contribution
<!-- Information provided by the project author. -->
- Entire final boss scene (`FinalBossScene`): sprites/art and code.
- Changes made in this GitHub repository (as reported by the project author).
- `TODO (recommended): list concrete changes and separate your work from teammates' work for a clearer CV presentation.`

### Third-party credits and licenses
Resources identified in the project (review before publishing):

- **Game sprites/images**: as reported by the author, created by the author or teammates, inspired by Spider-Man. `TODO: confirm exact authorship per asset/folder and make sure no material was copied directly.`
- **Audio/music**: the author stated they are free. **Quick name/source review (final verification pending):** some files have copyright risk and should be reviewed/replaced before public release:
  - `Assets/Resources/Sounds/Comun/Marvel's Spider-Man (PS4) - Pause (Menu) Theme Music_Song.mp3` — name suggests music from *Marvel's Spider-Man* (PS4, Sony/Insomniac; composer John Paesano). **Do not assume free redistribution rights.**
  - `Assets/Resources/Sounds/Comun/Uh minecraft Dead Sound effect_3Iv4rGPmUZk.mp3` — name suggests a *Minecraft* effect (Mojang/Microsoft). **Likely copyrighted; do not assume free use.**
  - `Assets/Resources/Sounds/FinalBossScene/Creepy Wind - Sound Effect [Perfect Cut]_-bYltbDJDVQ.mp3` and other YouTube-ID-like filenames — **source/license must be confirmed**.
  - `Assets/Resources/Sounds/FinalBossScene/most-stormy-howling-wind-110211.mp3` and `Assets/Resources/Sounds/CityScene/running-on-small-gravel-97640.mp3` — names match Pixabay sounds (Liecio / AudioPapkin). Pixabay allows use under its terms; **keep source/license proof when publishing**.
  - Remaining audio files (`coche*.mp3`, `frenos.mp3`, `bocina.mp3`, `campana.mp3`, `Final Boss.mp3`, `sewer_drain.mp3`, `Acid Sound Effect.mp3`, `Música y Ambiente juego.mp3`, `fondoCiudad.mp3`, etc.) — **source/license still pending confirmation**.
- **TextMesh Pro / Liberation Sans**: fonts/resources included with TextMesh Pro. `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` contains SIL Open Font License 1.1.
- **JMO Assets - Cartoon FX (legacy) / Cartoon FX Remaster FREE**: included under `Assets/JMO Assets/`. Included readmes credit Jean Moreno and point to Unity Asset Store terms/EULA (https://unity.com/legal/as-terms) for Remaster FREE. **Confirm exact license/terms for the imported version before public release.**
- **EmojiOne (sample in TextMesh Pro Sprites)**: `Assets/TextMesh Pro/Sprites/EmojiOne Attribution.txt` points to https://www.emojione.com/ and asks to review licensing terms. **Still needs confirmation.**

Still to confirm (tell me and I’ll document it):
- **Video** `Assets/Resources/Videos/intro_v1.mp4`: author/source/license.
- **Fonts in `Assets/Resources/Fonts/`**: source/license.
- **Sprite authorship by folder/person**: for more precise credits.
- **Any asset downloaded from the Asset Store, itch.io, asset websites, etc.**: source and license.

If any resource does not have a clear redistribution license, replace or remove it before publishing the demo/repository.

### Local build status (portfolio prep)
- Windows build generated locally at: `Builds/Demo-Windows/` (not committed to Git).
- Local ZIP prepared for Release: `Builds/SpiderFake-Demo-Windows.zip` (not committed to Git).
- Build settings configured to include only the 4 requested scenes.
- Manual verification reported by the author: OK.
