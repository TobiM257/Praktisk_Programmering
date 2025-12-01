using System;
using static System.Console;
using static System.Math;

public class mini{

	public static vector gradient(Func<vector,double> f, vector x0){
	vector x=x0.copy();
	int n= x.size;
	vector g= new vector(n);
	double delta=Pow(2,-26);
	double fx=f(x);
	for(int i=0;i<n;i++){
		double dx=Abs(x[i])*delta;
		if(Abs(x[i])<Sqrt(delta)){dx=delta;}
		x[i]+=dx;
		g[i]=(f(x)-fx)/dx;
		x[i]-=dx;
	}//for
	return g;
	}// gradient

	public static (vector,int) qnewton(Func<vector,double> f, vector xstart, double acc){
	double fx=f(xstart);
	vector gx=gradient(f,xstart);
	vector x=xstart.copy();
	matrix B=matrix.id(xstart.size);
	double delta=Pow(2,-26);
	int nsteps=0;
	while(nsteps<9999999){
		nsteps++;
		vector DX= -B*gx; // Equation 6 in the pdf
		if(DX.norm()<delta*DX.norm()){break;} //While stops
		if(gx.norm()<acc){break;}


		vector z;

		double fz,l=1;
			while(true){
				z=x+DX*l;
				fz=f(z);
				if(fz<fx){break;}//We are moving the right way
				if(l<delta){
				B.setid();
				break;}
				l/=2;
			}//while
		vector s=z-x;
		vector gz=gradient(f,z);
		vector y=gz-gx;
		vector u=s-B*y;
		double uTy=u.dot(y);

		if(Abs(uTy)>1e-6){
		B.update(u,u,1/uTy);
		}//if

		x=z;
		gx=gz;
		fx=fz;

	}//while

	return (x, nsteps);
	}//

}// class
