#!/bin/sh
"/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -quit -projectPath 'D:\PharosUnity' -executeMethod PharosBuild.Scene -logFile 'D:\PharosUnity\Logs\scene.log' >/dev/null 2>&1; echo "exit $?"; grep -E "error CS|PHAROS|Shader error|Exception:|^  at Pharos" /d/PharosUnity/Logs/scene.log | sort -u | cut -c1-260 | head -40
