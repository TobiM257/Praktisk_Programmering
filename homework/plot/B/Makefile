Gamma_Lngamma.png: gamma.data.txt gamma.tab.txt Makefile
	echo '\
	set terminal png \n\
	set output "$@"\n\
	set xlabel "x" \n\
	set ylabel "y" \n\
	set title "gamma- and ingamma function" \n\
	set key left top \n\
	plot [0:5] [-2:10] "gamma.data.txt" index 0 using 1:2 with lines title "gamma function",\ \n\
	"gamma.data.txt" using 1:3 with lines title "ingamma function",\ \n\
	"gamma.tab.txt" using 1:2 with points title "gamma tabulated values", \ \n\
	"gamma.tab.txt" using 1:3 with points pointtype 3 title "Ingamma tabulated values" \n\
	'| tee log.gpi | pyxplot

gamma.data.txt: main.exe
	mono $< > $@

all: Out.txt
	cat $<
Out.txt: main.exe
	mono $< > $@
main.exe: main.cs
	mcs -target:exe -out:$@ $<
clean:
	-rm -f main.exe Out.txt gamma.data.txt *.png
