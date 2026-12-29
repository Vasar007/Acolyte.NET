# Build and release Acolyte.NET

Download test packages from a pull request. Two events can send packages to NuGet.

| Start | Packages |
| --- | --- |
| Published GitHub release with a `v*` tag | `Acolyte.CSharp`, `Acolyte.FSharp` and `Acolyte.NET` with the version of the tag |
| **Run workflow** with the publish option | Any package, group or combination, with a version for each |

Both use the same workflow and need the approval of the `nuget` environment. Both accept stable versions and prereleases.

- [Follow a build](#follow-a-build)
- [Debug a package](#debug-a-package)
- [Set up the publisher](#set-up-the-publisher)
- [Publish a version](#publish-a-version)
- [Publish selected packages](#publish-selected-packages)
- [Recover a failed upload](#recover-a-failed-upload)

## Follow a build

```mermaid
flowchart TD
    PR["Pull request to master or push to master"] --> CI["Build and test"]
    PR --> Scan["CodeQL for C#"]
    CI --> Artifact["Download .nupkg and .snupkg files"]
    Release["Published release with a v tag"] --> Plan["Select packages and compare them with NuGet"]
    Manual["Run workflow with packages and versions"] --> Plan
    Plan --> Gate{"Last commit of master and builds passed?"}
    Gate -->|No| Stop["Stop before login"]
    Gate -->|Yes| Rebuild["Build the selected packages with their versions"]
    Rebuild --> Inspect{"Packages match the plan?"}
    Inspect -->|No| Stop
    Inspect -->|Yes| Publish{"Release or publish option?"}
    Publish -->|No| Dry["Stop with a table and the package files"]
    Publish -->|Yes| Approve["Approval in the nuget environment"]
    Approve --> Upload["Push packages in dependency order"]
    Upload --> Tags["Create the missing GitHub releases"]
```

| Event | Where to look |
| --- | --- |
| Pull request or push to `master` | Open the [Build run][runs] for the commit. The [build workflow][build] runs Debug and Release on Windows and Linux. [CodeQL][scan] runs separately. |
| Published release or prerelease | The [release workflow][release] requires a matching `v*` tag and a successful push build. It builds the tag again. Only the publish job can request a temporary key. |
| Manual run of the release workflow | See [Publish selected packages](#publish-selected-packages). |
| Tag push, unpublished draft or release with another tag | No NuGet upload. |

The build runs the C# and F# suites separately. Each Release job packs
the libraries, compares their public API with the last release and runs the example and the
[package tests](Sources/Tests/Acolyte.PackageTests/README.md). If the example restores a different
package, compare the local archive with the copy in the NuGet cache.
The summary of the run shows the line coverage. A separate job runs each benchmark once to check its setup.

After a release, set `PackageValidationBaselineVersion` in the [library properties][libraries]
and `AcolyteNETPackageVersion` in the [example properties][example-properties] to the new version.

To try a build, download the **packages** artifact from Windows Release.
A release uses the artifact from its own run. The [inspection script][inspect]
checks package IDs, versions, the source commit and the dependencies of
`Acolyte.NET` before login. MinVer reads the version from the tag. In a release run, the workflow sets it from the plan.
Keep the full Git history for local builds.

The [local action][tools] pins [Vtilities][guide] to one commit for every job.
Review changes to the pin in a pull request. Run the offline tests and compare the build artifacts before a pin update.

[libraries]: Sources/Libraries/Directory.Build.props
[example-properties]: Sources/Examples/Directory.Build.props
[runs]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/build.yml
[release-runs]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/release.yml
[build]: .github/workflows/build.yml
[scan]: .github/workflows/codeql-analysis.yml
[release]: .github/workflows/release.yml
[packages]: .github/nuget-packages.json
[shipped]: Sources/Analyzers/Acolyte.CSharp.Analyzers/AnalyzerReleases.Shipped.md
[tools]: .github/actions/nuget-tools/action.yml
[guide]: https://github.com/Vasar007/Vtilities/blob/feed7a65d7922a4bf30b018eac2dedd6199d32a8/Docs/Vtilities%20-%20NuGet.md
[inspect]: https://github.com/Vasar007/Vtilities/blob/feed7a65d7922a4bf30b018eac2dedd6199d32a8/Sources/NuGet/release.py
[symbols]: https://github.com/Vasar007/Vtilities/blob/feed7a65d7922a4bf30b018eac2dedd6199d32a8/Sources/NuGet/VerifySymbols.cs

## Debug a package

Each Release build produces two files per package ID. Install the
`.nupkg` as usual. The matching `.snupkg` holds the portable PDB.
The library DLL contains no embedded PDB.

1. In Visual Studio, open **Tools → Options → Debugging → Symbols**.
   Add the [NuGet symbol server](https://learn.microsoft.com/nuget/create-packages/symbol-packages-snupkg#nugetorg-symbol-server)
   at `https://symbols.nuget.org/download/symbols`.
2. Under **Debugging → General**, enable Source Link and clear
   **Enable Just My Code**. Step into a C# or F# helper.
   Source Link opens the file at the commit that produced the DLL.
3. If the debugger skips the call, open **Debug → Windows → Modules**.
   Check the symbol load information for the language DLL.
   Release optimizations can remove local variables or inline a method.

For an unpublished build, extract `lib/net10.0` from the matching
`.snupkg` in the same artifact. Add that local PDB directory to the
debugger's symbol locations. The [shared verifier][symbols]
compares the DLL, PDB and tracked sources with the Git commit.

## Set up the publisher

1. Restrict creation, updates and deletion of tags that match `v*` to trusted maintainers.
   Restrict updates and deletion of tags that match `Acolyte.*`. The workflow creates them after publication.
2. In GitHub, open Settings and then Environments. Create the `nuget` environment.
3. Allow only tags that match `v*` and the branch `master` to deploy to this environment. Require a reviewer.
4. Add an environment secret named `NUGET_USER` with the NuGet profile name of the publisher.
5. On nuget.org, open [Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing).
   Use an account that can publish all packages from the [package file][packages]. The policy must also allow new packages.
6. Create a policy for owner `Vasar007`, repository `Acolyte.NET`, workflow file `release.yml` and environment `nuget`.
   Enter the file name without its directory. If the policy expires before first use, restart the activation window.

The publish job obtains a temporary key from NuGet through OpenID Connect.
Keep permanent keys out of GitHub and the repository.

## Publish a version

1. Wait for the [build][runs] to pass on the current tip of `master`.
2. Record the full commit SHA. Make sure that the new tag and the package version are free.
3. Create a GitHub release for that commit with a new tag.
   For a stable version, use `vMAJOR.MINOR.PATCH` and leave the prerelease option off.
   For a prerelease, add a SemVer suffix such as `-beta.2` or `-rc.1` and select **Set as a pre-release**.
   Include the .NET 10 requirement and any API changes in the notes.
4. Before publication, make sure that `master` still points to that commit. Publish the release.
5. Open the [release run][release-runs]. Compare the table in its summary, then approve the deployment.
6. After NuGet indexes the release, restore the exact version in a clean .NET 10 application. Test both C# and F# consumers.

Use one version tag per commit. For promotion to stable, use a new commit with a successful build.
Keep the exact case of the suffix and omit `+metadata`. The [version rules][guide] reject aliases.
Publishing a draft triggers the workflow for either release type.

## Publish selected packages

The [package file][packages] lists the packages and groups. The three main packages always need one version.
The analyzers and the conventions have versions of their own.

1. For a new version of the C# analyzers, move the rows of `AnalyzerReleases.Unshipped.md`
   to a `## Release MAJOR.MINOR.PATCH` section of [AnalyzerReleases.Shipped.md][shipped] in a pull request.
   Update the version in the README of each package that you release.
2. Wait for the builds of the last commit on `master`.
3. Open the [release workflow][release-runs] and select **Run workflow** on `master`.
   Enter the packages and versions. Leave the publish option off.

   | Entry | Result |
   | --- | --- |
   | `Acolyte.Conventions=1.0.1` | One package |
   | `analyzers=1.2.0` | Both analyzer packages |
   | `main=5.0.0` | `Acolyte.CSharp`, `Acolyte.FSharp` and `Acolyte.NET` |
   | `all=5.0.0` | Everything |
   | `all=5.0.0 analyzers=1.2.0` | Everything, with another version for the analyzers |
   | `all=5.0.0 -Acolyte.Conventions` | Everything except the conventions |

   Separate the entries with spaces. A package wins over a group, and a group wins over `all`.
4. Check the table in the run summary. It shows each package, its version and the latest version on NuGet.
   You can download the package files from the run.
5. Run the workflow again with the same text and the publish option. Compare the table, then approve the deployment.
6. The run creates a tag and a GitHub release such as `Acolyte.Conventions-v1.0.1` for each analyzer or conventions package.
   They do not become the latest release of the repository.
   For the main packages, it creates a draft. Add the notes and publish it to create the `v*` tag.
   The release workflow then finds the packages on NuGet and ends without an upload.

The run stops before the build if a tag of a selected package points at another commit.
For the main packages, the commit must have no other `v*` tag.
Start one publication at a time. GitHub keeps only one waiting run and cancels an older one.

If the last job cannot create a GitHub release, rerun only that job. It skips the releases that exist.

## Recover a failed upload

The workflow sends each package after its dependencies and all packages before symbols.
NuGet can accept an upload before the index returns it. The tool waits up to 30 minutes per group.
Each attempt that reaches the upload step saves its history in a `nuget-publish-N` artifact.

1. If publication fails, keep the original packages and journals. Wait for indexing.
2. Rerun only the failed `publish` job in the same run. It restores the journal and gets a fresh key.
   It compares the archives and sends only missing files without a prior attempt.
   Do not select **Re-run all jobs** after an upload. A rebuild can change the packages.
   For an attempt without a journal, GitHub must report the upload step as skipped or the entire job as skipped with an empty step list.
   See [journal recovery][guide].
   If the upload step failed without a journal and its log has no `attempted:` line, it sent nothing. Fix the cause and start a new run.
3. If contents differ or the journal cannot establish the previous state, stop and investigate.
   Never edit the journal, rebuild a partial release, move a published tag or start a new run to bypass the journal.
