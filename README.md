# Nexus Pipeline

Nexus Pipeline is a C# application designed to manage and automate the development workflows of Nexus projects.

Its goal is to provide a unified set of tools for project management, build automation, and deployment.
It consists of a shared utilities library, a cross-platform CLI, and a Windows-only WPF application called Nexus Launcher.

# Supported Platforms, Compilers & Requirements

Nexus Pipeline and its CLI are cross-platform and support Windows, Linux, and macOS.
Nexus Launcher is currently supported on **Windows only**, as it relies on WPF.

# How To install ?

All Nexus projects rely on NexusPipeline for their development workflows, including NexusPipeline itself.

Because of this dependency, the initial installation is a bit hacky and requires a few manual steps to bootstrap the pipeline. 
Once the initial build is complete, all subsequent builds and deployments can be handled directly through NexusPipeline.

## Initial Installation (Bootstrap)

After cloning the NexusPipeline repository, the following temporary modifications are required to perform the initial build.

1. Temporarily modify Configs/Solution/Solution.py.

Add the following lines at the beginning of the file.

"""

import sys
from pathlib import Path
sys.path.append(str(Path(__file__).resolve().parents[2] / "Scripts"))

"""

This allows the solution generator to locate the pipeline's Python scripts during the initial setup.

2. Temporarily modify Scripts/CSharpGenerator/default.py.

Remove the following MSBuild target from the bottom of the file.

"""

Exec Command="nexuscli.exe $(NexusRoot) generate.postbuild -name $(MSBuildProjectName) -platform $(Platform) -configuration $(Configuration)" 

"""

This prevents the initial build from attempting to execute the Nexus CLI before it has been built and deployed.


3. Generate the Visual Studio solution.

From the repository root, execute:

"""

python Configs/Solution/Solution.py

"""

4. Build the solution.

Open the generated solution in Visual Studio and build it using your desired configuration.

5. Manually deploy the NexusPipeline extension.


Copy the contents of:

build/binaries/NexusPipeline.Extension_AnyCPU_#Config#

into:

build/artifacts

Replace #Config# with the selected build configuration (Debug or Release).

This step makes the extension available to the Launcher during the initial bootstrap.

6. Launch Nexus Launcher.

Start Nexus Launcher using Visual Studio (F5) or by executing its built executable.

7. Package and deploy NexusPipeline.

From the Launcher, execute the following commands:

generate.package

Packages NexusPipeline into a standalone distribution.

project.deploy

Deploys the generated package to the specified destination directory. Set AddToPath to true to automatically add the deployment directory to your system's PATH environment variable.

Once these steps are complete, NexusPipeline and its CLI should be available from the deployment directory.

8. Revert the temporary modifications.

Restore the original contents of the two files modified during the bootstrap process.


The initial installation is now complete. All subsequent builds, packaging, and deployments can be performed using the deployed version of NexusPipeline.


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