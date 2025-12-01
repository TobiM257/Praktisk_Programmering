using System;
using static System.Console;

public partial class lsfit{
	public vector c;
	public matrix A;
	int m,n;
	public Func<double,double>[] fs;
	public lsfit(Func<double,double>[] f, vector x,vector y, vector dy){
		fs=f;
		n= x.size;
		m=fs.Length;
		A= new matrix(n,m);
		var b= new vector(n);
		for(int i=0; i<n;i++){
			b[i]=y[i]/dy[i];
			for(int k=0;k<m;k++){
			A[i,k]= fs[k](x[i])/dy[i];
			}// 2nd loop over k
		}// first loop over i
	var qrgs=new QRGS(A);
	c = qrgs.solve(b);
	}// Constructs our matrix and vector. The Equations are taking pdf: Eq 14:

	public matrix Cov(matrix A){
		var A_T=A.transpose();
		var A_TA=A_T*A;
		var qrgs2= new QRGS(A_TA);
		var cov=qrgs2.inverse();
		return cov;
	}// Calculate the covariance matrix

	public double eval(double z){
		double fit=0;
		for(int i=0; i<fs.Length;i++){
			fit += c[i]*fs[i](z);
		}//for
	return fit;
	}// eval
}//ls
