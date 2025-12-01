interp.png: data.txt
	echo '\
	set terminal png\n\
	set output "linterp.png"\n\
	set xlabel "x"\n\
	set ylabel "y"\n\
	set mtics 1\n\
	set grid\n\
	plot "data.txt" index 0 using 1:2:4 with points title"Tabulated for cos(x)",\ \n\
	"data.txt" index 1 using 1:2 with lines title "Linear interpolation",\ \n\
	"data.txt" index 1 using 1:3 with lines title "Integral: sin(x)"\n\
	'| tee log | pyxplot

data.txt: main.exe
	mono $< > $@

main.exe: main.cs interpolation.dll
	mcs $< -target:exe -reference:interpolation.dll

interpolation.dll: linearspline.cs
	mcs linearspline.cs -target:library -out:$@

clean:
	rm -r data.txt *.dll *.exe *.png
