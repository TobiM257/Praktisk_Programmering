all: Out.txt
	make ODE.png

ODE.png: ODE.gpi solution.txt
	pyxplot $<

Out.txt: main.exe
	mono $< 1> Out.txt 2> solution.txt

main.exe: main.cs ODE45.dll vector.dll
	mcs $< -reference:vector.dll,ODE45.dll

ODE45.dll: ODE45.cs vector.dll
	mcs -target:library -reference:vector.dll $<

vector.dll: vector.cs
	mcs -target:library $<

clean:
	rm -f *.exe *.txt *.dll

