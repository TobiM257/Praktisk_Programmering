
Erf.png: erf.gpi out.txt
	pyxplot $<


out.txt: main.exe
	mono $< >$@

main.exe: main.cs integrator.dll
	mcs $< -reference:integrator.dll

integrator.dll: integrator.cs
	mcs $< -target:library

clean:
	rm -r *.txt *.dll *.exe *.png

