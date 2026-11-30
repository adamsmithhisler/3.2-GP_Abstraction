
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Rectangle inherits from Quadrilateral.
 * It uses the inherited Area() method and implements
 * AreaFormula() for the rectangle calculation.
 *******************************************************************/

public class Rectangle : Quadrilateral
{
    public Rectangle(
        string fillColor,
        string lineColor,
        double length,
        double width)
        : base(
            fillColor,
            lineColor,
            length,
            width)
    {
    }

    public override string AreaFormula()
    {
        return "Length x Width";
    }
}
