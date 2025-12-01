using System;
using static System.Math;
using static System.Console;
using static matrix;
using static vector;
using static System.Random; //Needed to generate random numbers
class main{
	public static void Main(){
	Write($"---------------------Linear Equation by QR---------------------\n");
	int n= 5;
	int m= 5;
	matrix A = new matrix(n,m);
	Random rnd= new Random();
		for(int i=0;i<n;i++){
			for(int j=0; j<m;j++){
				int number=rnd.Next(1,6);
				A[i,j]= number;
			}// for for j
		}//for for i
	Write($"---------------------A Matrix---------------------\n");
	A.print();
	matrix I= new matrix(n,n);
	I.set_identity();
	QRGS qrgs= new QRGS(A);
	matrix R=qrgs.R;
	matrix Q=qrgs.Q;
	matrix QT=Q.transpose();
	matrix QTQ=QT*Q;
	matrix A_QR=Q*R;
	Write($"---------------------R Matrix---------------------\n");
	R.print();
	Write($"---------------------Q Matrix---------------------\n");
	Q.print();
	Write($"---------------------Q Transpose---------------------\n");
	QT.print();
	Write($"---------------------Q Transpose * Q---------------------\n");
	QTQ.print();
	Write($"Is QTQ=I? {QTQ.approx(I)}\n");
	Write($"---------------------Q*R=A---------------------\n");
	A_QR.print();
	Write($"Is Q*R=A? {A_QR.approx(A)}\n");

	matrix A_2 = new matrix(n,n);
	vector b = new vector(n);
		for(int i=0;i<n;i++){
			b[i]=rnd.Next(1,10);
			for(int j=0; j<n;j++){
				A_2[i,j]= rnd.Next(1,10);
			}// for for j
		}//for for i
	QRGS qrgs2=new QRGS(A_2);
	matrix Q2=qrgs2.Q;
	matrix R2=qrgs2.R;
	matrix Q2R2=Q2*R2;
	Write($"Trying to solve for x in a linear system\n");
	Write($"---------------------b---------------------\n");
	b.print();
	var x=qrgs2.solve(b);
	Write($"---------------------x---------------------\n");
	x.print();
	Write($"---------------------A_2*x---------------------\n");
	vector Ax=A_2*x;
	Ax.print();
	Write($"Is A2*x=b? {Ax.approx(b)}\n");
}//main


}// class
