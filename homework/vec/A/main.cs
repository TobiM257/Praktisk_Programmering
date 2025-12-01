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

	(j+k).print("j+k=");
	(j+j).print("j*j="); // Why cant I use j*j instead of j+j?
	(5*j).print("5*j=");
	Write($"dot(j,k) ={j.dot(k)}\n");
	Write($"cross(j,j)={cross(j,j)}\n");
	Write($"cross(j,k)={cross(j,k)}\n");
	Write($"norm(j)={norm(j)}\n");

	Write($"approx of j and i = {approx(j,i)}\n");
	Write($"approx of j and j = {approx(j,j)}\n");
}
}
