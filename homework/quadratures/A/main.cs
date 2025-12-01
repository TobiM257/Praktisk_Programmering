using System;
using static System.Console;
using static System.Math;

class main{

	public static double erf2(double x){
	/// single precision error function (Abramowitz and Stegun, from Wikipedia)
	if(x<0) return -erf2(-x);
	double[] a={0.254829592,-0.284496736,1.421413741,-1.453152027,1.061405429};
	double t=1/(1+0.3275911*x);
	double sum=t*(a[0]+t*(a[1]+t*(a[2]+t*(a[3]+t*a[4]))));/* the right thing */
	return 1-sum*Exp(-x*x);
	}



	public static void Main(){
	Func<double,double> f1=x=>Sqrt(x);
	Func<double,double> f2=x=>1/Sqrt(x);
	Func<double,double> f3=x=>4*Sqrt(1-x*x);
	Func<double,double> f4=x=>Log(x)/Sqrt(x);
	Func<double,double> erf=x=>2.0/Sqrt(PI)*Exp(-x*x);




	Write($"Testing on the routine on given integrals on webpage\n");
	double F1=integrator.integrate(f1,0,1);
	Write($"The first integration gives {F1}\n");
	double F2=integrator.integrate(f2,0,1);
	Write($"The second integration gives {F2}\n");
	double F3=integrator.integrate(f3,0,1);
	Write($"The third integration gives {F3}\n");
	double F4=integrator.integrate(f4,0,1);
	Write($"The fourth integration gives {F4}\n");
	Write($"\n\n");

	for(int i=0;i<=100;i++){
	double v=0.1*i;
	double ERF=integrator.integrate(erf,0,v);
	Write($"{v} {ERF} {erf2(v)} \n");
	}

	}

}//
