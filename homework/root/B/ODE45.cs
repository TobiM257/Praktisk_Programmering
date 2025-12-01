using System;
using static System.Math;
using static System.Console;


public class ode45{
	public static (vector, vector) rkstep45(Func<double,vector,vector> f,
	double x, // value of the variable
	vector y, // value of the function
	double h // steps to be taken
	){
	vector k1= h*f(x,y);
	vector k2= h*f(x+1.0/4*h,y+1.0/4*k1);
	vector k3= h*f(x+3.0/8*h,y+3.0/32*k1+9.0/32*k2);
	vector k4= h*f(x+12.0/13*h,y+1932.0/2197*k1-7200.0/2197*k2+7296.0/2197*k3);
	vector k5= h*f(x+h,y+439.0/216*k1-8.0*k2+3680.0/513*k3-845.0/4104*k4);
	vector k6= h*f(x+1.0/2*h,y-8.0/27*k1+2.0*k2-3544.0/2565*k3+1859.0/4104*k4-11.0/40*k5);

	vector yh= y+16.0/135*k1+0*k2+6656.0/12825*k3+28561.0/56430*k4-9.0/50*k5+2.0/55*k6;// Equation 18 from ODE pdf
	vector erv=(16.0/135-25.0/216)*k1+(0.0)*k2+(6656.0/12825-1408.0/2565)*k3+(28561.0/56430-2197.0/4104)*k4+(-9.0/50+1.0/5)*k5+(2.0/55)*k6; //Error
	// Found on Wiki again.
	return (yh,erv);
	}// rkstep45 also known as Fehlberg's 45 method. Butcher table founded on wiki

	public static vector driver(
	Func<double, vector, vector> f,
	double a, //starting point
	vector ya, //Initial value
	double b, // end point
	genlist<double> xslist=null,
	genlist<vector> yslist=null,
	double acc=1e-16,
	double eps=1e-16,
	double h=0.01 //step size
	){
	if (a>b) throw new Exception("Driver:a>b");
	double x=a;
	vector y=ya;
	do{
		if(x>=b) {return y;}
			if(x+h>b) {h=b-x;}

			var (yh,erv) = rkstep45(f, x, y, h);
			vector tol= new vector(erv.size);
			bool tolOK=true;
			for(int i=0;i< tol.size;i++){
			tol[i]=Max(acc,Abs(yh[i])*eps)*Sqrt(h/(b-a));
			tolOK= tolOK && erv[i]<tol[i];
			}// for
			if(tolOK){
			x+=h;
			y=yh;

			xslist.push(x);
			yslist.push(y);
			}// if: accepting step
			double factor = tol[0]/Abs(erv[0]);
			for(int i=1;i<tol.size;i++){
				factor=Min(factor,tol[i]/Abs(erv[i]));
			}// for
			h = h*Min(Pow(factor, 0.25)*0.95, 2);
	} while(true);
	}//driver
}// ode45 main


