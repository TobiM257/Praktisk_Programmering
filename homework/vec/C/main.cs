using System;
using static System.Console;
using static vec;
using static System.Math;

public class main{
	static void Main(){
	vec i = new vec();
	vec j = new vec(1,2,3);
	vec k = new vec(2,4,8);
	// Check to see if the vector are defined correctly
	Write($"Print our 3 vectors\n");
	i.print("i=");
	j.print("j=");
	k.print("k=");

	Write($"approx of j and i = {approx(j,i)}\n");
	Write($"approx of j and j = {approx(j,j)}\n");
}
}
