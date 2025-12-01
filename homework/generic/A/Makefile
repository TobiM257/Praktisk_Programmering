all: Out.txt
	cat $<

Out.txt: main.exe input.txt
	mono main.exe < input.txt > Out.txt

main.exe: main.cs genlist.dll
	mcs -target:exe -out:$@ -reference:genlist.dll $<

genlist.dll: genlist.cs
	mcs -target:library -out:$@ $<
clean:
	-rm -f Out.txt main.exe genlist.dll
