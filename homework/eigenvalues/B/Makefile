all: Out.txt
	cat $<

Out.txt: main.exe
	mono $< > $@

Radial_Wavefunctions.png: Wavefunctions.gpi Radial.txt
	pyxplot $<

Convergence_Rmax.png: ConvergenceRmax.gpi R_Convergence.txt
	pyxplot $<

Convergencedr.png: Convergencedr.gpi N_Convergence.txt
	pyxplot $<

Radial.txt N_Convergence.txt R_Convergence.txt: main.exe
	@echo "building $@"
	mono main.exe > $@

main.exe: main.cs matrix.dll vector.dll evd.dll rfunc.dll
	mcs -target:exe $(addprefix -reference:,$(filter %.dll,$^)) $(filter %.cs,$^)

evd.dll: evd.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

vector.dll: vector.cs
	mcs $< -target:library
rfunc.dll: rfunc.cs
	mcs $< -target:library

.PHONY: clean
clean:
	rm -r *.txt *.dll *.exe *.png
