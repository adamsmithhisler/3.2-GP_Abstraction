
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Shape is the abstract base class for all shapes.
 * It stores fill and line colors, defines abstract methods,
 * and provides formatted output through ToString().
 *******************************************************************/

using System;

public abstract class Shape
{
    public string FillColor { get; set; }
    public string LineColor { get; set; }

    protected Shape(string fillColor, string lineColor)
    {
        FillColor = fillColor;
        LineColor = lineColor;
    }

    // Derived concrete classes must implement these methods.
    public abstract string AreaFormula();
    public abstract double Area();

    public override string ToString()
    {
        return string.Format(
            "Shape Type: {0}\n" +
            "Fill Color: {1}\n" +
            "Line Color: {2}\n" +
            "Area Formula: {3}\n" +
            "Calculated Area: {4:F2}\n",
            GetType().Name,
            FillColor,
            LineColor,
            AreaFormula(),
            Area());
    }
}
