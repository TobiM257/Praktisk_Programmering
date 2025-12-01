using System;
using static System.Console;
using static System.Math;
using static cmath;
using static complex;


class main{


	public static void Main(){

	int j=0, k=0,n=0;
	Func<complex,complex> f1=x=>{j++; return sqrt(x);};
	Func<complex,complex> f2=x=>{k++; return 1/(2*sqrt(x));};
	complex a= new complex (0,0);
	complex b= new complex (1,0);
	complex F1=integrator.adapter(f1,a,b);
	Write($"----------------Testing----------------\n");
	Write($"The first integration gives with f(x)=sqrt(x) from 0 to 1 gives {F1} and needed {j} calls\n");
	Write($"The real result is 2/3 \n");
	complex a2= new complex (0,-1);
	complex b2= new complex(0,1);
	complex F2=integrator.adapter(f1,a2,b2);
	Write($"The second integration gives with f(x)=sqrt(x) from -i to i gives {F2} and needed {j} calls\n");
	Write($"The real result is 0.94i\n");
	Write($"--------------------------------\n");
	Write($"Now trying with Clenshaw Curtis variable transformation for a complex function\n");
	complex F2_vt=integrator.vt_integrate(f1,a2,b2);
	Write($"The 2nd integration gives with f(x)=sqrt(x) from -i to i gives with transformation gives {F2_vt} and needed {j} calls\n");
	complex F1_vt=integrator.vt_integrate(f1,a,b);
	Write($"The 1st integration gives with f(x)=sqrt(x) from 0 to 1 gives with transformation gives {F1_vt} and needed {j} calls\n");
	Write($"A new integration where we take the function 1/(2*sqrt(x)) with new limits to be 1+2i to 10+20i\n");
	complex a3= new complex(1,2);
	complex b3= new complex(10,20);
	complex F3=integrator.adapter(f2,a3,b3);
	Write($"This integration gives {F3} with {k} calls \n");
	Write($"The real result is 2.75+1.70i \n");
	Write($"Trying with Clenshaw-Curtis transformation on the function\n");
	complex F3_vt=integrator.vt_integrate(f2,a3,b3);
	Write($"The result is {F3_vt} and needed {k} calls \n");
	Write($"------------------------------------------------\n");
	complex a_0=new complex(0,0.5); //Used in the next integral
	Func<complex,complex> f3=x=>{n++; return 1/(1+a_0*cos(x));};
	complex a4= new complex(0,0);
	complex b4= new complex(2*PI,0);
	complex F4=integrator.adapter(f3,a4,b4);
	Write($"The integration of f(x)=1/(1+a*cos(x)) where |a|<1 is {F4} and needed {n} calls\n");
	Write($"The solution can also be found by using contour integral see example 11.8.1 on page 523 in Mathematical methods for physicists by Arfken,Weber, and Harris\n");
	complex s= 2*PI/sqrt(1-a_0.pow(2));
	Write($"The result according to the book is {s} and is this the same as our quadrature? Is the norm of {s} - {F4} smaller than 1e-09? {magnitude(s-F4)<1e-09}\n");
	Write($"--------------------------------\n");
	Write($"I will now try to implent bessel functions\n");
	Write($"I will use equation 14.17 in Mathematical methods for physicists by Arkfen, Weber, Harris. Here I will make a integral over a unit circle\n");
	Write($"The Bessel functions up to the 4th order can be found in Bessel_functions.png \n");
	Write($"The 1st order bessel function at x=1 has a value of: Real part={besselj(1,1).Re} imaginary part={besselj(1,1).Im}\n");

	using(var outfile = new System.IO.StreamWriter("Bessel0.txt")){
	for(double i=0;i<=10;i+=1.0/8){
	outfile.Write($"{i} {besselj(0,i).Re} {besselj(0,i).Im}\n");
	}//for
	}//SteamWriter


	using(var outfile = new System.IO.StreamWriter("Bessel1.txt")){
	for(double i=0;i<=10;i+=1.0/8){
	outfile.Write($"{i} {besselj(1,i).Re} {besselj(1,i).Im}\n");
	}//for
	}//SteamWriter


	using(var outfile = new System.IO.StreamWriter("Bessel2.txt")){
	for(double i=0;i<=10;i+=1.0/8){
	outfile.Write($"{i} {besselj(2,i).Re} {besselj(2,i).Im}\n");
	}//for
	}//SteamWriter

	using(var outfile = new System.IO.StreamWriter("Bessel3.txt")){
	for(double i=0;i<=10;i+=1.0/8){
	outfile.Write($"{i} {besselj(3,i).Re} {besselj(3,i).Im}\n");
	}//for
	}//SteamWriter

	using(var outfile = new System.IO.StreamWriter("Bessel4.txt")){
	for(double i=0;i<=10;i+=1.0/8){
	outfile.Write($"{i} {besselj(4,i).Re} {besselj(4,i).Im}\n");
	}//for
	}//SteamWriter






}

	public static complex besselj(int n, double x){
		complex I = new complex(0,1);
		Func<complex,complex> bjn = t =>exp(I*x*sin(t))/(exp((n+1)*I*t))*I*exp(I*t);
		complex theta0=new complex(0,0);
		complex theta1= new complex(2*PI,0);
		return 1/(2*PI*I)*integrator.vt_integrate(bjn,theta0,theta1);
	}



}//
