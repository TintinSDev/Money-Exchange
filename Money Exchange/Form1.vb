Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub BtnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim usd As Double
        Dim ksh As Double

        If Not Double.TryParse(txtUSD.Text, usd) Then
            MessageBox.Show("Please enter a valid number:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        ksh = usd * 90
        MessageBox.Show("Your amount is Kshs:" & ksh, "Conversion Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()

    End Sub
End Class
