using System;
     
public class Program
{
 public static void Main()
 {
  Console.WriteLine("Enter Passed or Failed.");
  Console.ReadLine();
  string result = checkString("passed");
  Console.WriteLine(result);
 }
     public static string checkString(string passed)
  {
  string a = "passed";
  string b = "failed";
  if (a == "passed")
  {
  Console.WriteLine("encrypted");
  return a;
  }
