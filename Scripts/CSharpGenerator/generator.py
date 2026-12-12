import pathlib
import re
import uuid
import xml.etree.ElementTree as ET

from . import utils
from . import default
from .project import Project

def generate_build_props(path: pathlib.Path, text:str) -> None:
    utils.create_file(path / "Directory.Build.props", text)

def generate_csproj(path: pathlib.Path, project: Project, packages:dict, resources:dict) -> None:
    project_dir = path / project.name
    project_dir.mkdir(parents=True, exist_ok=True)

    root = ET.Element("Project", {"Sdk": "Microsoft.NET.Sdk"})

    properties = ET.SubElement(root, "PropertyGroup")
    if project.template == "wpf":
        ET.SubElement(properties, "OutputType").text = "WinExe"
        ET.SubElement(properties, "UseWPF").text = "true"
    elif project.template == "console":
        ET.SubElement(properties, "OutputType").text = "Exe"
    else:
        ET.SubElement(properties, "OutputType").text = "Library"
    ET.SubElement(properties, "TargetFramework").text = project.framework
    if project.application_icon:
        ET.SubElement(properties, "ApplicationIcon").text = project.application_icon

    if project.internal_references:
        group = ET.SubElement(root, "ItemGroup")
        for reference in project.internal_references:
            reference_path = pathlib.Path("..") / reference / f"{reference}.csproj"
            ET.SubElement(group, "ProjectReference", {"Include": reference_path.as_posix()})

    if project.external_references:
        group = ET.SubElement(root, "ItemGroup")
        for referenceName, referencePath in project.external_references.items():
            reference = ET.SubElement(group, "Reference", {"Include": referenceName})
            ET.SubElement(reference, "HintPath").text = referencePath

    if project.packages:
        group = ET.SubElement(root, "ItemGroup")
        for package in project.packages:
            ET.SubElement(group, "PackageReference", {"Include": package, "Version": packages[package]})

    if project.resources:
        group = ET.SubElement(root, "ItemGroup")
        for resource in project.resources:
            ET.SubElement(group, "Resource", {"Include": f"..\\..\\{resource}", "Link": resources[resource]})

    utils.create_xml(project_dir / f"{project.name}.csproj", root)

def add_csproj(path: pathlib.Path, path_projects: pathlib.Path, project: Project) -> None:
    content = path.read_text(encoding="utf-8-sig")

    project_path = (path_projects / project.name / f"{project.name}.csproj").relative_to(path.parent).as_posix().replace("/", "\\")
    if f'"{project.name}", "{project_path}"' in content:
        return


    guid = "{" + str(uuid.uuid4()).upper() + "}"
    declaration = (f'Project("{default.CSHARP_PROJECT_TYPE}") = "{project.name}", 'f'"{project_path}", "{guid}"\nEndProject\n')
    content = content.replace("Global\n", declaration + "Global\n", 1)

    section = re.search(r"GlobalSection\(SolutionConfigurationPlatforms\).*?\n(.*?)\n\s*EndGlobalSection", content, re.DOTALL)
    if section:
        mappings = []
        configurations = re.findall(r"^\s*(.+?)\s*=", section.group(1), re.MULTILINE)
        for config in configurations:
            name = config.split("|")[0].strip()
            mappings.append(f"\t\t{guid}.{config}.ActiveCfg = {name}|Any CPU")
            mappings.append(f"\t\t{guid}.{config}.Build.0 = {name}|Any CPU")

        marker = "GlobalSection(ProjectConfigurationPlatforms) = postSolution\n"
        if marker in content:
            content = content.replace(marker, marker + "\n".join(mappings) + "\n", 1)
        else:
            section_text = ("\tGlobalSection(ProjectConfigurationPlatforms) = postSolution\n" + "\n".join(mappings) + "\n\tEndGlobalSection\n")
            content = content.replace("Global\n", "Global\n" + section_text, 1)

    if project.folder:
        folder = re.search(rf'^Project\("{re.escape(default.SOLUTION_FOLDER_TYPE)}"\)\s*=\s*"{re.escape(project.folder)}".*?"(\{{[^"]+\}})"', content, re.MULTILINE)
        if folder:
            folder_guid = folder.group(1)
        else:
            folder_guid = "{" + str(uuid.uuid4()).upper() + "}"
            content = content.replace("Global\n", f'Project("{default.SOLUTION_FOLDER_TYPE}") = "{project.folder}", "{project.folder}", "{folder_guid}"\nEndProject\nGlobal\n', 1)

        nested = re.search(r"(\t*GlobalSection\(NestedProjects\)\s*=\s*preSolution\n)(.*?)(\t*EndGlobalSection)", content, re.DOTALL)
        mapping = f"\t\t{guid} = {folder_guid}\n"

        if nested:
            content = content[:nested.end(2)] + mapping + content[nested.end(2):]
        else:
            nested_section = ("\tGlobalSection(NestedProjects) = preSolution\n" + mapping + "\tEndGlobalSection\n")
            content = content.replace("EndGlobal", nested_section + "EndGlobal", 1)
            
    path.write_text(content, encoding="utf-8")

def add_solution_configuration(path: pathlib.Path) -> None:
    content = path.read_text(encoding="utf-8-sig")

    if not re.search(r"^\s*Distrib\|", content, re.MULTILINE):
        content = content.replace("GlobalSection(SolutionConfigurationPlatforms) = preSolution\n", "GlobalSection(SolutionConfigurationPlatforms) = preSolution\n\t\tDistrib|Any CPU = Distrib|Any CPU\n", 1)

    path.write_text(content, encoding="utf-8")

def generate_solution(path: pathlib.Path, path_projects:pathlib.Path, name: str, projects:list) -> None:
    solution = path / name

    if not solution.exists():
        utils.run_dotnet("new", "sln", "--name", pathlib.Path(name).stem, "--output", str(path))
        add_solution_configuration(solution)

    for project in projects:
        add_csproj(solution, path_projects, project)

def generate(root:pathlib.Path, solution:str, projects:dict, packages:dict, resources:dict, props:str) -> None:
    sources = root / "Sources"

    generate_build_props(sources, props)

    for project in projects:
        generate_csproj(sources, project, packages, resources)

    generate_solution(root, sources, solution, projects)