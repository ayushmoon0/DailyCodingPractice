Imports AccessDemo1

Public Class TestCS : Inherits Program
    Shared Sub Main()
        ' Creating instance of the derived class
        Dim obj As New TestCS()
        obj.Test3_Protected()
        obj.Test4_ProtecedInternal()
        obj.Test5_Public()
        Console.ReadLine()
    End Sub
End Class
