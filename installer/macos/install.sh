#!/bin/bash
# Installs Tutti Bot from its release package for the current user, without sudo. A LaunchAgent starts it at
# sign-in. Run it again or with --upgrade to replace the program; the data folder stays. Use --uninstall to
# remove the LaunchAgent and program files while keeping data, or add --remove-data to delete data as well.
#
#   installer/install.sh [--dry-run] [--upgrade | --uninstall [--remove-data]] [--install-dir <folder>]
#                        [--data-dir <folder>] [--tutti <file or folder>] [--launch-agents <folder>] [--launchctl <command>]
#
# macOS has bash 3.2, so nothing newer is used.
set -euo pipefail

label=to.tuttibot.host
install_dir="$HOME/Applications/TuttiBot"
data_dir="$HOME/Library/Application Support/TuttiBot"
agents="$HOME/Library/LaunchAgents"
launchctl=launchctl
tutti=
dry_run=
upgrade=
uninstall=
remove_data=

fail() {
  echo "$1 Nothing was changed." >&2
  exit 1
}

while [ $# -gt 0 ]; do
  case "$1" in
    --dry-run) dry_run=yes; shift; continue ;;
    --upgrade) upgrade=yes; shift; continue ;;
    --uninstall) uninstall=yes; shift; continue ;;
    --remove-data) remove_data=yes; shift; continue ;;
    --install-dir|--data-dir|--tutti|--launch-agents|--launchctl) [ -n "${2:-}" ] || fail "$1 needs a value." ;;
    *) fail "Unknown option $1." ;;
  esac
  case "$1" in
    --install-dir) install_dir=$2 ;;
    --data-dir) data_dir=$2 ;;
    --tutti) tutti=$2 ;;
    --launch-agents) agents=$2 ;;
    --launchctl) launchctl=$2 ;;
  esac
  shift 2
done

if [ -n "$remove_data" ] && [ -z "$uninstall" ]; then
  fail "--remove-data can only be used with --uninstall."
fi
if [ -n "$upgrade" ] && [ -n "$uninstall" ]; then
  fail "Cannot use --upgrade and --uninstall together."
fi

for folder in "$install_dir" "$data_dir" "$agents"; do
  case "$folder" in /*) ;; *) fail "$folder is not a full path." ;; esac
done

case "$data_dir/" in "$install_dir"/*) fail "The data folder cannot be inside the program folder, which an update replaces." ;; esac
if [ -e "$install_dir" ] && [ ! -e "$install_dir/install.json" ]; then
  fail "$install_dir holds something else than Tutti Bot."
fi

plist="$agents/$label.plist"
domain="gui/$(id -u)"

if [ -n "$uninstall" ]; then
  if [ -n "$dry_run" ]; then
    echo "Dry run. Tutti Bot would be uninstalled for this user, without sudo:"
    echo "  agent    $label in $domain (unloaded)"
    [ -e "$plist" ] && echo "  file     $plist (removed)"
    [ -e "$install_dir" ] && echo "  folder   $install_dir (removed)"
    if [ -n "$remove_data" ] && [ -e "$data_dir" ]; then
      echo "  folder   $data_dir (removed)"
    else
      echo "  folder   $data_dir (kept)"
    fi
    echo "Nothing was changed."
    exit 0
  fi

  "$launchctl" bootout "$domain/$label" >/dev/null 2>&1 || true
  rm -f "$plist"
  [ -e "$install_dir" ] && rm -rf "$install_dir"
  if [ -n "$remove_data" ] && [ -e "$data_dir" ]; then
    rm -rf "$data_dir"
    echo "Tutti Bot and its data have been removed."
  else
    echo "Tutti Bot has been removed. Your data remains in $data_dir."
  fi
  exit 0
fi

if [ -n "$upgrade" ] && [ ! -e "$install_dir/install.json" ]; then
  fail "Tutti Bot is not installed in $install_dir."
fi

# 1. Everything is checked before the first change.
command -v node >/dev/null || fail "Node.js 22 or later is missing. Install it from https://nodejs.org."
# The path itself, because a version manager puts a link in PATH that lasts only as long as the shell.
node=$(node -p process.execPath)
[ "$("$node" -p 'parseInt(process.versions.node)')" -ge 22 ] || fail "Node.js 22 or later is missing. This is $("$node" --version)."
tutti=${tutti:-$agents/to.tutti.node.plist}
[ -e "$tutti" ] || fail "Tutti is missing: there is no $tutti. Install Tutti first, or name it with --tutti."

here=$(cd "${BASH_SOURCE[0]%/*}" && pwd)
package=$(cd "$here/.." && pwd)
[ "$package" != "$install_dir" ] || fail "Run the installer of the unpacked release package, not the installed one."
"$node" -e '
  const { createHash } = require("node:crypto");
  const { existsSync, readFileSync, readdirSync } = require("node:fs");
  const { join, relative } = require("node:path");
  const folder = process.argv[1];
  const stop = (text) => { console.error(text); process.exit(1); };
  if (!existsSync(join(folder, "manifest.json"))) stop("The release package has no manifest.json.");
  const { platform, files } = JSON.parse(readFileSync(join(folder, "manifest.json"), "utf8"));
  if (!platform.startsWith("osx-")) stop(`This package is for ${platform}, not for macOS.`);
  for (const { path, sha256 } of files) {
    if (!existsSync(join(folder, path))) stop(`${path} is missing from the release package.`);
    if (createHash("sha256").update(readFileSync(join(folder, path))).digest("hex") !== sha256) stop(`${path} is damaged.`);
  }
  const known = new Set(["manifest.json", ...files.map((file) => file.path)]);
  for (const entry of readdirSync(folder, { recursive: true, withFileTypes: true })) {
    const path = relative(folder, join(entry.parentPath, entry.name));
    if (!entry.isDirectory() && !known.has(path)) stop(`${path} is not part of the release package.`);
  }
' "$package" || fail "Get the release package again."

if [ -n "$dry_run" ]; then
  if [ -n "$upgrade" ]; then
    echo "Dry run. Tutti Bot would be upgraded for this user, without sudo (data and settings are kept):"
  else
    echo "Dry run. Tutti Bot would be installed for this user, without sudo:"
  fi
  "$node" -e '
    const [package, folder] = process.argv.slice(1);
    const { files } = JSON.parse(require("node:fs").readFileSync(`${package}/manifest.json`, "utf8"));
    for (const { path } of files) console.log(`  file     ${folder}/${path}`);
  ' "$package" "$install_dir"
  echo "  file     $install_dir/manifest.json"
  echo "  file     $install_dir/install.json"
  echo "  file     $plist"
  echo "  folder   $data_dir"
  echo "  setting  Node.js $node"
  echo "  agent    $label in $domain, which starts $install_dir/TuttiBot.Host at sign-in"
  echo "Nothing was changed."
  exit 0
fi

# 2. The new program is complete beside the old one before that one stops.
mkdir -p "$(dirname "$install_dir")" "$agents"
work=$(mktemp -d "$install_dir.XXXXXX")
staging="$work/new"
old="$work/old"
# If the change of places was cut short, the old program goes back.
trap '[ -e "$install_dir" ] || [ ! -e "$old" ] || mv "$old" "$install_dir"; rm -rf "$work"' EXIT
mkdir "$staging"
[ -d "$data_dir" ] || mkdir -p -m 700 "$data_dir"
cp -R "$package/." "$staging"
chmod +x "$staging/TuttiBot.Host"
"$node" -e '
  const { readFileSync, writeFileSync } = require("node:fs");
  const [staging, template, plist, folder, data] = process.argv.slice(1);
  writeFileSync(`${staging}/install.json`, `${JSON.stringify({ node: process.execPath }, null, 2)}\n`);
  const xml = (text) => text.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
  const values = { host: `${folder}/TuttiBot.Host`, data };
  writeFileSync(plist, readFileSync(template, "utf8").replace(/\{\{(\w+)\}\}/g, (_, name) => xml(values[name])));
' "$staging" "$here/$label.plist" "$staging/agent.plist" "$install_dir" "$data_dir"

# 3. Stop the old one, change places and start the new one.
"$launchctl" bootout "$domain/$label" >/dev/null 2>&1 || true
if [ -e "$install_dir" ]; then
  mv "$install_dir" "$old"
fi
mv "$staging" "$install_dir"
mv "$install_dir/agent.plist" "$plist"

# bootout returns before launchd has unloaded the old agent, so this is tried until it has.
for try in 1 2 3 4 5 6 7 8 9 10; do
  "$launchctl" bootstrap "$domain" "$plist" 2>/dev/null && break
  if [ "$try" = 10 ]; then
    echo "Tutti Bot is installed but could not be started. It starts when you next sign in." >&2
    exit 1
  fi
  sleep 0.5
done

echo "Tutti Bot is installed and runs. It starts each time you sign in to this Mac."
echo "Open it with: \"$install_dir/TuttiBot.Host\" open"
