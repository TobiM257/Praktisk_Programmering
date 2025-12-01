using System;
using static System.Console;

public class QRGS{
	public matrix Q,R,A_1;
	public int m,n;
	public QRGS(matrix A){
		n=A.size1;
		m=A.size2;
		A_1=A.copy();
		Q=A_1.copy();
		R = new matrix(m,m);
			for(int i=0;i<m;i++){
				R[i,i]=Q[i].norm();
				Q[i]=Q[i]/R[i,i];
				for(int j=i+1;j<m;j++){
					R[i,j]=Q[i].dot(Q[j]);
					Q[j]=Q[j]-Q[i]*R[i,j];
//Error.WriteLine($"i={i} j={j} Qi.Qj={Q[i].dot(Q[j])}");
				}//for for j
			}//for for i

	}//QRGS. Input matrix A and calulate Q and R from it. These equation are taking from lineq pdf.


	public vector solve(vector b){
		matrix Q_T=Q.transpose();
		var x= Q_T*b;
			for(int i=x.size-1;i>=0;i--){
			double sum=0;
				for(int k=i+1;k<x.size;k++){
					sum+=R[i,k]*x[k];
				}// for
			x[i]=(x[i]-sum)/R[i,i];
			}// for
	return x;
	}//back substitute of transpose Q*b

	public matrix inverse(){
	matrix I = new matrix(n,n);
	matrix A_In= new matrix(n,n);
	I.set_identity();
		for(int i=0;i<n;i++){
			vector ei = I[i];
			vector c = solve(ei);
			A_In[i]=c;
		}//for
	return A_In;
	}//inverse

	public double det(){
		double d=1;
		for(int i=0;i<n;i++){
		d*=R[i,i];
		}// for to calculate the determinant of R
		return d;
		// for ;using equation 45 in the pdf
	}// to find the determinant

}// class
