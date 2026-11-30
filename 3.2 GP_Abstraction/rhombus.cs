
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Rhombus inherits from Quadrilateral.
 * Length1 and Length2 represent diagonal measurements.
 * This class overrides both AreaFormula() and Area().
 *******************************************************************/

public class Rhombus : Quadrilateral
{
    public Rhombus(
        string fillColor,
        string lineColor,
        double diagonal1,
        double diagonal2)
        : base(
            fillColor,
            lineColor,
            diagonal1,
            diagonal2)
    {
    }

    public override string AreaFormula()
    {
        return "(Diagonal 1 x Diagonal 2) / 2";
    }

    public override double Area()
    {
        return (Length1 * Length2) / 2;
    }
}
