import pathlib
import xml.etree.ElementTree as ET

from . import utils
from .project import Project


def generate_solution(path: pathlib.Path, path_projects:pathlib.Path, name: str, projects:list) -> None:
    solution = path / name

    if not solution.exists():
        utils.run_dotnet("new", "sln", "--name", pathlib.Path(name).stem, "--output", str(path))

    for project in projects:
        csproj = path_projects / project.name / f"{project.name}.csproj"
        args = ["sln", str(solution), "add", str(csproj)]
        if project.folder != "":
            args.extend(["--solution-folder", project.folder])
        else:
            args.append("--in-root")
        utils.run_dotnet(*args)

    # cleanup 
    lines = solution.read_text(encoding="utf-8-sig").splitlines()
    filtered = []
    for line in lines:
        if "x86" in line or "x64" in line:
            continue
        filtered.append(line)
    solution.write_text("\n".join(filtered) + "\n", encoding="utf-8")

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

def generate_build_props(path: pathlib.Path, text:str) -> None:
    utils.create_file(path / "Directory.Build.props", text)

def generate(root:pathlib.Path, solution:str, projects:dict, packages:dict, resources:dict, props:str) -> None:
    sources = root / "Sources"

    generate_build_props(sources, props)

    for project in projects:
        generate_csproj(sources, project, packages, resources)

    generate_solution(root, sources, solution, projects)