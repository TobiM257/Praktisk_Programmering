using System;
using static System.Math;
using static System.Console;

class main{
	public static void Main(){
	Write($"Testing the new integrator routine\n");
	Func<vector,double> f1= x=> x[0]*x[1];// Our function
	vector a1= new vector(0,0);
	vector b1= new vector(2,2);
	var res1=mc.plainmc(f1,a1,b1,50000);
	Write($"The integral of xy from (0,0) to (2,2) is {res1.Item1}; The error is giving as {res1.Item2}\n");
	Write($"The result is 4\n");

	Func<vector,double> f2= x=> (1.0/(PI*PI*PI))*1.0/(1-Cos(x[0])*Cos(x[1])*Cos(x[2]));// Our function
	vector a2= new vector(0,0,0);
	vector b2= new vector(PI,PI,PI);
	var res2=mc.plainmc(f2,a2,b2,1000000);
	Write($"The integral of 1.0/(1-Cos(x[0])*Cos(x[1])*Cos(x[2]) from (0,0,0) to (Pi,Pi,Pi) is {res2.Item1}; The error is giving as {res2.Item2}\n");
	Write($"The result is 1.39320\n");

	Write($"-------------------------------------------------------\n");
	Write($"Now testing with Quasi-Random sequence\n");
	//var res1_halt=mc.haltonmc(f1,a1,b1,50000);
	//Write($"The integral of xy from (0,0) to (2,2) is {res1_halt.Item1}; The error is giving as {res1_halt.Item2}\n");
	//Write($"The result is 4\n");

	var res2_halt=mc.haltonmc(f2,a2,b2,1000000);
	Write($"The integral of 1.0/(1-Cos(x[0])*Cos(x[1])*Cos(x[2]) from (0,0,0) to (Pi,Pi,Pi) is {res2_halt.Item1}; The error is giving as {res2_halt.Item2}\n");
	Write($"The result is 1.39320\n");



	}


}//
