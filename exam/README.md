# Examination project 18 - Adaptive integration of complex-valued function

__Author:__
Tobias Møller

__Student number:__
201806118 18%23=18

__AU-mail:__
201806118@post.au.dk

### Project description:
The purpose of this examination project was to implement an adaptive integration, which also works for complex functions.
I used our quadrature homework as a starting point for the project. I realised that many of the doubles needed to be changed to complex.
I used the libraries used in the exercise complex: cmath.cs and complex.cs. I needed to split the method up in two compared to the homework.
The reason was that NaN is a double and our method gives a complex. One could probably work around this by comparing to real and imaginary part and see if they are NaN.
Here I just make the adapter a method for itself to avoid this problem of NaN.

The routine works fine for complex function. In the text files you will see some relative simple integration to showcase that it works. After that I used a book from the course: Analyctical tools provided by Nikolaj Zinner and Alberto Imparato to provide a more interesting integral, where one can use complex function theory to solve the integral.
I implemented the Clenshaw-Curtis variable transformation to see if it worked for complex function and it worked. I calculated the bessel function up to the 4th order.
The integral for the bessel functions was founded in the book: Mathematical methods for physicists by Arfken, Weber, and Harris. This integral is complex and showcase that the implmentation works

#### Self-evaluation:
Overall, implementation was a sucess. The method can calculate both real and complex integrals in a straight line between 2 points.
The Clenshaw-Curtis variable transformation was also implemented even though it was not a part of the description. I think the project was done to satisfactory. 
