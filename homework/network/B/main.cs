using System;
using static System.Console;
using static System.Math;

class main{
	public static void Main(){
	Write($"Testing our artificial neural networks \n");
	int n=6; // number of hidden neurals;
	Func<double,double> f1= x=>x*Exp(-x*x);
	Func<double,double> f1_diff=x=> (1-2*x*x)*Exp(-x*x);
	Func<double,double> f1_int=x=>-0.5*Exp(-x*x);
	Func<double,double> f2=x=> Cos(5*x-1)*Exp(-x*x);

	Write($"There is {n} hidden neurals\n");
	Write($"Their goal is to interpolate f2(x)=Cos(5*x-1)*Exp(-x*x)\n");
	Write($"We are using a gaussian wavelet as the activation function for the neurals \n");
	Write($"We are now also trying to find the antideriative and the deriative\n");

	ann network=new ann(n,f1,f1_int,f1_diff);

	double a=-1;
	double b=1;

	int N=25;

	vector xs=new vector(N);
	vector ys= new vector(N);

	using(var outfile=new System.IO.StreamWriter("Table.txt")){
	for(int i=0; i<xs.size;i++){
	xs[i]=a+(b-a)*i/(N-1);
	ys[i]=f2(xs[i]);
	outfile.Write($"{xs[i]} {ys[i]} \n");
	}
	outfile.Write($"\n\n");

	for(int k=0;k<network.n;k++){
	network.p[3*k+0]=a+(b-a)*k/(network.n-1);
	network.p[3*k+1]=1;
	network.p[3*k+2]=1;
	}

	network.train(xs,ys);
	for(double z=a;z<=b;z+=1.0/64){
	outfile.Write($"{z} {network.response(z)} {network.response_int(z)} {network.response_diff(z)}\n");
	}
	}//Stream
	Write($"Number of steps taken to find the minimal of Costfunction in neural network is {network.N}\n");
	var Res1=integrator.vt_integrate(f2,a,b);
	Write($"The integral of Cos(5*x-1)*Exp(-x*x) is {Res1} according to our quadrature routine\n");
	Write($"The value of the antiderivativ on the Interpolation figur is {network.response_int(b)}\n");
	Write($"This gives a difference as {Res1 - network.response_int(b)}\n");
	Write($"A better result can be obtained by improving the accuracy of the minimization by the cost of computing time \n");
	}

}
