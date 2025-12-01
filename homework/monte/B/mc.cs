using static System.Math;
using System;
using static System.Double;
using static System.Console;
public class mc{

	public static (double,double) plainmc(Func<vector,double> f, vector a, vector b,int N){
	int dim=a.size;
	var rand= new Random();
	double V=1.0;
		for(int i=0;i<dim;i++){
			V *=b[i]-a[i];// The volume. Defining a box/cubic or higher order
		}//for
	double sum=0.0;
	double sum2=0.0;
	var x=new vector(dim);
	for(int n=0;n<N;n++){
		for(int k=0;k<dim;k++){
			x[k]=a[k]+rand.NextDouble()*(b[k]-a[k]);//
		}//for
		double fx=f(x);
		sum +=fx;
		sum2 +=fx*fx;
	}//for
	double mean=sum/N;
	double sigma=Sqrt(sum2/N-mean*mean);
	var result= (mean*V,sigma*V/Sqrt(N));
	return result;
	} //plainmc



	public static (double,double) haltonmc(Func<vector,double> f, vector a, vector b,int N){
	int dim=a.size;
	double V=1.0;
		for(int i=0;i<dim;i++){
			V *=b[i]-a[i];// The volume. Defining a box/cubic or higher order
		}//for
	double sum=0.0;
	double sum2=0.0;
	var x=new vector(dim);
	var xer=new vector(dim);
	for(int n=1;n<N;n++){
		var rand= halton(n,dim);
		var rerror= halton(n,dim,6);
		for(int k=0;k<dim;k++){
			x[k]=a[k]+rand[k]*(b[k]-a[k]);//
			xer[k]=a[k]+rerror[k]*(b[k]-a[k]);
			Error.Write($"{x[k]} {rand[k]} ");
		}//for
		Error.Write($"\n");
		double fx=f(x);
		double fxerr=f(xer);
		sum +=fx;
		sum2 +=fxerr;
	}//for
	double mean=sum/N;
	double mean2=sum2/N;
	var result= (mean*V,Abs(mean*V-mean2*V));
	return result;
	} //Haltonmc



	public static double corput(int n, int bs){
	double q=0.0;
	double bk=1.0/bs;
	while(n>0){
	q +=(n % bs)*bk;
	n /=bs;
	bk /=bs;
	}//While
	return q;
	}//corput

	public static vector halton(int n, int d, int offset=0){
	vector v= new vector(d);
	int[] bs =new int[] {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67};

	if(d > bs.Length) {
			throw new Exception("d is larger than the dimension of bs. .");
		}//if

	for(int i=0; i<d; i++){
	v[i]=corput(n,bs[i+offset]);
	}//for
	return v;
	}//Halton


}//class
