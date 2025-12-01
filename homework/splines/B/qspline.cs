using System;
using static System.Console;
using System.Diagnostics;
using static System.Math;


public class qspline{
	double [] x,y,b,c;
	public qspline(double [] xs, double[] ys){
	int n = xs.Length; Trace.Assert(ys.Length>=n);
	x=new double[n];
	y=new double[n];
	b=new double[n-1];
	c=new double[n-1];
	for(int i=0;i<n;i++){
		x[i]=xs[i];y[i]=ys[i];
	}// Filing the values into the array
	c[0]=0;

	for(int i=0;i<n-2;i++){
	c[i+1]= 1/(x[i+2]-x[i+1])*((y[i+2]-y[i+1])/(x[i+1]-x[i])-(y[i+1]-y[i])/(x[i+1]-x[i])-c[0]*(x[i+1]-x[i]));
	}// Equation 13 from the pdf file. Recursion up

	c[n-2]=c[n-2]/2;
	for(int i=n-3;i>0;i--){
	c[i]=1/(x[i+1]-x[i])*((y[i+2]-y[i+1])/(x[i+2]-x[i+1])-(y[i+1]-y[i])/(x[i+1]-x[i])-c[i+1]*(x[i+2]-x[i+1]));
	}//Recursion down from equation 14 in the PDF

	for(int i=0; i<n-1;i++){
	b[i]=(y[i+1]-y[i])/(x[i+1]-x[i])-c[i]*(x[i+1]-x[i]);
	} // calculating the b value. Coming from table 3 from PDF

	}// constructer to find b and c


	public double eval(double z){
	Trace.Assert(z>=x[0] && z<=x[x.Length-1]);
	int i=binsearch(x,z);
	double dx=z-x[i];
	return y[i]+dx*(b[i]+dx*c[i]);
	}// Constructer

	public double integ(double z){
	int i= binsearch(x,z);
	double dx=0;
	double l=0;
		for(int k=0;k<i;k++){
		dx=x[k+1]-x[k];
		l+=y[k]*dx+0.5*b[k]*dx*dx+1.0/3*c[k]*dx*dx*dx;
		}// Integration from intevals, where z is not part of
	dx= z-x[i];
	l+=y[i]*dx+0.5*b[i]*dx*dx+1.0/3*c[i]*dx*dx*dx;
	return l;
	}// Integration

	public double deriv(double z){
	int i=binsearch(x,z);
	double dx=z-x[i];
	return b[i]+2*dx*c[i];
	}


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
