using System;
using static System.Console;
using static System.Math;

class main{
	public static void Main(){
	vector xs=new vector (new double[] {1,2,3,4,6,9,10,13,15});
	vector ys=new vector (new double[] {117,100,88,72,53,29.5,25.2,15.2,11.1});
	vector dys=new vector (new double[] {5,5,5,5,5,5,1,1,1,1});
	var fs= new Func<double,double>[] {z => 1.0, z=> z};

	for(int i=0;i< xs.size;i++){
	Write($"x={xs[i]} y={ys[i]} dy={dys[i]}\n");
	}//for
	Write($"\n\n");
	for(int i=0;i< xs.size;i++){
	dys[i]=dys[i]/ys[i];
	ys[i]=Log(ys[i]);
	Write($"{xs[i]} {ys[i]} {dys[i]}\n");
	}//for
	Write($"\n\n");

	var ls=new lsfit(fs,xs,ys,dys);

	vector c=ls.c;
	Write($"The coefficients for fit function\n\n"); 
	c.print();
	Write($"\n\n");
	for(int i=0;i<=15;i++){
	Write($"{i} {ls.eval(i)}\n");
	}//loop used to eval fit function,fs
	Write($"\n\n");
	double t=-Log(2)/c[1];
	Write($" half life from fit is {t} days: Real value is 3.6 days\n");
	}// Void Main

}// main
