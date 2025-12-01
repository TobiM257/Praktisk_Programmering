all: Out.txt
	cat Out.txt

Out.txt: main.exe
	mono main.exe > Out.txt

main.exe: main.cs func.dll
	mcs -reference:func.dll main.cs

func.dll: func.cs
	mcs -target:library -out:func.dll func.cs

clean:
	rm -f Out.txt main.exe cmath.dll
