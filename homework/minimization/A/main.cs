using System;
using static System.Console;
using static System.Math;

class main{
	public static void Main(){
	Write($"Testing our minimization code\n");

	Func<vector,double> f1 = x =>(1-x[0])*(1-x[0])+100*(x[1]-x[0]*x[0])*(x[1]-x[0]*x[0]);
	double acc1=1e-6;
	vector xstart=new vector(0,0);
	var (y,n)=mini.qnewton(f1,xstart,acc1);
	Write($"Testing for the Rosenbrock's valley function\n");
	Write($"The minimal for the function is given at (x,y)=({y[0]},{y[1]})\n");
	Write($"The value of the function at this point is f(x,y)={f1(y)}\n");
	Write($"The steeps taken is {n} to find the minimal\n");
	Func<vector,double> f2 = x =>(x[0]*x[0]+x[1]-11)*(-11+x[0]*x[0]+x[1])+(x[0]+x[1]*x[1]-7)*(x[0]+x[1]*x[1]-7);
	var (y2,n2)=mini.qnewton(f2,xstart,acc1);
	Write($"Testing for the Himmelblau's function \n");
	Write($"The minimal for the function is given at (x,y)=({y2[0]},{y2[1]})\n");
	Write($"The value of the function at this point is f(x,y)={f2(y2)}\n");
	Write($"The steeps taken is {n2} to find the minimal\n");

	}//Main


}

