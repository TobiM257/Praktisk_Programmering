using System;
using static System.Console;
using static System.Math;

public class main{

	public static  vector E,Err,Sig;

	public static void Main(){
	var energy = new genlist<double>();
	var error= new genlist<double>();
	var signal =new genlist<double>();

	//Loading data

	char[] delimiters = {' ','\t'};
	var options = StringSplitOptions.RemoveEmptyEntries;

	for(string line=ReadLine(); line!=null; line=ReadLine()){
		var words = line.Split(delimiters,options);
		int n = words.Length;
		var numbers = new double[n];
		for(int i=0;i<n;i++){
			numbers[i]= double.Parse(words[i]);
			//Write($"{numbers[i]}\n");
			if(i%3==0){energy.push(numbers[i]);}
			if(i%3==1){signal.push(numbers[i]);}
			if(i%3==2){error.push(numbers[i]);}
			}
	}


	E= new vector(energy.data.Length);
	Err= new vector(energy.data.Length);
	Sig= new vector(energy.data.Length);
	Write($"Writing the energy[GeV] cross-section[certain units] and experimental uncertainty[same units]\n\n");
	for(int i=0;i<energy.data.Length;i++){
		E[i]=energy.data[i];
		Err[i]=error.data[i];
		Sig[i]=signal.data[i];
		Write($"{i} {E[i]} {Err[i]} {Sig[i]} \n");
	}//for


	Write($"\nFitting the data points to the Breit-Wigner Function\n");
	vector xstart=new vector(120, 3, 6);
	var (fit,steps)= mini.qnewton(chi2,xstart,1e-6);
	Write($"The mass of the Higgs Boson is {fit[0]}\n");
	Write($"The scale factor is {fit[2]}\n");
	Write($"The width of the resoance is {fit[1]} \n");
	Write($"It took {steps} to find these values");

	using(var outfile = new System.IO.StreamWriter("fit.txt")){
		for(double i=E[0]; i<=E[energy.data.Length-1];i+=0.125){
		outfile.Write($"{i} {fit[2]*breitwigner(i,fit[0],fit[1])} \n");
		}
	}// Steamwriter

	}//main


	public static double breitwigner(double e, double m, double G){
	return 1/(Pow((e-m),2)+G*G/4);
	}

	public static double chi2(vector x){
	double m=x[0];
	double G=x[1];
	double A=x[2];
	double sum=0;
	for(int i=0;i<E.size;i++){
		double e=E[i];
		double y=Sig[i];
		double dy=Err[i];
		sum+=Pow((A*breitwigner(e,m,G)-y)/dy,2);
		}//for
	return sum;
	}
}//class

