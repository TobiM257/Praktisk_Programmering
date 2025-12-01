all: Out.txt
	cat $<
	make Higgs.png

Higgs.png: Higgs.gpi Out.txt
	pyxplot $<

Out.txt: main.exe input.txt
	mono main.exe < input.txt > Out.txt

main.exe: main.cs genlist.dll vector.dll mini.dll matrix.dll
	mcs -target:exe -out:$@ -reference:genlist.dll,vector.dll,matrix.dll,mini.dll $<


mini.dll: mini.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

genlist.dll: genlist.cs
	mcs -target:library -out:$@ $<

vector.dll: vector.cs
	mcs -target:library -out:$@ $<
clean:
	-rm -f Out.txt main.exe genlist.dll
