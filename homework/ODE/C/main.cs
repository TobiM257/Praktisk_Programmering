using static System.Console;
using static System.Math;
using System;

class main{
	public static void Main(){
	double b=0.25,c=5.0;
	Func<double,vector,vector> f=delegate(double x, vector y){
	double rx1= y[0], ry1=y[1];
	double rx2= y[2], ry2=y[3];
	double rx3=y[4], ry3=y[5];


	double vx1=y[6],vy1=y[7];
	double vx2=y[8],vy2=y[9];
	double vx3=y[10],vy3=y[11];

	vector r1= new vector(rx1,ry1);
	vector r2= new vector(rx2,ry2);
	vector r3= new vector(rx3,ry3);

	vector v1= new vector(vx1,vy1);
	vector v2= new vector(vx2,vy2);
	vector v3= new vector(vx3,vy3);

	vector dv1dt=-(r1-r2)/Pow((r1-r2).norm(),3)-(r1-r3)/Pow((r1-r3).norm(),3);
	vector dv2dt=-(r2-r1)/Pow((r2-r1).norm(),3)-(r2-r3)/Pow((r2-r3).norm(),3);
	vector dv3dt=-(r3-r1)/Pow((r3-r1).norm(),3)-(r3-r2)/Pow((r3-r2).norm(),3);

	double[] ode= new double[12]{v1[0],v1[1],v2[0],v2[1],v3[0],v3[1],dv1dt[0],dv1dt[1],dv2dt[0],dv2dt[1],dv3dt[0],dv3dt[1]};
	return new vector(ode);
	};//Delegate
	double rx10=0.9700436,ry10=-0.24308753;
	double rx20=-rx10, ry20=-ry10;
	double rx30=0, ry30=0;

	double vx10=0.466203685, vy10= 0.43236573;
	double vx20= vx10, vy20=vy10;
	double vx30=-2*vx10,vy30=-2*vy10;

	double[] starting=new double [12]{rx10,ry10,rx20,ry20,rx30,ry30,vx10,vy10,vx20,vy20,vx30,vy30};
	vector y0= new vector(starting);

	double start=0,end=10;
	genlist<double> xs= new genlist<double>();
	genlist<vector> ys= new genlist<vector>();
	ode45.driver(f,start,y0,end,xs,ys);

	for(int i=0;i<xs.size;i++){
		Error.Write($"{xs.data[i]} ");
	for(int j=0;j<ys.data[0].size;j++){
		Error.Write($"{ys.data[i][j]} ");
	}//for
	Error.Write($"\n");
	}//for
	Write($"\n");
	Write($"The solution on the three bodies problem can be seeing in figur TBP.png \n");
	}//Main

}// class
