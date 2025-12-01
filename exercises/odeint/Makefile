all: Out.txt
	make ODE.png

ODE.png: ODE.gpi solution.txt
	pyxplot $<

Out.txt: main.exe
	mono $< 1> Out.txt 2> Error.txt

main.exe: main.cs ode.dll
	mcs $< -reference:ode.dll

ode.dll: ode.cs vector.cs
	mcs -target:library ode.cs vector.cs


clean:
	rm -f *.exe *.txt *.dll

