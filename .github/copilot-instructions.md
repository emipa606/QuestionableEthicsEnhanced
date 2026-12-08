# GitHub Copilot Instructions for RimWorld Modding Project

## Mod Overview and Purpose

**Mod Name:** Questionable Ethics Enhanced (Continued)

**Mod Description:**  
Questionable Ethics Enhanced (QEE) is a content mod that adds cloning and pawn manipulation features to RimWorld. It builds on the original Questionable Ethics mod and adds numerous enhancements and new features, including support for various other mods and improved compatibility.

**Key Features and Systems:**

- **Cloning:** Clone animals and humanoids, including traits, passions, and ideologies.
- **Brain Templating:** Apply brain templates to clones to quickly gain skills. Optional mod setting `lethalBrainScanning` (default off) makes brain scanning kill the scanned pawn and makes templates single-use (consumed on application), for one-way consciousness transfer.
- **Organ Manipulation:** Grow organs in vats and install them into pawns.
- **Vanilla Nutrient Paste Expanded pipes:** Vats can be filled from the nutrient paste pipe network; one paste unit provides `vnpeConversionAmount` (mod setting, default 33, range 1-100) units of nutrient solution/protein mash.
- **Nerve Stapling:** Instantly recruit hostile pawns.
- **Ethics and Ideology:** Choose and implement ethics and ideologies for pawns.

## Coding Patterns and Conventions

- **C# Files:**  
  - **Job Drivers:** Located in the `AI` folder. These files define custom job drivers for various tasks, such as loading vats, growing organs, maintaining vats, using brain templates, etc.
  - **Toils:** Located in the `AI` folder. These files define custom toils for job drivers.
  - **Maintain Vat Properties:** Located in the `AI` folder. This file handles properties related to maintaining vats.
  
- **XML Files:**  
  - **Defs:** Located in the `Defs` folder. These files define various game elements, such as hediffs, precepts, and other game data.

## XML Integration

- **XML Structure:**  
  XML files are used to define game elements such as hediffs, precepts, and other data. Each XML file contains a set of `Defs` that are used by the game.

- **Def Names:**  
  All def names in the mod are unique to ensure compatibility with other mods. This includes hediffs, precepts, and other game elements.

- **Integration with Vanilla:**  
  The mod integrates with vanilla RimWorld game mechanics, ensuring that the mod does not remove or alter vanilla game elements unless necessary.

## Harmony Patching

- **Harmony:**  
  The mod uses the Harmony framework to patch vanilla game methods and add custom functionality. Harmony patches are used to modify game behavior without altering the original code.

- **Patch Structure:**  
  Harmony patches are located in the `Patches` folder. Each patch file contains a set of patches for specific game methods.

- **Patch Naming:**  
  Patch files are named according to the method being patched. For example, `Patch_LoadGrower.cs` would contain patches for the `LoadGrower` method.

## Suggestions for Copilot

- **C# Coding:**  
  - Focus on creating custom job drivers and toils.
  - Use Harmony patches to modify game behavior.
  - Ensure that code follows RimWorld coding conventions and patterns.

- **XML Integration:**  
  - Focus on creating and modifying XML files to define game elements.
  - Ensure that def names are unique and do not conflict with other mods.
  - Use the XML structure to define hediffs, precepts, and other game data.

- **Compatibility:**  
  - Ensure that the mod is compatible with other mods by following RimWorld modding best practices.
  - Use the provided compatibility information to identify and address potential issues.

By following these guidelines, you can effectively use GitHub Copilot to assist with the development of the Questionable Ethics Enhanced mod. If you have any specific questions or need further assistance, feel free to ask!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

