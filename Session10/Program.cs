using System.Collections;

namespace Session10
{
    internal class Program
    {

        public static void OptimizedBubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }
        public static void Reverse(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evenNumbers = new List<int>();
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    evenNumbers.Add(number);
                }
            }
            return evenNumbers;
        }
        public static int FirstUnrepeatedCharacter(string str)
        {
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in str)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++;
                }
                else
                {
                    charCount[c] = 1;
                }
            }
            for (int i = 0; i < str.Length; i++)
            {
                if (charCount[str[i]] == 1)
                {
                    return i;
                }
            }
            return -1;
        }

        static void Main(string[] args)
        {
            //1-
            //نضيف متغير swapped
            //لو محصلش اي swap في دورة كاملة
            //نوقف الخوارزمية لأن المصفوفة بقت مترتبة

            //int[] numbers = { 5, 3, 8, 4, 2 };
            //OptimizedBubbleSort(numbers);
            //foreach (int num in numbers)
            //{
            //    Console.WriteLine(num);
            //}


            //2-
            //Range<int> intRange = new Range<int>(10, 20);
            //Console.WriteLine(intRange.IsInRange(15));
            //Console.WriteLine(intRange.Length());

            //3-
            //ArrayList number = new ArrayList() { 1, 2, 3, 4, 5 };
            //Reverse(number);
            //foreach (var item in number)
            //{
            //    Console.WriteLine(item);
            //}

            //4-
            //List<int> numbers = new List<int>() {1,2,3,4,5,6,7,8,9,10};
            //var result = GetEvenNumbers(numbers);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //5-
            //FixedSizeList<string> stringList = new FixedSizeList<string>(3);
            //stringList.Add("Hello");
            //stringList.Add("World");
            //stringList.Add("my friend");
            //stringList.Add("good bye");
            //Console.WriteLine(stringList.Get(4));

            //6-
            //string word = "yahia hany";
            //int index = FirstUnrepeatedCharacter(word);
            //if (index != -1)
            //{
            //    Console.WriteLine("First non-repeated character index: " + index);
            //    Console.WriteLine("Character: " + word[index]);
            //}
            //else
            //{
            //    Console.WriteLine("No unique character found");
            //}

        }
    }
}

