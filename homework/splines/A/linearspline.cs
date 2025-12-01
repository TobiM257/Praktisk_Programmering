using System;
using static System.Console;

public class linearspline{

	public static double linterp(double[] x, double[] y, double z){
	int i = binsearch(x,z);
	double dx=x[i+1]-x[i];
	double dy=y[i+1]-y[i];
	return y[i]+dy/dx*(z-x[i]);
	}// interp

	public static double linterpInteg(double[] x, double[] y, double z){
	int k = binsearch(x,z);
	double dx=0;
	double dy=0;
	double l=0; // starting point for our integral.
	for(int i=0;i<k; i++){
		dx= x[i+1]-x[i];
		dy= y[i+1]-y[i];
		l +=y[i]*dx+dy/dx*0.5*dx*dx; //Integral for each interval; adds the new value together with the previous one
		}// Integrals from x[0] to the interval before z
	dx= x[k+1]-x[k];
	dy= y[k+1]-y[k];
	l += y[k]*(z-x[k]) + dy/dx*0.5*(z-x[k])*(z-x[k]);
	return l;
	}// Integration of the linear interpolation

public static int binsearch(double[] x, double z){
	if(!(x[0]<=z && z<=x[x.Length-1])) throw new Exception("binsearch: bad z value");
	int i=0, j=x.Length-1;
	while(j-i>1){
		int mid=(i+j)/2;
		if(z>x[mid]) i=mid;
		else j=mid;
		}//While statement
	return i;
	}//binsearch: Locating the interval for z.

}// Class
