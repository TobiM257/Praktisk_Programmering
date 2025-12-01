using System;
using static System.Console;

class main{
	public static void Main(){

	var list = new genlist<double[]>();
	char[] delimiters = {' ','\t'};
	var options = StringSplitOptions.RemoveEmptyEntries;

	for(string line=ReadLine(); line!=null; line=ReadLine()){
		var words = line.Split(delimiters,options);
		int n = words.Length;
		var numbers = new double[n];
		for(int i=0;i<n;i++){
			numbers[i]= double.Parse(words[i]);}
			list.push(numbers);
	}
	for(int i=0;i<list.size;i++){
		var numbers = list.data[i];
		foreach(var number in numbers)
		Write($"{number:e}\n");
		Write($"\n");
	}


	Write($"We are now trying to remove an element from the list\n");
	Write($"The size before removing one element is : {list.size}\n");
	Write($"i=3 has been chosen to be removed\n");
	list.remove(3);
		for(int i=0;i<list.size;i++){
		var numbers = list.data[i];
		foreach(var number in numbers)
		Write($"{number:e}\n");
		Write($"\n");}
	Write($"The size is now: {list.size}\n");
}
}
