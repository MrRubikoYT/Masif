int[] Arr = [-4, -3, -2, -1, 0, 1, 2, 3, 4, 5];
int max = Arr[0];
int min = Arr[10];
for (int i = 0; i < 10; i++)
{
    if (max < Arr[i])
    {
        max = Arr[i];
    }
}