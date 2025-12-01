complex.pyxplot.png: complex.data.txt Makefile
	echo '\
	set terminal png \n\
	set output "$@" \n\
	set xlabel "Lm(z)" \n\
	set ylabel "Re(z)" \n\
	set key top right \n\
	set grid \n\
	set size 8 square \n\
	set title "Complex Gamma function" \n\
	plot 3d [-5.5:5.5] [-5.5:5.5] [0:30] "complex.data.txt" index 0 using 2:1:3 with surface col black fillcol blue title "abs[$$\Gamma$$(z)]" \n\
	'| tee log.pgi | pyxplot

complex.data.txt: main.exe
	mono $< > $@

main.exe: main.cs cmath.dll
	mcs -reference:cmath.dll main.cs

cmath.dll: cmath.cs complex.cs
	mcs -target:library -out:./cmath.dll $^
clean:
	rm -r *png log* *.txt *.exe
