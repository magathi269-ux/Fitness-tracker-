#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
: "${UNITY_EDITOR:?Set UNITY_EDITOR to your Unity Editor executable}"
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget Android -executeMethod BuildAndroid.Build -logFile "$PWD/android-build.log"
test -f Builds/BetterMe.apk
echo "APK: $PWD/Builds/BetterMe.apk"
