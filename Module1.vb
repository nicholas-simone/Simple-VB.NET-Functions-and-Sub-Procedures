Option Explicit On
Option Strict On
Module Calc
    Sub Main()
        'Declarations
        Dim Num1, Num2, Product As Integer
        Num1 = CInt(InputBox$("Enter the first number: "))
        Num2 = CInt(InputBox$("Enter the second number: "))

        'Call the Function
        Product = ComputeProduct(Num1, Num2)

        'Call the Sub Procedure
        DisplayValues(Num1, Num2, Product)

        Console.WriteLine("Press any key to exit.")
        Console.ReadKey()

    End Sub
    'create a Function
    Function ComputeProduct(ByVal num1 As Integer, ByVal num2 As Integer) As Integer
        Dim sum As Integer

        'complete the sum statement
        sum = num1 + num2
        Return sum
    End Function
    ' create a sub procedure
    Sub DisplayValues(ByVal Num1 As Integer, ByVal Num2 As Integer, ByVal Product As Integer)

        'complete this statement, replacing the * (asterisk) with valid variables
        Console.WriteLine("Number 1: " & Num1 & " Number 2: " & Num2 & " Product: " & Product)
    End Sub


End Module