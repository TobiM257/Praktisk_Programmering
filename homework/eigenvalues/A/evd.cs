using System;
using static System.Math;

public partial class evd{
	public static void timesJ(matrix A,int p, int q, double theta){
	double c=Cos(theta);
	double s=Sin(theta);
		for(int i=0;i<A.size1;i++){
		double aip = A[i,p];
		double aiq=A[i,q];
		A[i,p]= c*aip-s*aiq;
		A[i,q]= s*aip+c*aiq;
		}//for
	}//timesJ

	public static void Jtimes(matrix A, int p, int q, double theta){
	double c=Cos(theta);
	double s=Sin(theta);
		for(int j=0;j<A.size1;j++){
		double apj=A[p,j];
		double aqj=A[q,j];
		A[p,j]=c*apj+s*aqj;
		A[q,j]=-s*apj+c*aqj;
		}//for
	}//Jtimes

	public static int Cyclic(matrix A, matrix V){
	int n=A.size1;
	int sweeps=0;
	V.set_unity();
	bool changed;
	do{
		sweeps++;
		changed=false;
		for(int p=0;p<n-1;p++){
		for(int q=p+1;q<n;q++){
		double apq=matrix.get(A,p,q);
		double app=matrix.get(A,p,p);
		double aqq=matrix.get(A,q,q);
		double theta=0.5*Atan2(2*apq,aqq-app);
		double c=Cos(theta);
		double s=Sin(theta);
		double app_new=c*c*app-2*s*c*apq+s*s*aqq;
		double aqq_new=s*s*app+2*s*c*apq+c*c*aqq;
			if(app_new!=app || aqq_new!=aqq){
			changed=true;
			timesJ(A,p,q,theta);
			Jtimes(A,p,q,-theta);
			timesJ(V,p,q,theta);

			}//if statement
		}// loop over q
		}// lop over p
	}while(changed);
	return sweeps;
	}//Cyclic





}//
