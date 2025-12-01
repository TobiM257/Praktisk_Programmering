all: Out.txt
	cat $<
	make Interpolation.png

Interpolation.png: Interpolation.gpi Table.txt
	pyxplot $<

Out.txt: main.exe
	mono $< > $@

main.exe: main.cs ann.dll  vector.dll mini.dll matrix.dll integrator.dll
	mcs -target:exe -out:$@ -reference:vector.dll,matrix.dll,mini.dll,ann.dll,integrator.dll $<

integrator.dll: integrator.cs
	mcs $< -target:library -out:$@

ann.dll: ann.cs mini.dll matrix.dll vector.dll
	mcs $< -target:library -reference:mini.dll,matrix.dll,vector.dll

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
