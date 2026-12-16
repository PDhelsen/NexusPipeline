import os

import CSharpGenerator

BUILD_PROPS = CSharpGenerator.BUILD_PROPS

RESOURCES = {
}

PACKAGES = {
}

PROJECTS = [
    CSharpGenerator.Project(
        name="NexusPipeline.Extension",
        folder="Misc",
        template="library",
        framework="net9.0",
        external_references={
            "NexusPipeline" : f"{os.environ["NEXUS_PIPELINE"]}/NexusPipeline.dll",
            "NexusPipeline.Common": f"{os.environ["NEXUS_PIPELINE"]}/NexusPipeline.Common.dll",
        }
    )
]

if __name__ == "__main__":
    CSharpGenerator.generate(CSharpGenerator.get_root(__file__), "Template.sln", PROJECTS, PACKAGES, RESOURCES, BUILD_PROPS)