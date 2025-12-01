all: Out.txt
	cat Out.txt

Out.txt: main.exe
	mono main.exe 1 2 3 4 5 6 7 8 9 10 > Out.txt;
main.exe: main.cs
	mcs main.cs

clean:
	rm -f main.exe Out.txt
