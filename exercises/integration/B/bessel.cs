using System;
using static System.Console;
using static System.Math;
public static partial class matlib{

public static double besselj(int n, double x){
	Func<double,double> f = t => Cos(n*t-x*Sin(t));
	return 1/PI*integrate.quad(f,0,PI,1e-3,0);
}//besselj
}//matlib
