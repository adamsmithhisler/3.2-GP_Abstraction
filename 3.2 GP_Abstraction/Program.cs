
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Abstraction
 *
 * Main application demonstrating abstract classes,
 * inheritance, polymorphism, and area calculations.
 *******************************************************************/

using System;
using System.Collections.Generic;

public class AbstractionExample
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "\nAdam Smithhisler - Week 3 Guided Practice: Abstraction\n");

        // Create concrete shapes using their constructors.
        Square square = new Square(
            "Blue", "Black", 4);

        Rectangle rectangle = new Rectangle(
            "Green", "Black", 5, 8);

        Rhombus rhombus = new Rhombus(
            "Red", "White", 10, 6);

        Circle circle = new Circle(
            "Yellow", "Black", 3);

        // Store all four shapes using the abstract Shape type.
        List<Shape> shapes = new List<Shape>();

        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(rhombus);
        shapes.Add(circle);

        Console.WriteLine("Shapes in the Shape List:\n");

        foreach (Shape shape in shapes)
        {
            PrintShapeInformation(shape);
        }
    }

    // Accepts any concrete object derived from Shape.
    private static void PrintShapeInformation(Shape shape)
    {
        Console.WriteLine(shape.ToString());
    }
}
