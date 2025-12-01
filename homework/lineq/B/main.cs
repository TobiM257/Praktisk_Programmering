using System;
using static System.Math;
using static System.Console;
using static matrix;
using static vector;
using static System.Random; //Needed to generate random numbers
class main{
	public static void Main(){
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
	QRGS qrgs= new QRGS(A);
	matrix A_I=qrgs.inverse();
	Write($"---------------------A^-1 Matrix---------------------\n");
	A_I.print();
	matrix I=A*A_I;
	Write($"---------------------I Matrix---------------------\n");
	I.print();
	matrix I_1=new matrix (n,n);
	I_1.set_identity();
	Write($"---------------------I Matrix from lib---------------------\n");
	I_1.print();
	Write($"---------------------is I from lib=I from QR? {I.approx(I_1)}---------------------\n");

}//main


}// class
