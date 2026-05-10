namespace DSA_usingCSharp.Arrays
{
    internal class ReverseArray
    {
        public void Solve()
        {
            int[] arr = { 1, 2, 3, 4, 5 };

            int fp = 0;
            int sp = arr.Length-1;

            while(fp < sp)
            {
                int temp = arr[fp];
                arr[fp] = arr[sp];
                arr[sp] = temp;
                fp++;
                sp--;
            }

            foreach(int x in arr)
            {
                Console.Write(x + " ");
            }
        }
    }
}
