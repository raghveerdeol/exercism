public static class Triangle
{
    public static bool IsScalene(double side1, double side2, double side3)
    {
        if (!IsTriangle(side1, side2, side3)) return false;
        return side1 != side2 && side2 != side3 && side1 != side3;
    }

    public static bool IsIsosceles(double side1, double side2, double side3) 
    {
        if (!IsTriangle(side1, side2, side3)) return false;
        int equalSides = 0;
        equalSides = side1 == side2 ? equalSides + 1 : equalSides;
        equalSides = side1 == side3 ? equalSides + 1 : equalSides;
        equalSides = side2 == side3 ? equalSides + 1 : equalSides;
        return equalSides >= 1 ? true : false;
    }

    public static bool IsEquilateral(double side1, double side2, double side3) 
    {
        if (!IsTriangle(side1, side2, side3)) return false;
        return side1 == side2 && side2 == side3;
    }

    private static bool IsTriangle(double side1, double side2, double side3)
    {
        return (side1 + side2 >= side3) && (side2 + side3 >= side1) && (side3 + side1 >= side2) && (side1 != 0 && side2 != 0 && side3 != 0);
    }
}