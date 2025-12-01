using System;
using static System.Console;
using static System.Math;

public class main{
	public static double Fe(double e, double r, double rmin=1e-3, double acc=1e-16, double eps=1e-16){
	if(r<rmin){return r-r*r;}
	Func<double,vector,vector> swave =(x,y) =>new vector(y[1],-2*(1/x+e)*y[0]);
	vector yrmin = new vector(rmin-rmin*rmin,1-2*rmin);
	genlist <double> xs= new genlist <double>();
	genlist <vector> ys= new genlist <vector>();
	vector yrmax = ode45.driver(swave,rmin,yrmin,r,xs,ys,acc,eps);
	return yrmax[0];
	}

	public static double rootE(double rmin, double rmax,double acc=1e-16, double eps=1e-16){
	Func<vector,vector> master= (vector v)=> {
	double e=v[0];
	double f_r_max=Fe(e,rmax, rmin,acc,eps);
	return new vector(f_r_max);
	};
	vector vstart= new vector(-1.0);
	vector root= rs.newton(master,vstart);
	double E=root[0];
	return E;
	}//energy

	public static void Main(){
	double Energy=rootE(1e-3,8);
	Write($"The energy is {Energy} for rmin=1e-3[bohr] and rmax 8[bohr]\n");
	Write($"---------------------------------------------------------\n");
	Write($"The wavefunction can be found in Solution.txt\n");
	for(double r=0; r<=8; r+=1.0/32){
		Error.Write($"{r} {Fe(Energy,r)} {r*Exp(-r)}\n");
		}
	Write($"---------------------------------------------------------\n");
	Write($"rmax-Energy convergence can be found in rmax_Convergence.txt and in the corresponding png\n");
	using(var outfile = new System.IO.StreamWriter("rmax_Convergence.txt")){
		for(double i=1; i<=20;i++){
		double Ermax=rootE(1e-3,i);
		outfile.Write($"{i} {Ermax} \n");
		}
	}// Steamwriter
	Write($"---------------------------------------------------------\n");
	Write($"rmin-Energy can be found in rmin_Convergence.txt and in the corresponding png\n");
	using(var outfile = new System.IO.StreamWriter("rmin_Convergence.txt")){
		for(double i=1; i>=1e-3;i-=0.02){
		double Ermin=rootE(i,8);
		outfile.Write($"{i} {Ermin} \n");
		}
	}// Steamwriter
	Write($"---------------------------------------------------------\n");
	Write($"Convergence of energy in terms of accuracy can be found in acc_Convergence.txt and in the corresponding png\n");
	using(var outfile = new System.IO.StreamWriter("acc_Convergence.txt")){
		for(double i=0.001; i>=1e-16;i-=1e-6){
		double Eacc=rootE(1e-3,8,i,1e-16);
		outfile.Write($"{i} {Eacc} \n");
		}
	}// Steamwriter
	Write($"---------------------------------------------------------\n");
	Write($"The Convergence of Energy in terms of tolerance can be found in eps_Convergence and a figur can be found as EpsConvergence.png \n");
	using(var outfile = new System.IO.StreamWriter("eps_Convergence.txt")){
		for(double k=0.001; k>=1e-16;k-=1e-6){
		double Eeps=rootE(1e-3,8,1e-16,k);
		outfile.Write($"{k} {Eeps} \n");
		}
	}// Steamwriter




	}//Main

}//
