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

	Write($"Dotproduct between j and k ={j.dot(k)}\n");
	Write($"crossproduct between j and j={cross(j,j)}\n");
	Write($"crossproduct between j and k={cross(j,k)}\n");
	Write($"The length of j={norm(j)}\n");

}
}
