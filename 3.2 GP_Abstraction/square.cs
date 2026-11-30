
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Square inherits from Quadrilateral.
 * Both dimensions are equal, and AreaFormula() provides
 * the formula for calculating the area of a square.
 *******************************************************************/

public class Square : Quadrilateral
{
    public Square(
        string fillColor,
        string lineColor,
        double sideLength)
        : base(
            fillColor,
            lineColor,
            sideLength,
            sideLength)
    {
    }

    public override string AreaFormula()
    {
        return "Side x Side";
    }
}
