# Nexus Pipeline

Nexus Pipeline is a small C# library used to manage Nexus projects. Its goal is to handle the build pipeline and the projects management utilities.
It provides a common utilities library, as well as a CLI and a WPF application.

# Supported Platform, Compiler,  Requirements

Nexus Pipeline is cross platform as well as the CLI.
Nexus Launcher is Windows only.

# How to build ?

Run the Scripts/Solution/Solution.bat to generate the Visual Studio files, then run the Scripts/Build/Command/Build* to build the solution.
Finally in order to use the pipeline application to manage the others projects (i.e. NexusEngine), run the Scripts/Deploy <path>. This last step will copy the binaries and the includes to the provided path and ask the user to store that path into the environment variable, that will make the pipeline a standalone application.
