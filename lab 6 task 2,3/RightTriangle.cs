using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

internal class RightTriangle
{
    private readonly double _a;
    private readonly double _b;
    public RightTriangle()
    {
        _a = 1;
        _b = 1;
    }
    public RightTriangle(double a, double b)
    {
        if (a <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(a), "Значение должно быть > 0");
        }
        if (b <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(b), "Значение должно быть > 0");
        }
        _a = a;
        _b = b;
    }
    public RightTriangle(RightTriangle triangle)
    {
        _a = triangle._a;
        _b = triangle._b;
    }
    public double A
    {
        get
        {
            return _a;
        }
    }
    public double B
    {
        get
        {
            return _b;
        }
    }

    public double GetArea()
    {
        return _a * _b / 2;
    }

    public static RightTriangle operator ++(RightTriangle triangle)
    {
        return new RightTriangle(Math.Clamp(triangle._a * 2, double.MinValue, double.MaxValue),
            Math.Clamp(triangle._b * 2, double.MinValue, double.MaxValue));
    }

    public static RightTriangle operator --(RightTriangle triangle)
    {
        return new RightTriangle(Math.Clamp(triangle._a / 2, double.MinValue, double.MaxValue),
            Math.Clamp(triangle._b / 2, double.MinValue, double.MaxValue));
    }

    public static bool operator >=(RightTriangle triangle1, RightTriangle triangle2)
    {
        return triangle1.GetArea() >= triangle2.GetArea();
    }

    public static bool operator <=(RightTriangle triangle1, RightTriangle triangle2)
    {
        return triangle1.GetArea() <= triangle2.GetArea();
    }

    public static explicit operator double(RightTriangle triangle)
    {
        if (triangle.GetArea() > 0)
        {
            return triangle.GetArea();
        }
        else
        {
            return -1;
        }
    }

    public static implicit operator bool(RightTriangle triangle)
    {
        return triangle._a > 0 && triangle._b > 0;
    }

    public override string ToString()
    {
        return "Катет a = " + _a + ", Катет b = " + _b;
    }
}
