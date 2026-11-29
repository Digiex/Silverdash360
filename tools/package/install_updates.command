#!/bin/bash
# Installs the latest Silverdash360 release from GitHub over this base package.
# macOS 12 or later: double-click it in Finder, or run it in Terminal, from the
# folder it came in, beside the Silverdash360 folder.

here="$(cd "$(dirname "$0")" && pwd)"
finish() {
    echo
    read -r -p "Press Return to close." _
    exit "$1"
}

# The package: the Silverdash360 folder beside this script, or this script's own folder.
if [ -f "$here/default.xex" ]; then folder="$here"; else folder="$here/Silverdash360"; fi
if [ ! -f "$folder/default.xex" ]; then
    echo "No Silverdash360 package here: put this script beside the Silverdash360 folder (with its default.xex)."
    finish 1
fi
echo "Silverdash360 package: $folder"

work="$(mktemp -d "${TMPDIR:-/tmp}/silverdash360-update.XXXXXX")" || finish 1
trap 'rm -rf "$work"' EXIT
agent="User-Agent: Silverdash360-install-updates"

# The latest release and its zip of Silverdash360's own files.
if ! curl -fsSL -H "$agent" -H "Accept: application/vnd.github+json" \
        -o "$work/release.json" https://api.github.com/repos/Digiex/Silverdash360/releases/latest; then
    echo "The update wasn't installed: GitHub couldn't be reached."
    finish 1
fi
field() { plutil -extract "$1" raw -o - "$work/release.json" 2>/dev/null; }
tag="$(field tag_name)"
i=0
url=""
while name="$(field "assets.$i.name")"; do
    if [[ "$name" =~ ^Silverdash360-[0-9.]+\.zip$ ]]; then
        url="$(field "assets.$i.browser_download_url")"
        size="$(field "assets.$i.size")"
        digest="$(field "assets.$i.digest")"
        break
    fi
    i=$((i + 1))
done
if [ -z "$url" ]; then
    echo "The update wasn't installed: $tag has no Silverdash360 zip."
    finish 1
fi
echo "Latest release: $(field name)"

echo "Downloading $name ($((size / 1048576)) MB)..."
if ! curl -fsSL -H "$agent" -o "$work/$name" "$url"; then
    echo "The update wasn't installed: the download failed."
    finish 1
fi
# Checked against the SHA-256 GitHub gives, as the dashboard's own update does.
if [[ "$digest" == sha256:* ]]; then
    hash="$(shasum -a 256 "$work/$name" | cut -d ' ' -f 1)"
    if [ "$hash" != "${digest#sha256:}" ]; then
        echo "The update wasn't installed: the download doesn't match the release's SHA-256: try again."
        finish 1
    fi
elif [ "$(stat -f %z "$work/$name")" != "$size" ]; then
    echo "The update wasn't installed: the download is cut short: try again."
    finish 1
fi

mkdir "$work/files"
unzip -q "$work/$name" -d "$work/files" || finish 1
source="$work/files"
[ -f "$source/Silverdash360.dll" ] || source="$work/files/Silverdash360"

# The native images only fit the runtime they were made against
# (NativeImage.txt); over another, the dashboard runs without them.
images_fit=yes
if [ -f "$source/NativeImage.txt" ]; then
    while IFS= read -r line || [ -n "$line" ]; do
        line="${line%$'\r'}"
        case "$line" in ''|'#'*) continue ;; esac
        file="${line% *}"
        want="${line##* }"
        if [ ! -f "$folder/$file" ] || [ "$(stat -f %z "$folder/$file")" != "$want" ]; then
            images_fit=no
            echo "This package's runtime isn't the one the native images were made for ($file): Silverdash360 will run without them."
            break
        fi
    done < "$source/NativeImage.txt"
else
    images_fit=no
fi

copied=0
while IFS= read -r -d '' item; do
    relative="${item#"$source"/}"
    case "$relative" in INSTALL.txt|NativeImage.txt) continue ;; esac
    if [ "$images_fit" = no ] && [[ "$relative" == *.ni.dll ]]; then continue; fi
    mkdir -p "$(dirname "$folder/$relative")"
    cp -f "$item" "$folder/$relative"
    copied=$((copied + 1))
    # An image left beside a newer assembly stops the runtime as it starts.
    if [ "$images_fit" = no ] && [[ "$relative" == *.dll ]]; then
        rm -f "$folder/${relative%.dll}.ni.dll"
    fi
done < <(find "$source" -type f -print0)

# Files a release replaced under another name.
if [ -f "$folder/https360.dll" ] && [ -f "$folder/https360.xex" ]; then
    rm -f "$folder/https360.xex"
fi

echo "Installed $tag: $copied files into $folder"
echo "Copy the Silverdash360 folder to the console as before, over the old one."
finish 0
