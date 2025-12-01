using System;
using static System.Console;
using static System.Math;
class main{
	public static void Main(){
	Write($"The radial wave functions can be seeing in radial_wavefunction.png\n");
	Write($"The Convergence can be seeing in R and dr convergence.png\n");
	Plot_R();
	}//Main



	public static void ConvergenceR(double rmax, int N){
	double dr=0.1;
	using(var outfile = new System.IO.StreamWriter("R_Convergence.txt")){
	for(int i=5;i<=rmax;i++){
	int npoints=(int) (rmax/dr);
	(matrix D1, matrix V1, vector r1, double dr1)=Hamiltonian(i,npoints);
	outfile.Write($"{i} {D1[0,0]} {D1[1,1]} {D1[2,2]}\n");
	}//for
	}//SteamWriter
	}// ConvergenceR

	public static void Plot_R(){
	(matrix D1, matrix V1, vector r1, double dr1)=Hamiltonian(30,150);
	using(var outfile = new System.IO.StreamWriter("Radial.txt")){
		int indx=5;
		double factor0=V1[indx,0]/rfunc.f0(r1[indx]);
		double factor1=V1[indx,1]/rfunc.f1(r1[indx]);
	outfile.Write($"{-1} {0} {0} {0} {0} {0} \n");
	for(int i=0;i<150;i++){
	outfile.Write($"{i} {r1[i]} {V1[i,0]} {rfunc.f0(r1[i])*factor0} {V1[i,1]} {rfunc.f1(r1[i])*factor1} \n");
	}//for
	}//StreamWriter
	}//Plot_R

	public static void ConvergenceN(double rmax ,int N){
	using(var outfile = new System.IO.StreamWriter("N_Convergence.txt")){
	for(int i=3;i<N;i+=2){
	(matrix D1, matrix V1, vector r1, double dr1)=Hamiltonian(rmax,i);
	outfile.Write($"{dr1} {D1[0,0]} {D1[1,1]} {D1[2,2]}\n");
	}//for
	}//SteamWriter
	}// Notice this is now convergence for dr after fixing!!!!!!!!!

	public static (matrix, matrix , vector, double) Hamiltonian(double rmax, int n){
	double dr= rmax/n;
	vector r= new vector(n);
	for(int i=0;i<n;i++){r[i]=dr*(i+1);}
	matrix K = new matrix(n,n);
	matrix V = new matrix(n,n);
	K.set_identity();
	V.set_identity();
		for(int i=0;i<n-1;i++){
		K[i,i]=-2;
		K[i+1,i]=K[i,i+1]=1;
		V[i,i]=-1/r[i];
		}// for
		K[n-1,n-1]=-2;
		V[n-1,n-1]=-1/r[n-1];
	K*=-0.5/dr/dr;
	matrix H=K+V;// Hamilontian matrix
	matrix V_eigen= new matrix(n,n);
	V_eigen.set_identity();
	matrix D=H.copy();
	int sweeps=evd.Cyclic(D,V_eigen);
	return(D,V_eigen,r,dr);
	}

}//main class
