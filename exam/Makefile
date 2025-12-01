all: out.txt
	make Bessel_functions.png
	cat $<


Bessel_functions.png: Bessel.gpi Bessel0.txt Bessel1.txt Bessel2.txt Bessel3.txt Bessel4.txt
	pyxplot $<


out.txt: main.exe
	mono $< >$@

Bessel0.txt: main.exe
	mono $< >$@

Bessel1.txt: main.exe
	mono $< >$@

Bessel2.txt: main.exe
	mono $< >$@

Bessel3.txt: main.exe
	mono $< >$@

Bessel4.txt: main.exe
	mono $< >$@


main.exe: main.cs integrator.dll cmath.dll
	mcs $< -reference:integrator.dll,cmath.dll

integrator.dll: integrator.cs cmath.dll
	mcs $< -target:library -reference:cmath.dll

cmath.dll: cmath.cs complex.cs
	mcs -target:library -out:cmath.dll cmath.cs complex.cs


clean:
	rm -r *.txt *.dll *.exe *.png

