#!/usr/bin/env python3
"""Validate the NuGet package built from this repository."""
import argparse
import xml.etree.ElementTree as xml
from pathlib import Path
from zipfile import BadZipFile, ZipFile


def require(condition, message):
    if not condition:
        raise ValueError(message)


def validate(directory, version):
    root = Path(__file__).resolve().parents[1]
    package_id = "MetaphonePtBr"
    package_name = f"{package_id}.{version}.nupkg"
    require(
        sorted(path.name for path in directory.glob("*.nupkg")) == [package_name],
        f"Expected exactly one NuGet package, {package_name}, in {directory}",
    )

    with ZipFile(directory / package_name) as package:
        members = package.namelist()
        require(len(members) == len(set(members)), "Package contains duplicate paths")
        require(package.testzip() is None, "Package contains a corrupt entry")

        nuspec = f"{package_id}.nuspec"
        require(nuspec in members, f"Missing {nuspec}")
        document = xml.fromstring(package.read(nuspec))
        metadata = document.find("{*}metadata")
        require(metadata is not None, "Missing nuspec metadata")
        require(metadata.findtext("{*}id") == package_id, "Unexpected package ID")
        require(metadata.findtext("{*}version") == version, "Unexpected package version")
        license_node = metadata.find("{*}license")
        require(
            license_node is not None
            and license_node.get("type") == "expression"
            and license_node.text == "MIT",
            "Expected an MIT license expression",
        )

        for framework in ("net10.0", "netstandard2.0"):
            assembly = f"lib/{framework}/{package_id}.dll"
            require(
                assembly in members and package.read(assembly).startswith(b"MZ"),
                f"Missing or invalid {assembly}",
            )

        icon = "metaphone-pt-br-package-icon.png"
        require(metadata.findtext("{*}readme") == "README.md", "Unexpected package README")
        require(metadata.findtext("{*}icon") == icon, "Unexpected package icon")
        for member, source in (
            ("README.md", root / "docs" / "nuget" / "README.md"),
            (icon, root / "brand" / icon),
        ):
            require(
                member in members and package.read(member) == source.read_bytes(),
                f"Missing or unexpected packaged {member}",
            )

    print(f"Validated {directory / package_name}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("version")
    args = parser.parse_args()
    try:
        validate(args.directory, args.version)
    except (ValueError, OSError, BadZipFile, xml.ParseError) as error:
        parser.exit(1, f"{error}\n")
