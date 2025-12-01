using System;
using static System.Math;
using static System.Console;
using static System.Double;

public class integrator{
public static double integrate(Func<double, double> f, double a, double b, double delta=0.001, double eps=0.001,
double f2=NaN, double f3=NaN){
	double h=b-a;
	if(IsNaN(f2)){
	f2=f(a+2.0*h/6);
	f3=f(a+4.0*h/6);
	}//if
	double f1=f(a+h/6), f4=f(a+5.0*h/6);
	double Q= (2*f1+f2+f3+2*f4)/6*(b-a);
	double q= (f1+f2+f3+f4)/4*(b-a);
	double err= Abs(Q-q);
	if (err<= delta+eps*Abs(Q)){return Q;}
	else{
	return integrate(f,a,(a+b)/2,delta/Sqrt(2),eps,f1,f2)+integrate(f,(a+b)/2,b,delta/Sqrt(2),eps,f3,f4);}

}//Integrate

public static double vt_integrate(Func<double, double> f, double a, double b, double delta=0.001, double eps=0.001,
double f2=NaN, double f3=NaN){
	if (a==-1 && b==1){
	Func<double,double> f_vt=x=>f(Cos(x))*Sin(x);
	return integrate(f_vt,0,PI);
}//if
	else{
	Func<double,double> f_vt=x=>f((a+b)/2+(b-a)/2*Cos(x))*Sin(x)*(b-a)/2;
	return integrate(f_vt,0,PI);
	}

}// Variable transformation



}//integrator
