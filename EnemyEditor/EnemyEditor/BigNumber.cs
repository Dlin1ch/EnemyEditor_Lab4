using System;
using System.Text;
using System.Text.Json.Serialization; // ОБЯЗАТЕЛЬНО для JSON

namespace Clicker
{
    public class BigNumber
    {
        // Основание системы счисления — 1000
        private const int Base = 1000;

        // Массив блоков (разрядов). Младший разряд — в конце массива
        [JsonInclude] // Разрешаем сохранять в JSON
        private int[] number;

        // ПУСТОЙ КОНСТРУКТОР (ОБЯЗАТЕЛЕН для загрузки из JSON!)
        public BigNumber()
        {
            number = new int[] { 0 };
        }

        // Конструктор — принимает строку с числом
        public BigNumber(string numberStr)
        {
            numberStr = numberStr.Trim();
            int blockCount = (numberStr.Length + 2) / 3;
            number = new int[blockCount];
            int strIndex = numberStr.Length;
            int blockIndex = 0;

            while (strIndex > 0)
            {
                int take = Math.Min(3, strIndex);
                string blockStr = numberStr.Substring(strIndex - take, take);
                number[blockIndex] = int.Parse(blockStr);
                strIndex -= take;
                blockIndex++;
            }
        }

        // Конструктор — принимает массив блоков
        public BigNumber(int[] blocks)
        {
            number = blocks;
        }

        // Убирает ведущие нули из массива
        private int[] TrimLeadingZeros(int[] arr)
        {
            int lastNonZero = arr.Length - 1;
            while (lastNonZero > 0 && arr[lastNonZero] == 0)
            {
                lastNonZero--;
            }

            if (lastNonZero == 0 && arr[0] == 0)
            {
                return new int[] { 0 };
            }

            int[] result = new int[lastNonZero + 1];
            Array.Copy(arr, result, lastNonZero + 1);
            return result;
        }

        // Сравнение двух чисел
        public int CompareTo(BigNumber other)
        {
            if (this.number.Length > other.number.Length) return 1;
            if (this.number.Length < other.number.Length) return -1;

            for (int i = this.number.Length - 1; i >= 0; i--)
            {
                if (this.number[i] > other.number[i]) return 1;
                if (this.number[i] < other.number[i]) return -1;
            }
            return 0;
        }

        // Приватный метод сложения
        private BigNumber Add(BigNumber other)
        {
            int maxLength = Math.Max(this.number.Length, other.number.Length);
            int[] result = new int[maxLength + 1];
            int carry = 0;

            for (int i = 0; i < maxLength; i++)
            {
                int a = (i < this.number.Length) ? this.number[i] : 0;
                int b = (i < other.number.Length) ? other.number[i] : 0;
                int sum = a + b + carry;
                result[i] = sum % Base;
                carry = sum / Base;
            }

            if (carry > 0) result[maxLength] = carry;
            result = TrimLeadingZeros(result);
            return new BigNumber(result);
        }

        // Приватный метод вычитания
        private BigNumber Subtract(BigNumber other)
        {
            int maxLength = this.number.Length;
            int[] result = new int[maxLength];
            int borrow = 0;

            for (int i = 0; i < maxLength; i++)
            {
                int a = this.number[i];
                int b = (i < other.number.Length) ? other.number[i] : 0;
                int diff = a - b - borrow;

                if (diff < 0)
                {
                    diff += Base;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }
                result[i] = diff;
            }

            result = TrimLeadingZeros(result);
            return new BigNumber(result);
        }

        // Приватный метод умножения на double
        private BigNumber Multiply(double multiplier)
        {
            int[] result = new int[this.number.Length + 1];
            double carry = 0;

            for (int i = 0; i < this.number.Length; i++)
            {
                double product = this.number[i] * multiplier + carry;
                result[i] = (int)(product % Base);
                carry = Math.Floor(product / Base);
            }

            int extraIndex = this.number.Length;
            while (carry > 0)
            {
                if (extraIndex >= result.Length)
                    Array.Resize(ref result, result.Length + 1);
                result[extraIndex] = (int)(carry % Base);
                carry = Math.Floor(carry / Base);
                extraIndex++;
            }

            result = TrimLeadingZeros(result);
            return new BigNumber(result);
        }

        // Приватный метод деления на double
        private BigNumber Divide(double divisor)
        {
            if (divisor == 0) throw new DivideByZeroException("Деление на ноль");

            int[] result = new int[this.number.Length];
            double remainder = 0;

            for (int i = this.number.Length - 1; i >= 0; i--)
            {
                double current = remainder * Base + this.number[i];
                result[i] = (int)(current / divisor);
                remainder = current % divisor;
            }

            result = TrimLeadingZeros(result);
            return new BigNumber(result);
        }

        // Переопределяем ToString()
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (i == number.Length - 1)
                    sb.Append(number[i].ToString());
                else
                    sb.Append(number[i].ToString("D3"));
            }
            return sb.ToString();
        }

        // Переопределение оператора +
        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);

        // Переопределение оператора -
        public static BigNumber operator -(BigNumber a, BigNumber b)
        {
            if (a.CompareTo(b) < 0) throw new InvalidOperationException("Результат вычитания отрицательный");
            return a.Subtract(b);
        }

        // Переопределение оператора >
        public static bool operator >(BigNumber a, BigNumber b) => a.CompareTo(b) > 0;

        // Переопределение оператора <
        public static bool operator <(BigNumber a, BigNumber b) => a.CompareTo(b) < 0;

        // Переопределение оператора *
        public static BigNumber operator *(BigNumber a, double b) => a.Multiply(b);
        public static BigNumber operator *(double a, BigNumber b) => b.Multiply(a);

        // Переопределение оператора /
        public static BigNumber operator /(BigNumber a, double b) => a.Divide(b);

        // Создаёт копию числа
        public BigNumber Clone()
        {
            int[] copy = new int[this.number.Length];
            Array.Copy(this.number, copy, this.number.Length);
            return new BigNumber(copy);
        }
    }
}