# Quiet County (working title): Stage 1

**Status: written but never compiled or run.** The first cloud build is the first real test.

Original zombie survival VR game for Meta Quest 3S. Unity 6.3 LTS, OpenXR + Meta XR Core SDK 207.

## Build and install using only an iPhone

Use Safari. If a GitHub screen is missing options, choose "Request Desktop Website".

### A. Accounts (once)
1. GitHub: make a **private** repository (free).
2. Unity ID: create one at unity.com with a password used nowhere else, and accept the free Personal license terms if asked.
   You must be eligible for Unity Personal. The cloud build signs in with email and password.
3. Meta: register at developers.meta.com, create or join a developer team, verify your account.

### B. Put the project on GitHub
1. In the repository: Add file > Upload files > choose `QuietCounty_Stage1.zip` from Files > Commit.
   Do not unzip it.
2. Add file > Create new file. Name it `.github/workflows/build-apk.yml`, paste the whole of
   `build-apk.yml`, commit.

### C. Add secrets
Repository Settings > Secrets and variables > Actions > New repository secret:

| Name | Value |
| --- | --- |
| UNITY_USERNAME | Unity ID email |
| UNITY_PASSWORD | Unity ID password |
| KEYSTORE_PASSWORD | a new password, 6+ characters; save it |

### D. Make your signing key (once)
1. Actions > Quiet County > Run workflow > `create-signing-key`.
2. Open the finished run, download `signing-key`, open the zip in Files, open the text file, copy all of it.
3. Add it as secret `KEYSTORE_BASE64`. Keep a copy somewhere private; updates need the same key.

### E. Build
Actions > Quiet County > Run workflow > `build`. Allow 20 to 60 minutes.
If it goes red, open the run, open the "Show errors" step and screenshot it (or send the `apk-and-logs` file).

GitHub's free private-repo minutes are limited, so check your usage under Billing.

### F. Get it onto the Quest 3S
1. Meta developer dashboard: create a Quest app. Under its API page copy the App ID and App Secret.
2. Add secrets `META_APP_ID` and `META_APP_SECRET`, then run `build` again. It uploads to the ALPHA channel.
3. Dashboard > Distribution > Release Channels > ALPHA: invite the email of the account on your headset.
4. Accept the invite, then install Quiet County from the headset Library.

Developer Mode and USB cables are not needed for this route. The dashboard may ask you to complete
extra forms (for example data use or age group) before it accepts the upload.

### If you get a computer later
Install Unity 6.3 LTS with Android Build Support, add this folder as a project, run
menu Quiet County > 1 Set Up Project, restart Unity, then Quiet County > 2 Build APK,
and `adb install -r Builds/QuietCounty.apk`.

## Controls (Touch Plus)
| Input | Action |
| --- | --- |
| Left stick | Walk (smooth mode) |
| Right stick left/right | Turn |
| Right stick forward, release | Teleport (teleport mode) |
| Left menu button | Settings menu |
| X | Smooth / teleport |
| Y | Walk speed |
| B | Snap / smooth turn (closes the menu when open) |
| A or right trigger | Select in menu |

## Headset test checklist
- [ ] Opens in VR, not as a flat window
- [ ] Floor height is right; head and both hands track
- [ ] Smooth walking, both head- and hand-directed, all three speeds
- [ ] Teleport: green on floor, red on walls and tables; lands where aimed
- [ ] Snap turn at 30/45/90; smooth turn at all speeds
- [ ] Walls stop you, including when you physically lean into them
- [ ] Vignette appears while moving and turning, in both eyes, and fades when still
- [ ] Menu opens, every row changes, settings survive an app restart
- [ ] Vibration on buttons, snap turn, teleport and wall bump; Off silences it
- [ ] Holds 72 FPS (turn on the metrics overlay with OVR Metrics Tool)

## Layout
    Assets/Scripts/Player    movement
    Assets/Scripts/VR        tracking, bindings, haptics, vignette, Quest performance
    Assets/Scripts/UI        settings menu
    Assets/Scripts/Settings  saved options
    Assets/Scripts/Gameplay  data foundations for Stage 2+ (not used in the scene yet)
    Assets/Editor            one-click project setup and APK build
    Assets/Shaders           vignette
    CI                       cloud build workflow
    Assets/Art/Textures      original surface textures (first pass)
    tools/textures.py        regenerates the textures
    docs                     roadmap, asset rules, world and vehicle requirements

The test yard is a **graybox for testing movement**: textured boxes and block hands, not finished models.
