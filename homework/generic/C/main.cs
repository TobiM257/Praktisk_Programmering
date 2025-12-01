using System;
using static System.Console;


public class main{
        public static void Main(){
		Write($"Trying to print a list of int\n");
                list<int> a = new list<int>();
                a.push(1);
                a.push(2);
                a.push(3);
                for( a.start(); a.current != null; a.next()){
                        Write($"{a.current.item}\n");
                }
		list<string> b= new list<string>();
		b.push("Apple");
		b.push("Orange");
		b.push("Pear");
		Write($"Printing a list of fruits\n");
		for( b.start(); b.current != null; b.next()){
                        Write($"{b.current.item}\n");
                }

		}

public class node<T>{
	public T item;
	public node<T> next;
	public node(T item){this.item=item;}
}


public class list<T>{
        public node<T> first=null,current=null;
        public void push(T item){
                if(first==null){
                        first=new node<T>(item);
                        current=first;
                }
                else{
                        current.next = new node<T>(item);
                        current=current.next;
                }
        }
        public void start(){ current=first; }
        public void next(){ current=current.next; }
}
}
