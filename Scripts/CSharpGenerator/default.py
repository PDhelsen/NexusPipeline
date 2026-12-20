CSHARP_PROJECT_TYPE = "{9A19103F-16F7-4668-BE54-9A1E7A4F7556}"
CPP_PROJECT_TYPE = "{8BC9CEB8-8B4A-11D0-8D11-00A0C91BC942}"
SOLUTION_FOLDER_TYPE = "{2150E333-8FDC-42A3-9474-1A3956D46DE8}"

BUILD_PROPS = """<Project>
  <PropertyGroup Condition="'$(MSBuildProjectExtension)' == '.csproj'">
    <NexusRoot>$(MSBuildThisFileDirectory)..\\</NexusRoot>

    <LangVersion>preview</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <Configurations>Debug;Release;Distrib</Configurations>
    <Platforms>AnyCPU</Platforms>
    <OutputPath>$(NexusRoot)\\builds\\binaries\\$(MSBuildProjectName)_$(Platform)_$(Configuration)\\</OutputPath>
    <BaseIntermediateOutputPath>$(NexusRoot)\\builds\\intermediates\\$(MSBuildProjectName)_$(Platform)_$(Configuration)\\</BaseIntermediateOutputPath>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath>
    <RunWorkingDirectory>$(NexusRoot)</RunWorkingDirectory>
    <SatelliteResourceLanguages>en</SatelliteResourceLanguages>
    <NoWarn>$(NoWarn);CS9057</NoWarn>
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
    <Exec Command="nexuscli.exe $(NexusRoot) generate.postbuild -name $(MSBuildProjectName) -platform $(Platform) -configuration $(Configuration)" />
  </Target>
</Project>"""