using System;
using static System.Console;
using static System.Math;
class main{
	public static double erf(double z){
	Func<double, double> g=x =>Exp(-x*x);{
	return integrate.quad(g,0,z)*2/Sqrt(PI);};
	}
	public static void Main(){
	Func<double,double> f=delegate(double x){
	return Log(x)/Sqrt(x);
	};
	double result = integrate.quad(f,0,1,1e-6,0);
	Write($"The value of the integral is {result}\n");
	}
}
