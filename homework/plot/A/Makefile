
erf.pyxplot.png: erf.data.txt erf.tab.txt Makefile
	echo "\
	set terminal png \n\
	set output "$@"\n\
	set xlabel 'x' \n\
	set ylabel 'y' \n\
	set title 'error function' \n\
	set key left top \n\
	plot [-2:2] [-1:1] 'erf.data.txt' index 0 using 1:2 with lines title 'error function',\ \n\
	'erf.tab.txt' with points title 'tab'\n\
	"| tee log.gpi | pyxplot

erf.tab.txt: Makefile
	echo 0 0 1 >$@
	echo 0.4	0.428392355	0.571607645 >>$@
	echo 0.8	0.742100965	0.257899035 >>$@
	echo 0.9	0.796908212	0.203091788 >>$@

erf.data.txt: main.exe
	mono $< > $@


all: Out.txt
	cat $<

Out.txt: main.exe
	 mono main.exe > Out.txt

main.exe: main.cs
	mcs -target:exe -out:$@ $<

clean:
	rm -f main.exe Out.txt
