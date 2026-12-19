#!/usr/bin/env bash
# Helpers for release.yml. All input arrives through environment variables, never through
# interpolated arguments, so a tag name can't inject shell code.
#
#   release-info.sh parse   needs TAG; checks the tag, prints package, version, project,
#                           prerelease to $GITHUB_OUTPUT (or stdout when it isn't set)
#   release-info.sh deps    needs PACKAGE, NUPKG; for an add-on, checks that the BlazorBlocks
#                           version in the packed nuspec exists on nuget.org
#
# Test hooks: REPO_ROOT (default: the repository), NUGET_FLAT_CONTAINER (default: nuget.org).
set -euo pipefail

root="${REPO_ROOT:-$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)}"
flat="${NUGET_FLAT_CONTAINER:-https://api.nuget.org/v3-flatcontainer}"
out="${GITHUB_OUTPUT:-/dev/stdout}"

fail() { echo "::error::$*" >&2; exit 1; }

project_path() {
  case "$1" in
    BlazorBlocks) echo "src/BlazorBlocks/BlazorBlocks.csproj" ;;
    BlazorBlocks.Blocks.Markdown) echo "src/Blocks/Markdown/BlazorBlocks.Blocks.Markdown/BlazorBlocks.Blocks.Markdown.csproj" ;;
    BlazorBlocks.Blocks.Wysiwyg) echo "src/Blocks/Wysiwyg/BlazorBlocks.Blocks.Wysiwyg/BlazorBlocks.Blocks.Wysiwyg.csproj" ;;
    *) return 1 ;;
  esac
}

csproj_version() {
  local v
  v="$(sed -n 's|.*<Version>\([^<]*\)</Version>.*|\1|p' "$root/$1" | head -n 1 | tr -d '\r[:space:]')"
  [ -n "$v" ] || fail "No <Version> found in $1."
  echo "$v"
}

parse() {
  local tag="${TAG:-}"
  [ -n "$tag" ] || fail "TAG is not set."
  local re='^([A-Za-z0-9.]+)-v([0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z]+(\.[0-9A-Za-z]+)*)?)$'
  [[ "$tag" =~ $re ]] || fail "Tag '$tag' is not of the form <Package>-v<semver>, for example BlazorBlocks-v1.0.0."
  local package="${BASH_REMATCH[1]}" version="${BASH_REMATCH[2]}"
  local project
  project="$(project_path "$package")" || fail "Tag '$tag' names an unknown package '$package'."
  local declared
  declared="$(csproj_version "$project")"
  [ "$declared" = "$version" ] || fail "Tag version '$version' does not match <Version> '$declared' in $project."
  local prerelease=false
  [[ "$version" == *-* ]] && prerelease=true
  {
    echo "package=$package"
    echo "version=$version"
    echo "project=$project"
    echo "prerelease=$prerelease"
  } >> "$out"
}

deps() {
  local package="${PACKAGE:-}" nupkg="${NUPKG:-}"
  [ -n "$package" ] && [ -n "$nupkg" ] || fail "PACKAGE and NUPKG must be set."
  if [ "$package" = "BlazorBlocks" ]; then
    # The engine must not depend on the add-ons.
    if unzip -p "$nupkg" '*.nuspec' | grep -q 'dependency id="BlazorBlocks\.'; then
      fail "BlazorBlocks must not depend on the add-on packages."
    fi
    echo "BlazorBlocks has no add-on dependencies."
    return
  fi
  local dep
  dep="$(unzip -p "$nupkg" '*.nuspec' | sed -n 's|.*<dependency id="BlazorBlocks" version="\([^"]*\)".*|\1|p' | head -n 1)"
  [ -n "$dep" ] || fail "$package has no dependency on BlazorBlocks."
  # A bare version is a minimum ("[x, )"); only a plain version is expected here.
  dep="${dep//[\[\]() ]/}"; dep="${dep%%,*}"
  local lower
  lower="$(echo "$dep" | tr 'A-Z' 'a-z')"
  local code idx
  idx="$(mktemp)"
  code="$(curl -s -o "$idx" -w '%{http_code}' "$flat/blazorblocks/index.json" || true)"
  [ "$code" = "200" ] || fail "BlazorBlocks is not on nuget.org yet (HTTP $code). Release it first."
  if ! tr -d ' \n\r' < "$idx" | grep -q "\"$lower\""; then
    fail "$package depends on BlazorBlocks $dep, which is not on nuget.org. Release BlazorBlocks $dep first."
  fi
  echo "BlazorBlocks $dep is on nuget.org."
}

case "${1:-}" in
  parse) parse ;;
  deps) deps ;;
  *) fail "Usage: release-info.sh parse|deps" ;;
esac
