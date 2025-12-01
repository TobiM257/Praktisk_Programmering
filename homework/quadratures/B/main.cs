using System;
using static System.Console;
using static System.Math;

class main{
	public static void Main(){
	int j=0,n=0,k=0,t=0;
	Func<double,double> f1=x=>{t++;
	return 1.0/Sqrt(x);};
	Func<double,double> f2=x=>{j++;
	return 1.0/Sqrt(x);};
	Func<double,double> f3=x=>{k++;
	return Log(x)/Sqrt(x);};
	Func<double,double> f4=x=>{n++;
	return Log(x)/Sqrt(x);};


	double F1=integrator.integrate(f1,0,1);
	double F1_vt=integrator.vt_integrate(f2,0,1);
	Write($"The first integration gives {t} {F1}; Variable transformation {j} {F1_vt}\n");
	double F2=integrator.integrate(f3,0,1);
	double F2_vt=integrator.vt_integrate(f4,0,1);
	Write($"The fourth integration gives {k} {F2}; Variable transformation {n} {F2_vt}\n");
	}

}//
