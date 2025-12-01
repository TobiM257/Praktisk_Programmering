all: Out.txt;
	cat $<
Out.txt: main.exe
	mono $< 1> Out.txt 2> error.txt

main.exe: main.cs mc.dll vector.dll
	mcs $< -target:exe -reference:vector.dll,mc.dll

mc.dll: mc.cs vector.dll
	mcs $< -target:library -reference:vector.dll

vector.dll: vector.cs
	mcs $< -target:library

clean:
	rm -r data.txt *.dll *.exe *.png
