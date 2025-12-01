all: Out.txt;
	cat $<
Out.txt: main.exe
	mono $< 1> Out.txt 2> Error.txt

main.exe: main.cs matrix.dll vector.dll lineq.dll roots.dll
	mcs $< -target:exe -reference:matrix.dll,vector.dll,lineq.dll,roots.dll

roots.dll: roots.cs lineq.dll matrix.dll vector.dll
	mcs $< -target:library -reference:lineq.dll,matrix.dll,lineq.dll,vector.dll

lineq.dll: lineq.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

vector.dll: vector.cs
	mcs $< -target:library

clean:
	rm -r data.txt *.dll *.exe *.png
