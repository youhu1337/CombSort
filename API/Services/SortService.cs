namespace CombSort.API.Services;

public static class SortService
{
    public static int[] CombSort(int[] arr)
    {
        int gap = arr.Length;
        bool swapped = true;

        while (gap > 1 || swapped)
        {
            gap = GetNextGap(gap);
            swapped = false;

            for (int i = 0; i + gap < arr.Length; i++)
            {
                if (arr[i] > arr[i + gap])
                {
                    (arr[i], arr[i + gap]) = (arr[i + gap], arr[i]);
                    swapped = true;
                }
            }
        }

        return arr;
    }

    private static int GetNextGap(int gap)
    {
        gap = (gap * 10) / 13;
        return gap < 1 ? 1 : gap;
    }
}