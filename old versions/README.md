# Old versions

Earlier versions of the Unity game, kept so you can play them again or go back to them. Nothing in here is used by the current game, and nothing in here should be changed.

| Version | What it is |
| --- | --- |
| [Unity 0.8.4](Unity%200.8.4/) | The last version before 0.9.0 brought set attack rates, mana, carry weight and potion slots |

The browser game is not in here, because 0.9.0 did not change it.

## Playing an old version

1. In Unity Hub choose **Add > Add project from disk** and pick `old versions/Unity 0.8.4/unity`.
2. Open the scene `Assets/Hollowmere/Main.unity` and press Play.

Its own README and changelog are in the same folder as they were then. Pictures and links to other parts of the repository don't work in that copy.

**Saves are shared.** Every version keeps its saves in the same folder on your PC, and a game saved by a newer version may play differently or fail to load in an older one. Use a different save slot for each version. The autosave is overwritten by whichever version you play.

## Going back for good

Replace the `unity` folder at the top of the repository with `old versions/Unity 0.8.4/unity`. Or undo the pull request that added 0.9.0 with the **Revert** button on its page on GitHub. That also removes this folder, which is no longer needed then.
