# Nexus Pipeline

Nexus Pipeline is a C# application designed to manage and automate the development workflows of Nexus projects.

Its goal is to provide a unified set of tools for project management, build automation, and deployment.
It consists of a shared utilities library, a cross-platform CLI, and a Windows-only WPF application called Nexus Launcher.

# Supported Platforms, Compilers & Requirements

Nexus Pipeline and its CLI are cross-platform and support Windows, Linux, and macOS.
Nexus Launcher is currently supported on **Windows only**, as it relies on WPF.

# How To install ?

All Nexus projects rely on NexusPipeline for their development workflows, including NexusPipeline itself.
For this reason, you must first download the prebuilt version available on the [GitHub Releases](https://github.com/PDhelsen/NexusPipeline/releases) page.

# How To setup ?

Once installed, NexusPipeline needs to be configured to locate the required software and paths used to execute its commands.
To simplify this process, I strongly recommend running the project.setup command through Nexus Launcher and providing the requested information.

This command automatically configures the pipeline by performing the following operations:
- Download Nexus projects: Downloads Nexus Framework, Nexus Engine, Nexus Sandbox, and NexusPipeline into the configured project directory.
- Track projects: Registers the downloaded projects with NexusPipeline so they can be managed through the CLI and Launcher.
- Configure environment variables: Adds NexusPipeline to the system environment variables, allowing the CLI to be executed from anywhere.
- Resolve installed software: Locates the required development tools and their installation paths.
    - You can either provide a specific installation path or let the pipeline search for common/default installation directories.
    - If Premake cannot be found, NexusPipeline automatically downloads it from its official website.

# How To Use?

Once the setup is complete and the projects are tracked, you are ready to use NexusPipeline to manage and build the Nexus projects.
This workflow ensures that projects are properly generated, built, packaged, and deployed before being used as dependencies by other projects.

All projects follow the same general workflow:
- Cleanup (project.cleanup)
Cleans the project by removing generated and temporary local files.
- Generate Solution (generate.solution)
Generates the Visual Studio solution and project files. Once completed, you can open the solution in Visual Studio.
- Build (generate.build)
Builds the project binaries using the generated solution.
- Package (generate.package)
Packages the project into its builds/package directory. This step gathers the compiled binaries and required project data into a distributable package ready for deployment.
- Deploy (project.deploy)
Deploys the package into the configured Resource/Installs directory. This makes the project available for other Nexus projects to reference.

## CLI

To use the CLI, you can execute NexusCLi.exe <ProjectRootPath> command -arg1 val1 -arg2 val2 ...

## Configurations

All the pipeline configurations files are stored in Configs/Pipeline, those are yaml that can be edited.
Pipeline.pipeline store the generale pipeline configuration
User.pipeline store information relative to your machine (like installed software path, or tracked project)
Project.pipline store information relative to the current project.