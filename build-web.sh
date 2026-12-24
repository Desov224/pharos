#!/bin/sh
"/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -projectPath 'D:\PharosUnity' -buildTarget WebGL -executeMethod PharosBuild.Web -logFile 'D:\PharosUnity\Logs\web.log'; echo "exit $?"; grep -E "error CS|PHAROS|Shader error" /d/PharosUnity/Logs/web.log | sort -u | head; du -sh /d/PharosUnity/Build/Web
