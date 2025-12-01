using static System.Math;
using System;
using static System.Double;

public class mc{

	public static (double,double) plainmc(Func<vector,double> f, vector a, vector b,int N){
	int dim=a.size;
	var rand= new Random();
	double V=1.0;
		for(int i=0;i<dim;i++){
			V *=b[i]-a[i];// The volume. Defining a box/cubic or higher order
		}//for
	double sum=0;
	double sum2=0;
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
}//class
