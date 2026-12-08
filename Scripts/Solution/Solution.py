import CSharpGenerator

BUILD_PROPS = CSharpGenerator.BUILD_PROPS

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
        internal_references=[
            "NexusPipeline",
        ] 
    ),
    CSharpGenerator.Project(
        name="NexusPipeline.Extension",
        folder="Misc",
        template="library",
        framework="net9.0",
        internal_references=[
            "NexusPipeline",
            "NexusPipeline.Common",
        ] 
    ),
    CSharpGenerator.Project(
        name="NexusCLI",
        folder="Pipeline",
        template="console",
        framework="net9.0",
        internal_references=[
            "NexusPipeline",
        ],
    ),
    CSharpGenerator.Project(
        name="NexusLauncher",
        folder="Pipeline",
        template="wpf",
        framework="net9.0-windows",
        application_icon="$(NexusRoot)Assets\\UserInterface\\Logo.ico",
        internal_references=[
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

if __name__ == "__main__":
    CSharpGenerator.generate(CSharpGenerator.get_root(__file__), "NexusPipeline.sln", PROJECTS, PACKAGES, RESOURCES, BUILD_PROPS)