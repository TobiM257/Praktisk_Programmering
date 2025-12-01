using static System.Console;
using static System.Math;
using System;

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
	genlist<double> xs= new genlist<double>();
	genlist<vector> ys= new genlist<vector>();
	ode45.driver(f,start,y0,end,xs,ys);

	for(int i=0;i<xs.size;i++){
		Write($"{xs.data[i]} {ys.data[i][0]} {ys.data[i][1]}\n");
	}
	}//Main

}// class
