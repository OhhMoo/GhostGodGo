#!/usr/bin/env bash
set -eu
project=$(cd -- "$(dirname -- "$0")/.." && pwd)
editor=${UNITY_EDITOR:-}
if [ -z "$editor" ]; then
  editor=$(command -v Unity || true)
fi
if [ -z "$editor" ] && [ -x "$HOME/Unity/Hub/Editor/6000.3.26f1/Editor/Unity" ]; then
  editor="$HOME/Unity/Hub/Editor/6000.3.26f1/Editor/Unity"
fi
if [ ! -x "$editor" ]; then
  echo 'Unity 6000.3.26f1 is required. Set UNITY_EDITOR to the installed Editor executable.' >&2
  exit 2
fi
"$editor" -batchmode -nographics -quit -projectPath "$project" -buildTarget WebGL -executeMethod GhostGodGo.Editor.BookBuild.ExportWeb -logFile -
test -s "$project/Build/Web/index.html"
