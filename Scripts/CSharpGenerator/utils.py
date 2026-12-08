import subprocess
import pathlib
import xml.etree.ElementTree as ET

def get_root(file:str) -> pathlib.Path:
    return pathlib.Path(file).resolve().parents[2]

def run_dotnet(*args) -> None:
    subprocess.run(["dotnet", *args], check=True)

def create_file(path: pathlib.Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)

    path.write_text(content, encoding="utf-8")

def create_xml(path: pathlib.Path, root:ET.Element) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)

    tree = ET.ElementTree(root)
    ET.indent(tree, space="  ")
    tree.write(path, encoding="utf-8", xml_declaration=True)