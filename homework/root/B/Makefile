all: Out.txt;
	make Hydrogen.png
	make RmaxConvergence.png
	make RminConvergence.png
	make AccConvergence.png
	make EpsConvergence.png
	cat $<

Hydrogen.png: Hydrogen.gpi Solution.txt
	pyxplot $<


RmaxConvergence.png: RmaxConvergence.gpi rmax_Convergence.txt
	pyxplot $<


RminConvergence.png: RminConvergence.gpi rmin_Convergence.txt
	pyxplot $<


AccConvergence.png: AccConvergence.gpi acc_Convergence.txt
	pyxplot $<


EpsConvergence.png: EpsConvergence.gpi eps_Convergence.txt
	pyxplot $<


Out.txt: main.exe
	mono $< 1> Out.txt 2> Solution.txt

main.exe: main.cs matrix.dll vector.dll lineq.dll roots.dll genlist.dll ODE45.dll
	mcs $< -target:exe -reference:matrix.dll,vector.dll,lineq.dll,roots.dll,genlist.dll,ODE45.dll

roots.dll: roots.cs lineq.dll matrix.dll vector.dll
	mcs $< -target:library -reference:lineq.dll,matrix.dll,lineq.dll,vector.dll

lineq.dll: lineq.cs matrix.dll vector.dll
	mcs $< -target:library -reference:matrix.dll,vector.dll

matrix.dll: matrix.cs vector.dll
	mcs $< -target:library -reference:vector.dll

ODE45.dll: ODE45.cs vector.dll genlist.dll
	mcs $< -target:library -reference:vector.dll,genlist.dll

vector.dll: vector.cs
	mcs $< -target:library

genlist.dll: genlist.cs
	mcs -target:library $<

clean:
	rm -r data.txt *.dll *.exe *.png
