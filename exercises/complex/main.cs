using static System.Console;
using static System.Math;
using static cmath;
using static complex;
using System;


public static class main{
	static void Main(){
	// Calculate the value of square root of -1
	complex MinusOne = new complex(-1,0);
	complex SqrtMinusOne = sqrt(MinusOne);
		Write($"Sqrt(-1)={SqrtMinusOne}\n");
		Write($"The magnitude of (-1)={magnitude(SqrtMinusOne)}\n");

	// Calculate the value of square root of i
	complex PlusI = new complex(0,1);
	complex SqrtPlusI = sqrt(PlusI);
		Write($"Sqrt(I)={SqrtPlusI}\n");

	// Calculate the value of exp(i)
	complex ExpI=exp(PlusI);
		Write($"Exp(I)={ExpI}\n");

	// Calculate the value of exp(i*pi)
	complex IPi = new complex(0,PI);
	complex ExpIPi = exp(IPi);
		Write($"Exp(i*pi)={ExpIPi}\n"); 

	// Calculate the value of i to the power of i
	complex IPowI=PlusI.pow(PlusI);
		Write($"i^i={IPowI}\n");

	// Calculate the value of ln(i)
	complex LnI = log(PlusI);
		Write($"ln(i)={LnI}\n");

	// Calculate the value of sin(pi*i)
	complex SinIPi = sin(IPi);
		Write($"sin(pi*i)={SinIPi}\n");

}
}
