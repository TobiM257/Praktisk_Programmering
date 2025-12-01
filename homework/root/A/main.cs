using System;
using static System.Console;
using static System.Math;

public class main{
	public static void Main(){
	Write($"-------------------------------------------------------------------- \n");
	Write($"Testing the root finding implementation \n");
	Write($"Finding the root for f(x)=x*x \n");
	Func<vector,vector> f1=x =>new vector(x[0]*x[0]);
	vector x1=new double[1] {0.2};
	vector res1=rs.newton(f1,x1);
	res1.print();
	Write($"The root is at {res1[0]}\n ");
	Write($"--------------------------------------------------------------------\n");
	Write($"Finding the extremum of the Rosenbrock's valley function \n");
	Func<vector,vector> f2=x=>new vector(2*(400*x[0]*x[0]*x[0]-400*x[0]*x[1]+x[0]-1),400*(x[1]-x[0]*x[0]));
	vector x2= new double[2] {0.5,0.5};
	vector res2=rs.newton(f2,x2);
	Write($"The extremum of the Rosenbrock's valley function is given as (x,y)=");
	res2.print();
	}//Main

}//
