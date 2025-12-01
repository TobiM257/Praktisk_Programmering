using System;
using static System.Console;
using static System.Math;

public class main{
	public static void Main(string[] args){
	Write("------Reading from commandline------\n");
	foreach(var arg in args){
		double x = double.Parse(arg);
		Write($"x={x} sin(x)={Sin(x)} cos(x)={Cos(x)}\n");
		}	
	}

}
