using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
namespace ArrayListexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //NORMAL STRING DATATYPE IT WILL STORE ONLY ONE VALUE AT A TIME.
            //(one datype variable store one value at a time of particular datatype value)
            string collegeName = "JNTU";
            //Multiple values I want to store at a time of same type(based on your datatype we need to store same type of data)
            //by using arrays concept in one datatype multiple values we can store at a time.normal variable can store one value at a atime.
            string[] ar = { "a", "b", "c", "d", "e" };//string[] it will store stringtype of data only;string[] stores multple values
            int[] arint = {1,2,3,4,5,6,7,8,9};//int[] it will store int type data of multiple values only.
                                      //another datatype values we can't store,if you try to store it will throw compiletime time error
            Console.WriteLine("===========normal array data processing by using for and foreach loop starts here================");
            Console.WriteLine("============for loop execution starts here=====================");
            //NormalArrays conatins Length property to find the Length of data
            for(int i=0; i<arint.Length;i++)
            {
                Console.WriteLine(arint[i]);//you can print the values one by one here.
            }
            Console.WriteLine("===============for loop execution ends here=======================");
            Console.WriteLine("===============foreach loop execution starts here==================");
            foreach(var variableName in arint)
            {  Console.WriteLine(variableName); //you can print the values one by one here.
            }
            Console.WriteLine("===============foreach loop execution ends here========================");
            Console.WriteLine("==============normal array data processing by using for and foreach loop ends here");

            //*************I want to store multiple values of different dataype values for that purpose we can go for arraylist concept.
            //ArrayList stores any datatype values.there is  no size limit for ArrayList.it can store any type of data.size is dynamic(increased size based values you are added)
            //*******Any type of data type values we can store in arraylist***********
            //It is comming from system.collections predefined namespace
            //ArrayList is predefined class.if you want to perform any actions inside of arraylist methods.we need to create object for that arraylist class.
            //Syntax:Classname objectname/instancename/refrencevariablename=new classname();           
            ArrayList arObj1 = new ArrayList();
            arObj1.Add(10);//here i am storing int value
            arObj1.Add(20);
            arObj1.Add("Sachin Tendulkar");//here i am storing the string value
            arObj1.Add("true");//here iam storing the bool value
            arObj1.Add(10.0);//here iam storing decimal value
            arObj1.Add(10.2f);//here iam storing the folat value
                              //**** Add() method is used to add the items to arraylist.
                              //arObj.//here check all the methods and properties of arraylist
            arObj1.Remove(20);//This method is used to remove particular item in array list it removes item by default either start or last values
            arObj1.Insert(1, 99); //This method is used to insert the item in arraylist at particular index insert(index, value)
            arObj1.RemoveAt(2);//This method is used to remove the particular item in arraylist at particular index
            arObj1.Reverse();//Reverse() method is used to reverse the items in reverse order
            //arObj1.Sort();//This method is used to sort the items in array list(all elements in arraylist must be same datatype
                          //then only we can sort the data.other wise it will throw error)
           arObj1.Clear();//This method is used to clear/Remove the  all the values in array.

            ArrayList arObj= new ArrayList();
            arObj.Add(10);//here i am storing int value
            arObj.Add(20);//Add() method is used to add the items to arraylist.
            arObj.Add("Sachin Tendulkar");//here i am storing string value
            arObj.Add("TRUE");//here i am using bool value
            arObj.Add(10.0);//here i am using decimal value
            arObj.Add(10.2f);//here i am using float value
                             //****To print the data of any array or arraylist or any List we have teo options mainly(1.For loop,2.Foreach loop)
            /*
             foreach syntax:   //by using loops we can print the data of collections and arrays
               foreach(datatype variableName in collection/array)
               {
                 Console.WriteLine(variableName);//by using you can print the data or do something
                }  
             */
            //Console.WriteLine(writewhatdatayou want print here);//It is used to print the data.
            Console.WriteLine("===========Collections Data Processing By using For and Foreach loop starts here=========");
            Console.WriteLine("===========Foreach Loop Execution Start Here=============");
            foreach(var variableName in arObj)
            {
                Console.WriteLine(variableName);//you can print the values one by one here.
            }
            Console.WriteLine("===========Foreach Loop Execution Ends Here=============");

            Console.WriteLine("===========For Loop Execution Start Here=============");
            //ArrayList conatins count property to find the count of data
            for (int i = 0; i < arObj.Count; i++)
            {
                Console.WriteLine(arObj[i]);//you can print the values one by one here or use as per requirment.
            }
            Console.WriteLine("===========For Loop Execution Ends Here=============");
            Console.WriteLine("===========Normal Array Data Processing By using For and Foreach loop Ends here=========");


            Console.ReadLine();

        }
    }
}
/* output:
===========normal array data processing by using for and foreach loop starts here================
============for loop execution starts here=====================
1
2
3
4
5
6
7
8
9
===============for loop execution ends here=======================
===============foreach loop execution starts here==================
1
2
3
4
5
6
7
8
9
===============foreach loop execution ends here========================
==============normal array data processing by using for and foreach loop ends here
===========Collections Data Processing By using For and Foreach loop starts here=========
===========Foreach Loop Execution Start Here=============
10
20
Sachin Tendulkar
TRUE
10
10.2
===========Foreach Loop Execution Ends Here=============
===========For Loop Execution Start Here=============
10
20
Sachin Tendulkar
TRUE
10
10.2
===========For Loop Execution Ends Here=============
===========Normal Array Data Processing By using For and Foreach loop Ends here=========
*/