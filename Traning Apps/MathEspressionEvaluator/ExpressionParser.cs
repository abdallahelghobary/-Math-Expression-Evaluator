using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Math_Expresstion_Evaluator_AG.Traning_Apps.MathEspressionEvaluator
{
    public static class ExpressionParser
    {
        /*
         * 5 + 6
         * 5+6
         * 5+ 6
         * 5 +5
         * -5-6
         * 10--6
         * 5 - 4 
         * 10 mod 3
         * 10 % 3
         * 5 ^ 2
         * 5 pow 2
         * sin 90
         * cos               90
         */
        private const string MathSympols = "*/+^%";

        public static MathExpression Parse(string input)
        {
            input = input.Trim();
            var expr = new MathExpression();
            string Token = "";
            bool leftSideInitilized = false;
            for (int i = 0; i < input.Length; i++)
            {
                var currentchar = input[i];
                if (char.IsDigit(currentchar))
                {
                    Token += currentchar;
                    if (i == input.Length - 1 && leftSideInitilized)
                    {
                        expr.RightSideOperand = double.Parse(Token);
                        break;
                    }
                }
                else if (MathSympols.Contains(currentchar))
                {
                    if (!leftSideInitilized)
                    {
                        expr.LeftSideOperand = double.Parse(Token);
                        leftSideInitilized = true;

                    }
                    expr.Operation = ParseMathOperation(currentchar.ToString());
                    Token = "";
                }
                else if ((currentchar == '-' && i > 0))
                {
                    if (expr.Operation == MathOperation.none)
                    {
                        expr.Operation = MathOperation.Subtraction;
                        expr.LeftSideOperand = double.Parse(Token);
                        leftSideInitilized = true;
                        Token = "";
                    }
                    else
                        Token += currentchar;
                }
                else if (char.IsLetter(currentchar))
                {
                    Token += currentchar;
                    leftSideInitilized = true;
                }
                else if (currentchar == ' ')
                {
                    if (!leftSideInitilized)
                    {
                        expr.LeftSideOperand = double.Parse(Token);
                        leftSideInitilized = true;
                        Token = "";
                    }
                    else if (expr.Operation == MathOperation.none)
                    {
                        expr.Operation = ParseMathOperation(Token);
                        Token = "";

                    }
                }
                else
                {
                    Token += currentchar;
                }
            }

            return expr;
        }

        private static MathOperation ParseMathOperation(string Token)
        {
            switch (Token.ToLower())
            {
                case "+":
                    return MathOperation.Addition;
                case "*":
                    return MathOperation.Multiplication;
                case "/":
                    return MathOperation.Division;
                case "%":
                case "mod":
                    return MathOperation.Modulas;
                case "^":
                case "pow":
                    return MathOperation.Power;
                case "sin":
                    return MathOperation.Sin;
                case "cos":
                    return MathOperation.Cos;
                case "tan":
                    return MathOperation.Tan;
                default:
                    return MathOperation.none;



            }

        }
    }
}
