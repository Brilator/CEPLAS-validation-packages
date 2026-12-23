
# CEPLAS validation packages

- Submit here: 
  - https://github.com/nfdi4plants/arc-validate-package-registry
  - https://avpr.nfdi4plants.org

## Design

- Incremental, but independent?
- While (chron)logically building on one another (and at least in part mutually exclusive), every package should be useful for itself 
- So even if no investigation metadata exists, one can still check for high-level (meta)data annotation

### ceplas-01-investigation/
  - checks only root ARC content and investigation
### ceplas-02-biometadata/
  - checks for existence and ISA-representation of metadata (no dataset files)
  - should at this abstraction be applicable to any lab-experimental, computational or purely consuming modeling ARC
### ceplas-03-biodata/
  - checks for existence ISA-integration of data
### ceplas-04-connectedData/
  - checks that metadata items are connected along the ISA-graph / ISA processes

## Notes

A Tiny bit of convention to make writing the description easier... 

Comment test cases like this

```fsharp
// TestCase Critical: Investigation contains contact
// TestCase Non-critical: At least one investigation contact should have role 'principal investigator'
```

to simply grep them

```bash
{
  echo "\t## Critical quality criteria"
  grep -h "TestCase Critical" *.fsx | sed 's|^[[:space:]]*// TestCase Critical: |\t- |'
  echo
  echo "\t## Non-critical quality criteria"
  grep -h "TestCase Non-critical" *.fsx | sed 's|^[[:space:]]*// TestCase Non-critical: |\t- |'
}
```


## Local test

replace `let arcDir =` line with 

```fsharp
// Local Test
let arcDir = fsi.CommandLineArgs.[1]
```

and run with

```bash
dotnet fsi ceplas-01-investigation/ceplas-01-investigation@1.0.1.fsx tests/fixtures/100-PassAll
dotnet fsi ceplas-01-investigation/ceplas-01-investigation@1.0.1.fsx tests/fixtures/101-FailLoad
dotnet fsi ceplas-01-investigation/ceplas-01-investigation@1.0.1.fsx tests/fixtures/01-Fails-01

dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/100-PassAll
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/101-FailLoad
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/02-Fails-01
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/02-Fails-02
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/02-Fails-03
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/02-Fails-04-constantFactor
dotnet fsi ceplas-02-biometadata/ceplas-02-biometadata@1.0.1.fsx tests/fixtures/02-Fails-05-emptyRunTable

dotnet fsi ceplas-03-biodata/ceplas-03-biodata@1.0.1.fsx tests/fixtures/100-PassAll
dotnet fsi ceplas-03-biodata/ceplas-03-biodata@1.0.1.fsx tests/fixtures/101-FailLoad
dotnet fsi ceplas-03-biodata/ceplas-03-biodata@1.0.1.fsx tests/fixtures/03-Fails-01

dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/100-PassAll
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/101-FailLoad
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-01
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-02-nonDAG-table
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-03-nonDAG-chain
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-04-emptyIO
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-05-runNoProtocol
dotnet fsi ceplas-04-connectedData/ceplas-04-connectedData@1.0.1.fsx tests/fixtures/04-Fails-06-emptyProtocol
```


## Test fixtures (`tests/fixtures/`)

Each `*-Fails-*` fixture is derived from `100-PassAll` and should fail only what it is meant to test (in its own package).

| Fixture | Package | Intended failure |
|---|---|---|
| `100-PassAll` | all | none |
| `101-FailLoad` | all | ARC cannot be loaded (no investigation file) |
| `01-Fails-01` | 01 | missing LICENSE/README, investigation title/description, contact details |
| `02-Fails-01` | 02 | no study/assay/run, no annotation column |
| `02-Fails-02` | 02 | missing study annotation table, titles/descriptions, measurement/technology metadata |
| `02-Fails-03` | 02 | empty table, empty columns/rows |
| `02-Fails-04-constantFactor` | 02 | Factor columns with constant values (non-critical) |
| `02-Fails-05-emptyRunTable` | 02 | run table without any annotation column (`kallisto-index`) |
| `03-Fails-01` | 03 | data paths that do not resolve |
| `04-Fails-01` | 04 | tables without Input/Output/Protocol, not connected |
| `04-Fails-02-nonDAG-table` | 04 | cycle within one table (incl. `sample1 -> sample1`) |
| `04-Fails-03-nonDAG-chain` | 04 | cycle across study -> assay -> run |
| `04-Fails-04-emptyIO` | 04 | empty Input/Output cells |
| `04-Fails-05-runNoProtocol` | 04 | run table without Protocol |
| `04-Fails-06-emptyProtocol` | 04 | empty Protocol cell |

Notes:
- The `kallisto-index` run table (output `index`, an intermediate not stored in the ARC) was removed from the fixtures, as ceplas-03 intentionally fails on referenced data paths that don't resolve. Whether intermediates must resolve is discussed in #17. To keep the genome study table connected, `kallisto-quant` has one extra row taking the genome FASTA as input.
- Only `02-Fails-05-emptyRunTable` still contains `kallisto-index` (it tests the empty run table), so it also fails ceplas-03/04 incidentally.
- `02-Fails-01`, `02-Fails-02` and `02-Fails-03` also fail other checks incidentally (they were created by cutting down `100-PassAll`).

## Repository skill

Reusable Copilot/Agent instructions for creating and validating these packages are available in [`.github/skills/arc-validation-packages/SKILL.md`](./.github/skills/arc-validation-packages/SKILL.md).
