using System;
using static System.Math;
using static System.Console;
using static matrix;
using static vector;
using static System.Random; //Needed to generate random numbers
using System.Diagnostics; // used to measure the time for an execution
using System.Threading;
class main{
	public static void Main(){
	int N=800;// size of our matrix
	Random rnd= new Random();
	for(int k=10; k<=N;k+=20){
		matrix A = new matrix(k,k);
		for(int i=0;i<k;i++){
			for(int j=0; j<k;j++){
				int number=rnd.Next(1,6);
				A[i,j]= number;
			}// for for j
		}//for for i
	Stopwatch stopwatch= new Stopwatch();
	stopwatch.Start();
	QRGS qrgs=new QRGS(A);
	stopwatch.Stop();
	var t=stopwatch.ElapsedMilliseconds;
	Write($"{k} {t}\n");
	}//for: Using this to run the loop to make and calculate a kxk matrix
}//main


}// class
