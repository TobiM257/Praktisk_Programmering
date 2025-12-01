using System;
using static System.Console;
using static System.Math;
class main{
	public static void Main(){
	int n= 3;
	int m= 3;
	matrix A = new matrix(n,m);
	matrix V = new matrix(n,m);
	Random rnd= new Random();
		for(int i=0;i<n;i++){
			for(int j=i; j<m;j++){
				double number=rnd.NextDouble();
				A[i,j]=A[j,i]=number;
			}// for for j
		}//for for i
	Write($"---------------------A Matrix---------------------\n");
	A.print();
	matrix D=A.copy(); // This matrix will contain eigenvalues on the diagonal
	int sweeps= evd.Cyclic(D,V);
	Write($"---------------------D Matrix---------------------\n");
	D.print("D=");
	Write($"---------------------V Matrix---------------------\n");
	V.print("V=");
	var tmp=V.T*A*V;
	Write($"---------------------V.T*A*V Matrix---------------------\n");
	tmp.print("VT*A*V=");
	Write($"---------------------V.T*V Matrix---------------------\n");
	tmp = V.T*V;
	tmp.print("VT*V=");
	Write($"---------------------V*V.T Matrix---------------------\n");
	tmp = V*V.T;
	tmp.print("V*VT=");



	}//Main


}//main class
