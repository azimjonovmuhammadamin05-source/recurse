// int a=int.Parse(Console.ReadLine());
// int fuct(int a)
// {
//     if(a<=1)
//     return 1;

//     else
//     {
//      return a*fuct(a-1);   
//     }
// }
// System.Console.WriteLine(fuct(a));



// T-2
// int a = int.Parse(Console.ReadLine());
// int feb(int a)
// {
//     if (a <= 2)
//     { return 1; }

//     return feb(a - 1) + feb(a - 2);
// }
// System.Console.WriteLine(feb(a));


// T-3
// int a = int.Parse(Console.ReadLine());
// int feb(int a)
// {
//     if (a <= 1)
//     { return 1; }

//     return a* feb(a - 2);
// }
// System.Console.WriteLine(feb(a));



// Home-t-1
// int a = int.Parse(Console.ReadLine());
// string pos(int a)
// {
//     if(a==1)
//     return "1";

//     else
//     {
//         return a+" "+pos(a-1);
//     }
// }
// System.Console.WriteLine(pos(a));

// 2
// int a = int.Parse(Console.ReadLine());
// string pos(int a)
// {
//     if (a == 1)
//         return "1";

//     else
//     {
//         return pos(a - 1) + " " + a;
//     }
// }
// System.Console.WriteLine(pos(a));

// Task3
// int a = int.Parse(Console.ReadLine());
// int pos(int a)
// {
//     if(a<=1)
//     return 1;

//     else
//     {
//         return a+pos(a-1);
//     }
// }
// System.Console.WriteLine(pos(a));


// Task4
// void dev(int a)
// {
//     if (a == 0) return;
//     dev(a / 10);
//     System.Console.Write(a % 10 + " ");
// }
// int a = int.Parse(Console.ReadLine());
// dev(a);


// Task5
// int check(int a)
// {
//     if (a % 10 == 0) return 0;
//     return 1 + check(a / 10);
// }
// int a = int.Parse(Console.ReadLine());
// System.Console.WriteLine(check(a));


// Task6
// void evn(int a, int b)
// {
//     if (a > b) return;
//     if (a % 2 == 0)
//         System.Console.Write(a + " ");
//     evn(a + 1, b);
// }
// void od(int a, int b)
// {
//     if (a > b) return;
//     if (a % 2 != 0)
//         System.Console.Write(a + " ");
//     od(a + 1, b);
// }
// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());

// System.Console.WriteLine($@"All even numbers from {a} to {b} are :");
// evn(a, b);
// System.Console.WriteLine();

// System.Console.WriteLine($@"All odd numbers from {a} to {b} are :");
// od(a, b);

