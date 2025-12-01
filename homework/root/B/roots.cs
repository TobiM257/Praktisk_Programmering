using System;
using static System.Console;
using static System.Math;

public class rs{

	public static vector newton(Func<vector,vector> f, vector x0, double eps=1e-2){
	int n=x0.size; //Number of function needs to be solve;
	matrix J= new matrix(n,n);
	vector x=x0.copy();
	vector x2= new vector(n);
	vector fx2= new vector(n);

	double dx=0;

	bool scan1=true;
	while(scan1){

	vector fx=f(x);
		for(int i=0;i<n;i++){
		dx=Abs(x[i])*Pow(2,-26);
		x[i] +=dx;
		vector df=f(x)-fx; //Somehow need to take the indexs in the vector of the function
		for(int k=0;k<n;k++){
		J[k,i]= df[k]/dx;
		}//
		x[i] -=dx;// Need to remove this again otherwise it will keep adding dx to terms not relevant
	}//Trying to calculate equation 6 and 7 in the pdf
	QRGS qrgs= new QRGS(J);
	var DX=qrgs.solve(-fx);
		for(int j=0; j<DX.size;j++){
		};
	double l=2;
	bool scan2=true;
		while(scan2){
			l /=2;
			x2=x+l*DX;
			fx2=f(x2);
			if(fx2.norm()<(1.0-l/2)*fx.norm() || l<1.0/64){
			scan2=false;
			}// stops the loop if condition is met

		}//while
		x=x2;
		fx=fx2;
		if(fx.norm()<eps){scan1=false;}// The condition has been met
	}//first while

	return x;
	}//newton

}// class rs
