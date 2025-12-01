using System;
using static System.Console;
using static System.Math;
using static cmath;

class main{
	static complex gamma(complex x){
		if(abs(x)<0){return abs(PI/sin(PI*x)/gamma(1-x));}
		if(abs(x)<9){return abs(gamma(x+1)/x);}
		complex lngamma=x*log(x+1/(12*x - 1/x/10)) -x + log(2*PI/x)/2;
		return exp(lngamma);

	}
	public static void Main(){
	complex a;
	for(double x =-5.1;x<=5.1; x+=1.0/8){
		for(double y=-5.1; y<=5.1; y+=1.0/8){
		a= new complex(x,y);
		Write($"{a.Re} {a.Im} {abs(gamma(a))}\n");
	}
	}
	}
}
