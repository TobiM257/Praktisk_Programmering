using static System.Console;
using static System.Math;
using System;

public class vec{
	public double x,y,z;

	//constructors
	public vec(double x, double y, double z){
		this.x=x;this.y=y;this.z=z;
		}

	public vec(){x=y=z=0;}

	//print method: u.print("u=");
	public void print (string s){
		Write(s);
		Write($"{x} {y} {z}\n");
		}
	public void print(){this.print("");}

	public static void print (vec v){v.print("static method:");}

	public static vec operator*(vec u, double c){
	return new vec(c*u.x,c*u.y,c*u.z);	
	}

	public static vec operator*(double c, vec u){
	return u*c;
	}

	public static vec operator+(vec u, vec v){
	return new vec(u.x + v.x, u.y + v.y, u.z + v.z);
	}

	public static vec operator-(vec u, vec v){
	return new vec(u.x - v.x, u.y - v.y, u.z - v.z);
	}

	public static vec operator-(vec u){
	return -1*u;
	}

	//Implementing dot- and crossproduct: for part B

	
	public double dot(vec other){
	return this.x*other.x+this.y*other.y+this.z*other.z;
	}

	public static double dot(vec v, vec w){
	return v.x*w.x+v.y*w.y+v.z*w.z;
	}
	public vec cross(vec other){
	return new vec(this.y*other.z-this.z*other.y,this.z*other.x-this.x*other.z,this.x*other.y-this.y*other.x);
	}

	public static vec cross(vec u, vec v){
	return new vec(u.y*v.z-u.z*v.y,u.z*v.x-u.x*v.z,u.x*v.y-u.y*v.x);
	}

	public double norm(){
	return Sqrt(x*x+y*y+z*z);
	}
	
	public static double norm(vec u){
	return Sqrt(u.x*u.x+u.y*u.y+u.z*u.z);
	}
	
	public override string ToString(){
	return $"{this.x} {this.y} {this.z}";
	}
	
	// Part C

	public bool approx(vec other){
	double tau= 1e-9; double eps = 1e-9;
	if(Abs(this.x-other.x) < tau && Abs(this.y-other.y)< tau && Abs(this.z-other.z)<tau)
	{
	return true;
	}
	if(Abs(this.x-other.x)/(Abs(this.x)+Abs(other.x))< eps && Abs(this.y-other.y)/(Abs(this.y)+Abs(other.y))< eps && Abs(this.z-other.z)/(Abs(this.z)+Abs(other.z)) <eps)
	{
	return true;
	}
	return false;
	}

	public static bool approx(vec u, vec v){
	return u.approx(v);
	}
}



