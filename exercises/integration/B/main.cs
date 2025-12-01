using System;
using static System.Console;
using static System.Math;
class main{
	public static void Main(){
		for(double x=0;x<=10;x+=1.0/8)
			WriteLine($"{x} {matlib.besselj(0,x)} {matlib.besselj(1,x)}");
}
}
