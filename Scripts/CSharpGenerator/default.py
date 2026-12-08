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