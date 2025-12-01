Cubic.png: data.txt Cubic_plot.gpi
	pyxplot Cubic_plot.gpi
data.txt: main.exe
	mono $< > $@

main.exe: main.cs cspline.dll
	mcs $< -target:exe -reference:cspline.dll

cspline.dll: cspline.cs
	mcs cspline.cs -target:library -out:$@

clean:
	rm -r data.txt *.dll *.exe *.png
