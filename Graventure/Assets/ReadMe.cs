// physical assets and textures for the project are in prefabs and resources folders.
//in the prefabs folder, there is the InUse and the SourceMaterials folder. One is the used prefabs, one is the other prefabs that are being used inside the main prefabs.
//The resources folder has all the fbx files and textures. textures are in a sub folder. and AnimationControllers are in a sub folder as well. The fbx files and actual animations are in the main resources folder.
//The Scripts folder has two subfolders. One holds scriptableObjects for the level settings presets, and the other holds scripts for the player's and enemies' movement, actions, and interactions. 
//The other scripts are in the main folder.

//controls are handles with the inputsystems, unity's new input system. It also takes ray casting because it is designed for the phone. 
//to use one set of controls or the other you need to change a few things in the player script. There are two comments inside the script that explain what to change. but it swaps between the arrowkeys and the touch controls. 