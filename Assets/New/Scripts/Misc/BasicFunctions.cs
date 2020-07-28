using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicFunctions {

    public static Vector3 moveSmooth(Vector3 current, Vector3 goal, float factor)
    {
        Vector3 translate = (goal - current) * Time.deltaTime;
        current += translate * factor;
        return current;
    }

    public static float moveSmooth(float current, float goal, float factor)
    {
        float translate = (goal - current) * Time.deltaTime;
        current += translate * factor;
        return current;
    }

    public static float moveEvenDist(float current, float goal, float speed)
    {
        speed *= Time.deltaTime;
        if(goal > current)
        {
            if (current + speed < goal) current += speed;
            else current = goal;
        } else 
        {
            if (current - speed > goal) current -= speed;
            else current = goal;
        }

        return current;
    }

    public static float moveEvenTime(float current, float start, float goal, float time)
    {
        float diff = start - goal;
        float speed = (diff / time)*Time.deltaTime;

        if (diff > 0)
        {
            if (current + speed < goal) current += speed;
            else current = goal;
            Debug.Log("+");
        }
        else
        {
            if (current - speed > goal) current -= speed;
            else current = goal;
            Debug.Log("-");
        }

        return current;
    }

    public static float clamp(float current, float min, float max)
    {
        if (current < min) return min;
        if (current > max) return max;
        return current;
    }

    public static bool isClamp(float current, float min, float max)
    {
        if (current < min) return false;
        if (current > max) return false;
        return true;
    }

    public static T[] addObj<T>(T[] list, T obj)
    {
        T[] temp = new T[list.Length + 1];
        for (int a = 0; a < list.Length; a++)
        {
            temp[a] = list[a];
        }
        temp[temp.Length - 1] = obj;
        return temp;
    }

    public static int[] intToArray(int num)
    {
        if (num == 0)
            return new int[1] { 0 };

        List<int> digits = new List<int>();

        for (; num != 0; num /= 10)
            digits.Add(num % 10);

        int[] array = digits.ToArray();
        System.Array.Reverse(array);

        return array;
    }


    public static T[] joinLists<T>(T[] aList, T[] bList)
    {
        T[] tempList = new T[aList.Length + bList.Length];
        for (int a = 0; a < aList.Length; a++)
        {
            tempList[a] = aList[a];
        }

        for (int b = aList.Length; b < aList.Length + bList.Length; b++)
        {
            tempList[b] = bList[b];
        }
        return tempList;
    }

    public static bool contains(GameObject[] list, GameObject testObj)
    {
        for (int a = 0; a < list.Length; a++)
        {
            if (list[a] == testObj) return true;
        }
        return false;
    }
}
