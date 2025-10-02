Option Explicit On
Option Strict On
Option Compare Binary

Imports System.Net.Security

Public Class Calculator
    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        Dim Number As Double
        If FirstNumberTextBox.Text <> "" And IsNumeric(FirstNumberTextBox.Text) And SecondNumberTextBox.Text <> "" And IsNumeric(SecondNumberTextBox.Text) Then
            Number = CDbl(FirstNumberTextBox.Text) * CDbl(SecondNumberTextBox.Text)
            DisplayLabel.Text = Number.ToString("e2")

        ElseIf IsNumeric(FirstNumberTextBox.Text) = False Or IsNumeric(FirstNumberTextBox.Text) = False Then
            ' Message &= "Please enter a valid number" vbnewline
        End If
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Me.Close()
    End Sub
End Class
