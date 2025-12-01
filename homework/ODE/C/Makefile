all: Out.txt
	make TBP.png
	cat $<


TBP.png: TBP.gpi solution.txt
	pyxplot $<

Out.txt: main.exe
	mono $< 1>Out.txt 2> solution.txt

main.exe: main.cs ODE45.dll vector.dll genlist.dll
	mcs $< -reference:vector.dll,ODE45.dll,genlist.dll

genlist.dll: genlist.cs
	mcs -target:library $<

ODE45.dll: ODE45.cs vector.dll genlist.dll
	mcs -target:library -reference:vector.dll,genlist.dll $<

vector.dll: vector.cs
	mcs -target:library $<

clean:
	rm -f *.exe *.txt *.dll
