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
	}//for
	for(int i=0;i< xs.size;i++){
	dys[i]=dys[i]/ys[i];
	ys[i]=Log(ys[i]);
	}//for

	var ls=new lsfit(fs,xs,ys,dys);
	matrix A=ls.A;
	var c=ls.c;
	matrix cov=ls.Cov(A);
	double t= -Log(2)/c[1];
	double Er=-Sqrt(cov[1,1])*Log(2)/c[1];
	Write($"----------------The covariance----------------\n");
	cov.print();
	Write($"The half life esimated from fit is {t} +/-{Er}\n");
	Write($"The modern value is 3.6 days, which does not lie within the uncertainties of the fit\n");
	}//Main
}// main
