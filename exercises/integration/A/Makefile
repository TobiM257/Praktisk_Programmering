all: Out.txt
	cat $<

Out.txt: main.exe
	mono main.exe > Out.txt

main.exe: main.cs integral.dll
	mcs -reference:integral.dll main.cs

integral.dll: ../integrate.cs
	mcs -target:library -out:integral.dll ../integrate.cs

clean:
	rm -f Out.txt main.exe integral.dll

