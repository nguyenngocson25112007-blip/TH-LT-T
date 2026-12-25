///BÀI 3
using System;

class Stack
{
    // 1. Các thuộc tính
    private int top;
    private int[] s;

    // 2. Hàm tạo không tham số (mặc định 20 phần tử, rỗng)
    public Stack()
    {
        s = new int[20];
        top = -1;
    }

    // 3. Hàm tạo có 1 tham số (số phần tử truyền vào là n, rỗng)
    public Stack(int n)
    {
        s = new int[n];
        top = -1;
    }

    public bool isEmpty()
    {
        return top == -1;
    }

    public bool isFull()
    {
        return top == s.Length - 1;
    }
    public void push(int x)
    {
        if (isFull())
        {
            Console.WriteLine("Stack da day, khong the them!");
        }
        else
        {
            top++;
            s[top] = x;
        }
    }

    public int pop()
    {
        if (isEmpty())
        {
            Console.WriteLine("Stack dang rong, khong co phan tu de lay!");
            return -1;
        }
        else
        {
            int x = s[top];
            top--;
            return x;
        }
    }
}
