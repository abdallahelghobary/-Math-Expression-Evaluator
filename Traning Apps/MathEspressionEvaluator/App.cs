using Simple_Math_Expresstion_Evaluator_AG.Traning_Apps.MathEspressionEvaluator;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Math_Expresstion_Evaluator_AG
{
    public static class App
    {
        /* [ Simple Math Expression Evaluator ]
         * Ask The User To Enter Math Expression 
         * Evauate The Expression & Print The result 
         *  
         *  7+10
         *  7    + 10
         *  7+  10
         *  7
         *  10-7
         *  -7-10
         *  7--10
         *  -7-   -10
         *  10 mod 3
         *  10%3
         *  10/3
         *  5^2
         *  cos 90
         *  5 pow 2 
         *  sin        90 
         */

        public static void Run(string[] args)
        {
            while (true)
            {
                Console.Write(" Please Enter Math Expression : ");
                var input = Console.ReadLine();


                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Please enter a valid math expression.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                var expr = ExpressionParser.Parse(input);
                 if (string.IsNullOrWhiteSpace(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Please enter a valid math expression.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                
                Console.WriteLine($"Left Side = {expr.LeftSideOperand} , Operation = {expr.Operation} , Right Side = {expr.RightSideOperand}");
                Console.WriteLine($"{input} = {EvaluateExpression(expr)}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("---------------------------------------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.White;

          
            }

        }

        private static object EvaluateExpression(MathExpression expr)
        {
            if (expr.Operation == MathOperation.Addition)
            {
                return expr.LeftSideOperand + expr.RightSideOperand;
            }

            if (expr.Operation == MathOperation.Subtraction)
            {
                return expr.LeftSideOperand - expr.RightSideOperand;
            }

            if (expr.Operation == MathOperation.Multiplication)
            {
                return expr.LeftSideOperand * expr.RightSideOperand;
            }

            if (expr.Operation == MathOperation.Division)
            {
                return expr.LeftSideOperand / expr.RightSideOperand;
            }

            if (expr.Operation == MathOperation.Modulas)
            {
                return expr.LeftSideOperand % expr.RightSideOperand;
            }

            //if (expr.Operation == MathOperation.Power)
            //    return expr.LeftSideOperand ^ expr.RightSideOperand;

            if (expr.Operation == MathOperation.Power)
                return Math.Pow(expr.LeftSideOperand , expr.RightSideOperand);

            if (expr.Operation == MathOperation.Sin)
                return Math.Sin(expr.RightSideOperand * (Math.PI / 180));

            ///
            //if (expr.Operation == MathOperation.Tan)
            //    return Math.Tan(expr.RightSideOperand * (Math.PI / 180));

            if (expr.Operation == MathOperation.Tan)
            {
                double radians = expr.RightSideOperand * (Math.PI / 180);  
                                                                           
                if (Math.Abs(radians - Math.PI / 2) < 1e-10 || Math.Abs(radians - 3 * Math.PI / 2) < 1e-10)
                    return double.PositiveInfinity;  
                return Math.Tan(radians);  
            }
            if (expr.Operation == MathOperation.Cos)
                return  Math.Cos(expr.RightSideOperand * (Math.PI / 180));

            return 0;
        }
    }

    }
