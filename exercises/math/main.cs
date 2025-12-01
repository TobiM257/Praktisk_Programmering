using static System.Console;
using static System.Math;

public static class math{
	public static void test(){
		double sqrt2=Sqrt(2.0);
		Write($"sqrt(2) = {sqrt2}\n");
		Write($"sqrt2*sqrt2 = {sqrt2*sqrt2} (should be equal 2)\n");
		double e_pi=Exp(PI);
		double pi_e=Pow(PI,Exp(1));
		Write($"e^pi={e_pi}\n");
		Write($"Pi^e={pi_e}\n");
}
}

public static class main {
static void Main(){
math.test();
}
}
