import pathlib
import CSharpGenerator

RESOURCES = {
    "Assets\\UserInterface\\Logo.ico" : "Resources\\Logo.ico"
}

PACKAGES = {
    "Microsoft.Extensions.DependencyInjection": "10.0.12",
    "CommunityToolkit.Mvvm": "8.4.2",
    "System.CommandLine": "2.0.14",
    "SharpYaml": "3.16.0",
}

PROJECTS = [
    CSharpGenerator.Project(
        name="NexusPipeline",
        folder="Pipeline",
        template="library",
        framework="net9.0",
        packages=[
            "Microsoft.Extensions.DependencyInjection",
            "System.CommandLine",
            "SharpYaml",
        ]
    ),
    CSharpGenerator.Project(
        name="NexusPipeline.Common",
        folder="",
        template="library",
        framework="net9.0",
        references=[
            "NexusPipeline",
        ] 
    ),
    CSharpGenerator.Project(
        name="NexusPipeline.Extension",
        folder="Misc",
        template="library",
        framework="net9.0",
        references=[
            "NexusPipeline",
            "NexusPipeline.Common",
        ] 
    ),
    CSharpGenerator.Project(
        name="NexusCLI",
        folder="Pipeline",
        template="console",
        framework="net9.0",
        references=[
            "NexusPipeline",
        ],
    ),
    CSharpGenerator.Project(
        name="NexusLauncher",
        folder="Pipeline",
        template="wpf",
        framework="net9.0-windows",
        application_icon="$(NexusRoot)Assets\\UserInterface\\Logo.ico",
        references=[
            "NexusPipeline",
        ],
        packages=[
            "CommunityToolkit.Mvvm",
        ],
        resources=[
           "Assets\\UserInterface\\Logo.ico",
        ],
    ),
]

BUILD_PROPS = """<Project>
  <PropertyGroup Condition="'$(MSBuildProjectExtension)' == '.csproj'">
    <NexusRoot>$(MSBuildThisFileDirectory)..\\</NexusRoot>

    <LangVersion>preview</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <Configurations>Debug;Release;Distrib</Configurations>
    <Platforms>AnyCPU</Platforms>
    <OutputPath>$(NexusRoot)\\builds\\binaries\\$(MSBuildProjectName)_$(Configuration)\\</OutputPath>
    <BaseIntermediateOutputPath>$(NexusRoot)\\builds\\intermediates\\$(MSBuildProjectName)_$(Configuration)\\</BaseIntermediateOutputPath>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath>
    <RunWorkingDirectory>$(NexusRoot)</RunWorkingDirectory>
  </PropertyGroup>

  <PropertyGroup Condition="'$(MSBuildProjectExtension)' == '.csproj' and '$(Configuration)' == 'Debug'">
      <DefineConstants>$(DefineConstants);NX_DEBUG</DefineConstants>
      <DebugSymbols>true</DebugSymbols>
      <DebugType>portable</DebugType>
      <Optimize>false</Optimize>
  </PropertyGroup>

  <PropertyGroup Condition="'$(MSBuildProjectExtension)' == '.csproj' and '$(Configuration)' == 'Release'">
      <DefineConstants>$(DefineConstants);NX_RELEASE</DefineConstants>
      <DebugSymbols>true</DebugSymbols>
      <DebugType>portable</DebugType>
      <Optimize>true</Optimize>
  </PropertyGroup>

  <PropertyGroup Condition="'$(MSBuildProjectExtension)' == '.csproj' and '$(Configuration)' == 'Distrib'">
      <DefineConstants>$(DefineConstants);NX_DISTRIB</DefineConstants>
      <DebugSymbols>false</DebugSymbols>
      <DebugType>none</DebugType>
      <Optimize>true</Optimize>
  </PropertyGroup>

  <Target Name="PostBuild" AfterTargets="Build" Condition="'$(MSBuildProjectExtension)' == '.csproj'">
    <Exec Command="$(NexusRoot)\\Scripts\\Build\\Steps\\PostBuild.bat $(MSBuildProjectName)_$(Configuration) $(TargetFileName)" />
  </Target>
</Project>"""

if __name__ == "__main__":
    root = pathlib.Path(__file__).resolve().parents[2]
    CSharpGenerator.generate(root, "NexusPipeline.sln", PROJECTS, PACKAGES, RESOURCES, BUILD_PROPS)