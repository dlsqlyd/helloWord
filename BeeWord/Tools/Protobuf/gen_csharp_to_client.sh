#!/bin/bash
tool=./macosx_x64/protoc
out=../../Assets/Scripts/BattleServer/Proto
src=../../../om_protobuf/battle
rm -rf $out
mkdir $out

for file in `ls $src`; do
    if [[ -d $src"/"$file ]]; then
        read_dir $src"/"$file
    elif [[ "$file" == *"proto" ]]; then
        echo "导出 "$src/$file
        $tool --csharp_out=./$out --proto_path=./$src $src/$file
    fi
done