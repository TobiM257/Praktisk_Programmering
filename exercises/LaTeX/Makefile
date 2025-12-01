
all:ms.pdf
	make exp.pdf
exp.pdf:exp.gpi out.exp.txt
	pyxplot $<

ms.pdf: ms.tex
	pdflatex $<
	pdflatex $<
#	bibtex $<
#	pdflatex $<

all: out.exp.txt

out.exp.txt:main.exe
	mono $< > $@

main.exe: main.cs
	mcs $<

clean:
	rm -r *.pdf *.aux *.txt* *.exe .*log
