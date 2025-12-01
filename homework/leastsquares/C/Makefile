Fit.png: fit.gpi Out.txt
	pyxplot $<

Out.txt: main.exe
	mono $< > $@

main.exe: main.cs matrix.dll vector.dll lineq.dll lsfit.dll
	mcs $< -target:exe -reference:matrix.dll,vector.dll,lineq.dll,lsfit.dll

lsfit.dll: lsfit.cs lineq.dll matrix.dll vector.dll
	mcs $< -target:library -reference:lineq.dll,matrix.dll,vector.dll

lineq.dll: lineq.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

vector.dll: vector.cs
	mcs $< -target:library

clean:
	rm -r data.txt *.dll *.exe *.png
