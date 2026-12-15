---
name: arc-validation-packages
description: Create, update, and validate CEPLAS ARC validation packages in this F# repository. Use when editing .fsx packages, adding validation fixtures, changing package metadata, or running local validation against ARC fixtures.
---

# ARC validation packages

Use this skill for work in the CEPLAS validation package repository.

## Repository layout

- Package source: `<package-name>/<package-name>@<major>.<minor>.<patch>.fsx`
- Tests: `tests/fixtures/<fixture-name>/`
- Existing package families:
  - `ceplas-01-investigation`
  - `ceplas-02-biometadata`
  - `ceplas-03-biodata`
  - `ceplas-04-connectedData`
- Keep package versions and directories in sync.

## Create or update a package

1. Identify the package's quality level and avoid moving checks between critical and non-critical cases.
2. Know the required libraries and their responsibilities:
   - `ARCtrl` loads and represents the ARC, including investigations, studies, assays, runs, tables, and data entities.
   - `ARCtrl.QueryModel` provides query-model extensions and derived ARC views, such as `ArcTables`, data-context mapping, absolute data paths, and table I/O helpers.
   - `ARCExpect.Core` provides validation-package setup and pipeline execution types such as `Setup.ValidationPackage`, `Setup.Metadata`, and `Execute.ValidationPipeline`.
   - `Expecto` provides test containers and assertions such as `testList`, `testCase`, `Expect.isTrue`, and `Expect.isSome`.
   - `Fable.SimpleHttp` is used only when a package checks URLs or makes HTTP requests.
   
   Reference the exact versions used by the target package family. Current examples include:

   ```fsharp
   #r "nuget: ARCtrl, 3.4.0"
   #r "nuget: ARCExpect.Core, 7.0.0-alpha"
   #r "nuget: ARCtrl.QueryModel, 3.0.0-alpha.5"
   #r "nuget: Fable.SimpleHttp"
   ```

   Open namespaces only as needed:

   ```fsharp
   open ARCtrl
   open ARCtrl.QueryModel
   open Expecto
   open ARCExpect
   open System.IO
   open Fable.SimpleHttp
   ```

   Use the package currently being edited or the closest 1.0.x package as the API compatibility reference. Do not assume a newer package API is compatible with the pinned versions.
3. Copy the structure of the nearest existing package, including:
   - Package metadata frontmatter in `PACKAGE_METADATA`
   - NuGet references
   - `ARCtrl`, `ARCExpect`, and `Expecto` imports
   - An ARC load guard that reports load failures explicitly
   - Separate `criticalCases` and `nonCriticalCases`
   - `Setup.ValidationPackage(...)`
   - `Execute.ValidationPipeline(basePath = arcDir)`
4. Use descriptive test names and add comments for every test:
   - `// TestCase Critical: <criterion>`
   - `// TestCase Non-critical: <criterion>`
5. Preserve the package metadata fields: name, summary, description, semantic version, publish flag, authors, tags, and release notes.
6. For a new patch version, copy the previous version and apply the focused change. Do not overwrite or modify a published package unless the task explicitly requires correcting an existing release.
7. When local testing, replace the input setup with:

   ```fsharp
   // Local Test
   let arcDir = fsi.CommandLineArgs.[1]
   ```

   Restore or preserve the repository's normal package input convention before finishing unless the package is intentionally local-test-only.

## Validation fixtures

- Keep fixture changes minimal and self-contained.
- Add passing cases to `tests/fixtures/100-PassAll` only when they satisfy all package families under test.
- Use the existing `tests/fixtures/<number>-<description>` naming pattern for failing cases.
- If a fixture exercises one package, place its expected failure according to the repository's existing fixture structure.
- Never generate or alter real-world dataset contents merely to pass a test.

## Run local validation

Use the package and fixture version matching the change:

```bash
dotnet fsi <package>/<package>@<version>.fsx <fixture>
```

Examples:

```bash
dotnet fsi ceplas-01-investigation/ceplas-01-investigation@1.0.1.fsx tests/fixtures/100-PassAll
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-01
```

Before finishing, run at least:

- The relevant passing fixture
- The relevant failing fixture
- A load-failure fixture if ARC loading or fallback behavior changed

## Review checklist

- Package metadata and directory/version names agree.
- Critical criteria are present in `criticalCases`.
- Non-critical criteria are present in `nonCriticalCases`.
- Test comments match the actual assertion.
- ARC load failures are reported once and do not cascade into misleading metadata failures.
- No unrelated package or fixture files changed.
- The local test line is handled safely and is not left as a conflicting change.
