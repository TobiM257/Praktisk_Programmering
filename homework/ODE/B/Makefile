all: solution.txt
	make ODE.png


ODE.png: ODE.gpi solution.txt
	pyxplot $<


solution.txt: main.exe
	mono $< >$@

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
