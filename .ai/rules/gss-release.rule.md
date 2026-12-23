---
name: gss-release
kind: rule
description: "Godot Sharp Some release rules: sdk_* release branches, clean versions, the manual release steps and the checks of NuGet and the Godot Asset Library. In force when releasing a version of this repository or touching its release branches."
load: trigger
applyTo: "**"
---

# Godot Sharp Some Release Rules

These rules override the ai-kit `git.rule.md` (GIT-02 release branches), `versioning.rule.md`
(dev releases below 1.0) and the release skill's `cmd/Publish-Release.ps1` flow, in this repository only.

## GSSR-01 · Release branches by SDK

- A release branch is named after the Godot .NET SDK line it serves: `sdk_<major>.<minor>`
  (`sdk_3.3`, `sdk_4.1`, `sdk_4.8`), never `rel/*` or `release/*`.
- Every `sdk_*` branch is a release branch: GIT-08 applies, never delete one unasked.
- The newest line is cut from `main`; an older line takes bug fixes only, released from its branch.

## GSSR-02 · Versions

- `main` carries the next MINOR with `-dev`, always above every release.
- A release is a clean version with an annotated tag `vX.Y.Z`, also below 1.0; never `-dev`.
- `cmd/Publish-Release.ps1` does not know `sdk_*` branches and would cut a `-dev` release: release by hand.

## GSSR-03 · Release steps

1. On `main`: update the version table in `README.md` (branch, version, NuGet link) in its own commit.
2. Create `sdk_X.Y` from `main` (or switch to the existing line), set `product_version.props` to the
   clean version, commit `product: bump to version X.Y.Z`, tag `git tag -a vX.Y.Z -m vX.Y.Z`.
3. On `main`: raise the version to the next MINOR `-dev` (`product: bump to version X.Y+1.0-dev`).
4. Push `main`, the `sdk_X.Y` branch, then the tag. The tag starts the Release workflow:
   lint, build, benchmark, docs, GitHub release, NuGet, Godot Asset Library.
5. A fix made on `main` that the line needs is cherry-picked to its `sdk_*` branch.

## GSSR-04 · Checks after the release

The release is done only when every check passes:

1. The Release workflow run of the tag succeeded in every job.
2. The GitHub release exists, neither draft nor prerelease.
3. NuGet, for each library of `src/code/`: `https://api.nuget.org/v3-flatcontainer/<id>/<version>/<id>.<version>.nupkg`,
   the id in lowercase, returns 200. Validation and indexing take up to an hour; a push the log reports as done is not yet a published package.
4. Godot Asset Library: the release **updates** asset
   [1748](https://godotengine.org/asset-library/asset/1748), for every SDK line `4.x`; never create a new asset.
   `https://godotengine.org/asset-library/api/asset/edit?asset=1748` lists the new edit with the released
   `version_string` and `godot_version`. The edit waits for a moderator.

## GSSR-05 · Published content

- The asset holds the Drawing2D library only (`.gitattributes`); the other libraries are on NuGet only.
- `.github/asset-template.json.hb` states the `godot_version` of the line being released and links images
  and the icon through `{{env.DOWNLOAD_COMMIT}}` (DOC-08).
- Previews are updated by their `preview_id`; a missing id fails the publish, so an old preview is deleted
  by hand on the asset's page.
- The NuGet readme is the project's `readme.md` with repository links pinned to the packed commit by the
  `PackReadmePinnedToCommit` target in `src/code/Directory.Build.targets` (DOC-08).
