#!/usr/bin

prefix=".proto"
dir=`ls $1`
for i in $dir; do
    result=$(echo $i | grep "${prefix}")
    if [[ "$result" != "" && "${result#*.}" == "proto"  ]]; then
        if [[ ! -d ./Out ]]; then
            mkdir ./Out
        fi
        ./macosx_x64/protoc -I=$1 --csharp_out=./Out $1/$i
    fi
done
