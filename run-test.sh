#!/bin/sh
# использование: run-test.sh режимы папка [проект]
P="${3:-D:/PharosUnity}"; export PHAROS_DO="$1" PHAROS_OUT="$2"; L="$2/test_$(echo $1|tr ',' '_'|cut -c1-40).log"; mkdir -p "$2"
timeout 420 "/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -projectPath "$P" -executeMethod PharosTest.Run -logFile "$L" >/dev/null 2>&1; echo "exit $? $1"
grep -E "error CS|PHAROS|Exception|Shader error|^  at (Game|Rig|UI|Fx|World|VMod|Cape|Pharos)" "$L" | grep -v "Exceptions.json" | uniq -c | cut -c1-330 | head -${LINES_MAX:-40}
