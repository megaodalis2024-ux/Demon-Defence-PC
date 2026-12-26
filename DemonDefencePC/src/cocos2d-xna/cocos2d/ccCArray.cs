using System;

namespace cocos2d;

public class ccCArray
{
	public int num;

	public int max;

	public int[] arr;

	public static ccCArray ccCArrayNew(int capacity)
	{
		if (capacity == 0)
		{
			capacity = 1;
		}
		ccCArray ccCArray2 = new ccCArray();
		ccCArray2.num = 0;
		ccCArray2.arr = new int[capacity];
		ccCArray2.max = capacity;
		return ccCArray2;
	}

	public static void ccCArrayInsertValueAtIndex(ccCArray arr, int value, int index)
	{
		int num = arr.num - index;
		if (arr.num + 1 == arr.max)
		{
			ccCArrayDoubleCapacity(arr);
		}
		if (num > 0)
		{
			for (int num2 = arr.arr.Length - 1; num2 > index; num2--)
			{
				arr.arr[num2] = arr.arr[num2 - 1];
			}
		}
		arr.num++;
		arr.arr[index] = value;
	}

	public static void ccCArrayDoubleCapacity(ccCArray arr)
	{
		arr.max *= 2;
		int[] destinationArray = new int[arr.max];
		Array.Copy(arr.arr, destinationArray, arr.arr.Length);
		arr.arr = destinationArray;
	}

	public static void ccCArrayRemoveValueAtIndex(ccCArray arr, int index)
	{
		int num = --arr.num;
		while (index < num)
		{
			arr.arr[index] = arr.arr[index + 1];
			index++;
		}
	}
}
