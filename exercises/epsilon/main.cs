using static System.Console;
using static System.Math;

static public class epsilon {
	public static bool approx(double a, double b, double tau=1e-9, double epsilo=1e-9){
	if(Abs(a-b)<tau)
	{
	return true;
		//{Write($"true\n");} Why do I need a return?
	}
	else
	{
	return false;
	}
}



	static void Main(){
	int i=1;
	while (i+1>i)  {i++;}{
		Write($"My max int (from while loop) is {i}\n");
		Write($"My max int (from int.MaxValue) is {int.MaxValue}\n");
}
	int k=1;
	while (k-1<k) {k--;}{
		Write($"My lowest int (from while loop) is {k}\n");
		Write($"My lowest int (from int.MinValue) is {int.MinValue}\n");
}
	double x=1; while(1+x!=1){x/=2;} x*=2;
	float y=1F; while((float)(1F+y) != 1F){y/=2F;} y*=2F;
		Write($"My value of epilson (from double) is {x}\n");
		Write($"My value of epilson (from float) is {y}\n");

	int n=(int)1e6;
	double epsil=Pow(2,-52);
	double tiny=epsil/2;
	double sumA=0,sumB=0;
		sumA+=1; for(int j=0;j<n;j++){sumA+=tiny;}
			Write($"sumA-1 = {sumA-1:e} should be {n*tiny:e}\n");
		 for(int j=0;j<n;j++){sumB+=tiny;} sumB+=1;
			Write($"sumB-1 = {sumB-1:e} should be {n*tiny:e}\n");
	Write($"The reason that sumB gives a number is that c# does not disregards tiny+tiny \n");
	Write($"If one add 1+tiny+tiny+tiny. It will compare 1+tiny and see that tiny does not change the value and disregards it\n");
	Write($"Using an approx to see if 2 numbers are the same \n");
	Write($"1,1: {approx(1,1)}\n");
	Write($"1,2: {approx(1,2)}\n");
}
}
