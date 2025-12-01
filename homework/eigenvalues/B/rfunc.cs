using static System.Math;
using static System.Console;
using System;

public static partial class rfunc{
	public static Func<double,double> f0 = x=> x*Exp(-x);
	public static Func<double,double> f1 = x=> x*(1-x/2)*Exp(-x/2);
}//rfunc

