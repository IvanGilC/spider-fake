# Spider-Man 2D (prototipo Unity)

> **Nota / Note:** Este README se preparó para presentación en portafolio. Queda pendiente añadir capturas/GIF de gameplay (ver la sección correspondiente).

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
- **Descarga de demo (Release):** https://github.com/IvanGilC/spider-fake/releases/tag/v0.1.0-demo

Pasos para ejecutar la demo:
1. Descarga `SpiderFake-Demo-Windows.zip` desde la página de Releases.
2. Extrae el ZIP en una carpeta local.
3. Ejecuta `ManSpider.exe`.

**Requisitos:** Windows 10/11 de 64 bits. No necesita instalación ni Unity (ZIP portable, sin instalador). Al no estar firmado, Windows SmartScreen puede mostrar un aviso: pulsa *Más información → Ejecutar de todas formas*.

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
- **Audio/música**: según el autor, todos los sonidos usados son de origen público.
  - `Assets/Resources/Sounds/Comun/menu_music.mp3` y `death_sound.mp3` sustituyen a los antiguos temas de *Marvel's Spider-Man* (PS4) y *Minecraft*.
  - Varios efectos (`running-on-small-gravel-97640.mp3`, `most-stormy-howling-wind-110211.mp3`, etc.) provienen de bancos de sonido libres como Pixabay; conviene conservar la fuente de cada archivo por si se solicita.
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
- Build de Windows generada localmente en: `Builds/ManSpider_v1/` (no incluida en Git).
- ZIP preparado para el Release: `Builds/SpiderFake-Demo-Windows.zip` (no incluido en Git).
- Configuración de build ajustada para incluir solo las 4 escenas indicadas.
- Verificación manual indicada por el autor: correcta.

### Licencia
- **Código y assets propios:** licencia MIT (ver [`LICENSE`](LICENSE)).
- **Assets de terceros:** no están cubiertos por esa licencia; consulta la sección de créditos.
- Proyecto fan sin ánimo comercial, no afiliado a Marvel ni Sony.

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
- **Demo download (Release):** https://github.com/IvanGilC/spider-fake/releases/tag/v0.1.0-demo

Steps to run the demo:
1. Download `SpiderFake-Demo-Windows.zip` from the Releases page.
2. Extract the ZIP to a local folder.
3. Run `ManSpider.exe`.

**Requirements:** 64-bit Windows 10/11. No installation or Unity required (portable ZIP, no installer). The executable is unsigned, so Windows SmartScreen may show a warning: click *More info → Run anyway*.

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
- **Audio/music**: as confirmed by the author, all sounds used are public-domain/public-origin assets.
  - `Assets/Resources/Sounds/Comun/menu_music.mp3` and `death_sound.mp3` replace the previous *Marvel's Spider-Man* (PS4) and *Minecraft* tracks.
  - Several effects (`running-on-small-gravel-97640.mp3`, `most-stormy-howling-wind-110211.mp3`, etc.) come from free sound banks such as Pixabay; keeping the source of each file is recommended.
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
- Windows build generated locally at: `Builds/ManSpider_v1/` (not committed to Git).
- ZIP prepared for the Release: `Builds/SpiderFake-Demo-Windows.zip` (not committed to Git).
- Build settings configured to include only the 4 requested scenes.
- Manual verification reported by the author: OK.

### License
- **Code and original assets:** MIT license (see [`LICENSE`](LICENSE)).
- **Third-party assets:** not covered by that license; see the credits section.
- Non-commercial fan project, not affiliated with Marvel or Sony.
