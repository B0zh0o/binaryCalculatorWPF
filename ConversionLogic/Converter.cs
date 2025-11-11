using System.Windows;
using System.Collections.Generic;
using System;

namespace ConversionLogicLibrary

{
    public class Converter
    {
        public static bool IsBinary(string input)
        {
            if (String.IsNullOrEmpty(input))
            {
                MessageBox.Show("The input can't be empty.");
                return false;
            }

            foreach (byte digit in input)
            {
                if (digit != '1' && digit != '0')
                {
                    if (HasOtherThanNumbers(input))
                    {
                        
                        MessageBox.Show("You can't have other than positive whole numbers in your input.");
                        return false;
                    }
                    else
                    {
                        MessageBox.Show("This number is not in the binary system.");
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool IsDecimal(string input)
        {
            if (String.IsNullOrEmpty(input))
            {
                Console.WriteLine("The input can't be empty.");
                return false;
            }

            if (HasOtherThanNumbers(input))
            {
                Console.WriteLine("You can't have other than positive whole numbers in your input.");
                return false;
            }
            return true;
        }

        public static bool HasOtherThanNumbers(string input)
        {
            for (byte i = 0; i < input.Length; i++)
            {
                if (((int)input[i] < 48 || (int)input[i] > 57))
                {
                    return true;
                }
            }
            return false;
        }

        public static uint BinaryToDecimal(string input)
        {
            uint sum = 0;

            if (IsBinary(input))
            {

                sum = Convert.ToUInt32(Convert.ToInt32(input, 2));
                //for (int i = 0; i < input.Length; i++)
                //{
                //    sum += Convert.ToUInt32(input[i].ToString()) * Convert.ToUInt32(Math.Pow(2, input.Length - i - 1));
                //}
            }

            return sum;
        }

        public static ulong DecimalToBinary(string input)
        {
            string binaryString = "";
            Stack<byte> binaryDigits = new Stack<byte>();
            uint currentValue = UInt32.Parse(input);

            if (currentValue == 0) return 0;

            while (currentValue > 0)
            {
                binaryDigits.Push(Convert.ToByte(currentValue % 2));
                currentValue /= 2;
            }

            while (binaryDigits.Count > 0)
            {
                binaryString += binaryDigits.Pop().ToString();
            }

            return Convert.ToUInt64(binaryString);
        }
    }
}
