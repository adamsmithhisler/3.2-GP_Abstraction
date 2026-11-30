
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Circle inherits directly from Shape.
 * Uses a private radius field to calculate the area.
 * Implements the abstract methods from Shape.
 *******************************************************************/

using System;

public class Circle : Shape
{
    private double m_radius;

    public Circle(
        string fillColor,
        string lineColor,
        double radius)
        : base(fillColor, lineColor)
    {
        m_radius = radius;
    }

    public override string AreaFormula()
    {
        return "PI x Radius x Radius";
    }

    public override double Area()
    {
        return Math.PI * m_radius * m_radius;
    }
}
