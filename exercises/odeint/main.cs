using static System.Console;
using static System.Math;
using System;
using System.Collections.Generic;

class main{
	public static void Main(){
	double b=0.25,c=5.0;

	Func<double,vector,vector> f=delegate(double x, vector y){
		double theta= y[0];
		double omega = y[1];
		return new vector(omega,-b*omega-c*Sin(theta));
	};//Delegate
		vector y0=new vector(PI-0.1,0.0);
		double start=0.0;
		double end=10.0;
		var xlist = new List<double>();
		var ylist = new List<vector>();
	vector ysol = ode.ivp(f,start,y0,end,xlist,ylist);

	for(int i=0;i<xlist.Count;i++){
	Write($"{xlist[i]} {ylist[i][0]} {ylist[i][1]}\n");
	}
	Write($"\n\n");
	Write($"The solution to oscillator with friction can be seeing in ODE.png \n");
	}//Main

}// class

