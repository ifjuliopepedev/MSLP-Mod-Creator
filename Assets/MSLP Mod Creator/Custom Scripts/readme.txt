SCRIPTS

Place all your scripts inside this folder. Feel free to create additional folders to organize your scripts.

IMPORTANT:

* Keep exactly ONE .asmdef file in this folder. Do not delete it.
* Its name must be unique for every mod (e.g. "YourName.YourMod"): two mods with the same assembly name break
  each other in the game. The Mod Creator offers to rename it when you export.

CREATING SCRIPTS:

To create a new script, right-click and go to:

My Sleeper > Scripts > New MonoBehaviour
Creates a ModMonoBehaviour script (a normal MonoBehaviour with access to your mod's AssetBundle and info).

My Sleeper > Scripts > New ModBehaviour
Creates a ModBehaviour script. Unlike a MonoBehaviour, a ModBehaviour runs on its own, without a GameObject.
Useful for changing or adding game functionality without attaching the script to anything.

You can also create a standard Unity MonoBehaviour yourself. It will work normally.
