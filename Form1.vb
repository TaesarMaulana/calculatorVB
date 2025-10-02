Public Class Form1

    Dim nilai1 As Double
    Dim operasi As String
    Dim nilaiBaru As Boolean = True

    ' ======== TOMBOL ANGKA =========
    Private Sub Angka_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click
        Dim tombol As Button = CType(sender, Button)

        If txtDisplay.Text = "0" Or nilaiBaru Then
            txtDisplay.Text = tombol.Text
            nilaiBaru = False
        Else
            txtDisplay.Text &= tombol.Text
        End If
    End Sub

    ' ======== TOMBOL KOMA =========
    Private Sub btnKoma_Click(sender As Object, e As EventArgs) Handles btnKoma.Click
        If Not txtDisplay.Text.Contains(",") Then
            txtDisplay.Text &= ","
        End If
    End Sub

    ' ======== TOMBOL OPERATOR =========
    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles btnTambah.Click, btnKurang.Click, btnKali.Click, btnBagi.Click
        Dim tombol As Button = CType(sender, Button)
        nilai1 = Double.Parse(txtDisplay.Text)
        operasi = tombol.Text
        nilaiBaru = True
    End Sub

    ' ======== TOMBOL SAMA DENGAN =========
    Private Sub btnSamaDengan_Click(sender As Object, e As EventArgs) Handles btnSamaDengan.Click
        Dim nilai2 As Double = Double.Parse(txtDisplay.Text)
        Dim hasil As Double

        Select Case operasi
            Case "+"
                hasil = nilai1 + nilai2
            Case "-"
                hasil = nilai1 - nilai2
            Case "X"
                hasil = nilai1 * nilai2
            Case "÷"
                If nilai2 <> 0 Then
                    hasil = nilai1 / nilai2
                Else
                    MessageBox.Show("Tidak bisa dibagi 0")
                    Exit Sub
                End If
        End Select

        txtDisplay.Text = hasil.ToString()
        nilaiBaru = True
    End Sub

    ' ======== TOMBOL CLEAR =========
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDisplay.Text = "0"
        nilai1 = 0
        operasi = ""
    End Sub

    ' ======== TOMBOL BACKSPACE =========
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If txtDisplay.Text.Length > 1 Then
            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
        Else
            txtDisplay.Text = "0"
        End If
    End Sub

    ' ======== TOMBOL ± (PLUS/MINUS) =========
    Private Sub btnPlusMinus_Click(sender As Object, e As EventArgs) Handles btnPlusMinus.Click
        If txtDisplay.Text.StartsWith("-") Then
            txtDisplay.Text = txtDisplay.Text.Substring(1)
        ElseIf txtDisplay.Text <> "0" Then
            txtDisplay.Text = "-" & txtDisplay.Text
        End If
    End Sub

End Class
