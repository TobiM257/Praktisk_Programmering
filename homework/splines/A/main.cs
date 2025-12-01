using System;
using static System.Console;
using static System.Math;
using static linearspline;

class main{
	public static void Main(){
	int dim=15;
	double a=0,b=4;
	double[] xtable = new double[dim];
	double[] ytable = new double [dim];
	int n=xtable.Length;
	for(int i=0; i<n;i++){
		double z=a+(b-a)*i/(n-1);
		xtable[i]= z;
		ytable[i]= Cos(z);
	}// generating points
	for(int k=0;k<xtable.Length;k++){
		Write($"{xtable[k]} {ytable[k]}\n");
	}//Writing values
	Write($"\n\n");
	for(double z=a;z<=b;z+=1.0/8){
		double linterp = linearspline.linterp(xtable,ytable,z);
		double linterpInteg=linearspline.linterpInteg(xtable,ytable,z);
			Write($"{z} {linterp} {linterpInteg}\n");
	}//for
	}//Main

}// class
