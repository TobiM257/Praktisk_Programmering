Out.txt: main.exe
	mono $< > $@

main.exe: main.cs matrix.dll vector.dll mini.dll
	mcs $< -target:exe -reference:matrix.dll,vector.dll,mini.dll

mini.dll: mini.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

vector.dll: vector.cs
	mcs $< -target:library

clean:
	rm -r data.txt *.dll *.exe *.png
