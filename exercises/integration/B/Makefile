all: Fig.png

Fig.png: Out.txt
	echo '\
	set term png;\
	set out "$@";\
	plot \
	 "$<" using 1:2 with lines title "$$J_0(x)$$"\
	,"$<" using 1:3 with lines title "$$J_1(x)$$"\
	'| tee log | pyxplot

Out.txt: main.exe
	mono main.exe > Out.txt

main.exe: main.cs integral.dll
	mcs -reference:integral.dll main.cs

integral.dll: ../integrate.cs bessel.cs
	mcs -target:library -out:integral.dll $^

clean:
	rm -f Out.txt main.exe integral.dll

