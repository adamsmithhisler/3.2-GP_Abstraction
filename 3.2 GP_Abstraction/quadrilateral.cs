
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Quadrilateral is an abstract class derived from Shape.
 * It adds two dimensions and provides a concrete Area()
 * method while leaving AreaFormula() abstract.
 *******************************************************************/

public abstract class Quadrilateral : Shape
{
    public double Length1 { get; set; }
    public double Length2 { get; set; }

    protected Quadrilateral(
        string fillColor,
        string lineColor,
        double length1,
        double length2)
        : base(fillColor, lineColor)
    {
        Length1 = length1;
        Length2 = length2;
    }

    public override double Area()
    {
        return Length1 * Length2;
    }
}
