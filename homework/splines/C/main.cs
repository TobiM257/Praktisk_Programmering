using System;
using static System.Console;
using static System.Math;

class main{
	public static void Main(){
	int N=5;
	int dim=4;
	double a=0,b=4;
	double[] xtable= new double[N*dim];
	double[] ytable1= new double[N*dim];
	double[] ytable2= new double[N*dim];
	double[] ytable3= new double[N*dim];
	double[] ytable4 = new double[N*dim];
	double[] ytable5 = new double[N*dim];
	int n=xtable.Length;
	for(int i=0;i<n;i++){
		double z=a+(b-a)*i/(n-1);
		xtable[i]=z;
		ytable1[i]=1;
		ytable2[i]=z;
		ytable3[i]=z*z;
		ytable4[i]=z*z*z;
		ytable5[i]=Cos(z);
	}// Generating values for arrays
	for(int k=0;k<xtable.Length;k++){
		Write($"{xtable[k]} {ytable1[k]} {ytable2[k]} {ytable3[k]} {ytable4[k]} {ytable5[k]}\n");
	}// Writing our values for the arrays

	Write($"\n\n"); // Make two line jump. Needed to plot
	cspline s1=new cspline(xtable,ytable1); //Used to calucalte for each new y value
	cspline s2=new cspline(xtable,ytable2);
	cspline s3=new cspline(xtable,ytable3);
	cspline s4=new cspline(xtable,ytable4);
	cspline s5=new cspline(xtable,ytable5);
	for(double z=a;z<=b;z+=1.0/8){
		Write($" {z} {s1.eval(z)} {s1.deriv(z)} {s1.integ(z)}\n");
	}// For a straight line with value 1;

	Write($"\n\n"); // Make two line jump. Needed to plot

	for(double z=a;z<=b;z+=1.0/8){
		Write($" {z} {s2.eval(z)} {s2.deriv(z)} {s2.integ(z)}\n");
	}// For a line with slope 1

	Write($"\n\n"); // Make two line jump. Needed to plot

	for(double z=a;z<=b;z+=1.0/8){
		Write($" {z} {s3.eval(z)} {s3.deriv(z)} {s3.integ(z)}\n");
	}// Function with x*x
	Write($"\n\n");

	for(double z=a;z<=b;z+=1.0/8){
		Write($" {z} {s4.eval(z)} {s4.deriv(z)} {s4.integ(z)}\n");
	}// Function with x*x*x
	Write($"\n\n");

	for(double z=a;z<=b;z+=1.0/8){
		Write($" {z} {s5.eval(z)} {s5.deriv(z)} {s5.integ(z)}\n");
	}// Function with cos(x)

	}//Main

}//class
