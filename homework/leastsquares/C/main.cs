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
	dys[i]=dys[i]/ys[i];
	ys[i]=Log(ys[i]);
	Write($"{xs[i]} {ys[i]} {dys[i]}\n");
	}//for
	Write($"\n\n");

	var ls=new lsfit(fs,xs,ys,dys);
	var A=ls.A;
	var cov=ls.Cov(A);
	for(int i=0;i<=15;i++){
	Write($"{i} {ls.eval(i)} {ls.eval2(i,cov)} {ls.eval3(i,cov)}\n");
	}//loop used to eval fit function,fs
	Write($"\n\n");
	Write($"The fit can be seeing in fit.png\n");
	}// Void Main

}// main
