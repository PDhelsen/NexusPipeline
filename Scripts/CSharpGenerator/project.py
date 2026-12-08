from dataclasses import dataclass, field

@dataclass
class Project:
    name: str
    folder: str
    template: str
    framework: str
    application_icon: str | None = None

    internal_references: list[str] = field(default_factory=list)
    external_references: dict[str, str] = field(default_factory=dict)
    packages: list[str] = field(default_factory=list)
    resources: list[str] = field(default_factory=list)