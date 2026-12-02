# Contributing to Big Puzzle SDK

## Linking the Unity SDK to your repository

Windows has a very useful feature for linking folders between two different locations called Symbolic Linking or "symlink". This means we can link the `Unity\BigPuzzleSDK` folder in our github repository to the actual folder inside of our Unity project which can be tracked by github automatically if any changes are made to the unity package.

1. Delete the existing `BigPuzzleSDK` folder from your unity project
    - We will be using the folder in our github repo which has the same exact contents so we can track any changes made to it

2. Locate the the paths to your repo folder and your unity folder
    - Your Unity Project path should look like this: `"C:\Unity\<PROJECT_NAME>\Assets\BigPuzzleSDK"` which we want ending in the `BigPuzzleSDK` folder
    - Your github repo path will look something like this: `"C:\Users\<USERNAME>\Documents\BigPuzzleSDK\Unity\BigPuzzleSDK"` which is point to the `Unity\BigPuzzleSDK` folder
    - It should be noted that both paths beginnings may look different for you but as long as the paths are ending in `\Assets\BigPuzzleSDK` and `BigPuzzleSDK\Unity\BigPuzzleSDK` respectively, you should be set

3. Create the Symbolic Link
    - Open Command Prompt as administrator
    - Run the symlink command with the two paths you have written down `mklink /D <UNITY_PATH> <GITHUB_PATH>` replacing each of the `<TEXT_LIKE_THIS>` with your written paths
    - The command will end up looking like this: 
    ```bash
    mklink /D "C:\Unity\<PROJECT_NAME>\Assets\BigPuzzleSDK" "C:\Users\<USERNAME>\Documents\BigPuzzleSDK\Unity\BigPuzzleSDK"
    ```
    - It is important to note that quotation marks surrounding each path are present, especially in the case of your filepaths having spaces in folder names

4. If done correct, you should see a sort of shortcut folder in your Unity projects Assets folder appear which will now work as if the files were actually there
    - This now allows us to edit the unity package files for the SDK both inside of our Unity project or directly from the Github repository and their changes will stay identical

## Building Source

Assure you are at the root folder of the repository called `\BigPuzzleSDK\`

You may build source locally in the repo to `\Mod\bin\Debug\` with:
```sh
dotnet build .\Mod\BigSDKEditorMod.sln
```

If you want the build to automatically placed in the root of your plugins folder, change the configuration to `Deploy`:
```sh
dotnet build .\Mod\BigSDKEditorMod.sln -c Deploy
```
