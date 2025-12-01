Quadratic.png: data.txt Quadratic_plot.gpi
	pyxplot Quadratic_plot.gpi
data.txt: main.exe
	mono $< > $@

main.exe: main.cs qspline.dll
	mcs $< -target:exe -reference:qspline.dll

qspline.dll: qspline.cs
	mcs qspline.cs -target:library -out:$@

clean:
	rm -r data.txt *.dll *.exe *.png
