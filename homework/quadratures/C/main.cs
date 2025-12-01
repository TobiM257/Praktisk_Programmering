using System;
using static System.Console;
using static System.Math;
using static System.Double;
class main{
	public static void Main(){
	int j=0,n=0,k=0,t=0;
	Func<double,double> f1=x=>{t++;
	return Exp(-x*x);};
	Func<double,double> f2=x=>{j++;
	return 1.0/(x*x);};
	Func<double,double> f3=x=>{k++;
	return Exp(-20*x);};
	Func<double,double> f4=x=>{n++;
	return (Sin(x)/x)*(Sin(x)/x);};


	double F1=integrator.integrate(f1,NegativeInfinity,PositiveInfinity);
	Write($"The first integration gives {t} {F1}\n");
	double F2=integrator.integrate(f2,1,PositiveInfinity);
	Write($"The second integration gives {j} {F2}\n");
	double F3=integrator.integrate(f3,0,PositiveInfinity);
	Write($"The third integration gives {k} {F3}\n");
	double F5=integrator.integrate(f1,NegativeInfinity,0);
	Write($"The fourth integration gives {t} {F5}\n");
}

}//
