# Avatar Motion Tweaker
This mod adds features for AAS animator and avatar locomotion behaviour.

![](.github/img_01.png)

# Installation
* Install [latest MelonLoader](https://github.com/LavaGang/MelonLoader)
* Get [latest release DLL](../../../releases/latest):
  * Put `AvatarMotionTweaker.dll` in `Mods` folder of game

# Usage
Available mod's settings in `Quick menu - Misc tab - Avatar Motion Tweaker`:
* **Crouch limit:** defines crouch limit; default value - `75`.
* **Prone limit:** defines prone limit; default value - `40`.

Available additional parameters for AAS animator:
* **`Moving`:** defines movement state of player; boolean.
* **`MovementSpeed`:** length of vector made of default `MovementX` and `MovementY` parameters
* **`Velocity`:** current player's movement velocity in space

Parameters can be set as local-only if start with `#` character.
