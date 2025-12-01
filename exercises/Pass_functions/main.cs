using static System.Console;
using System;
using static System.Math;

class main{
	static void Main(){
	int k=1;
	Write($"Making a table of sin(x\n");
	System.Func<double,double> sinkx= delegate(double x){return Sin(k*x);};
	k=1;
	table.make_table(sinkx,0,PI*2,PI/2);
		Write($"sin(1*x) from 0 to 2*pi in steps of 5\n");
	Write($"Making a table of sin(2x)\n");
	k=2;
	table.make_table(sinkx,0,PI*2,PI/2);
		Write($"sin(2*x) from 0 to 2*pi in steps of 5\n");



	}
}
