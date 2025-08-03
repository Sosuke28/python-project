Imports System.IO

Public Class Form1
    Dim any As New Random

    Dim any1 As Integer
    Dim any2 As Integer
    Dim any3 As Integer

    Dim ene1 As Integer
    Dim ene2 As Integer
    Dim ene3 As Integer

    Dim anyPlay As Integer
    Dim enePlay As Integer

    Dim playerPoints As Integer = 100
    Dim wager As Integer = 0




    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label2PlayerPoints.Text = "Points: " & playerPoints
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ClearComponents()

        If Integer.TryParse(Textwager1.Text, wager) Then
            If wager >= 1 And wager <= 10 And wager <= playerPoints Then
                ' Wager is valid
                any1 = any.Next(1, 11)
                any2 = any.Next(1, 11)
                PictureBox1.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & any1 & ".png")
                PictureBox2.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & any2 & ".png")
            Else
                MsgBox("Invalid wager. Please wager between 1 and 10 points.")
            End If
        Else
            MsgBox("Please enter a valid wager (1 to 10).")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        any3 = any.Next(1, 11)
        PictureBox3.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & any3 & ".png")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ene1 = any.Next(1, 11)
        ene2 = any.Next(1, 11)

        PictureBox4.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & ene1 & ".png")
        PictureBox5.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & ene2 & ".png")

        enePlay = (ene1 + ene2) Mod 10

        If enePlay < 5 Then
            ene3 = any.Next(1, 11)
            PictureBox6.Image = Image.FromFile(Directory.GetCurrentDirectory & "\Cards\" & ene3 & ".png")
        End If

        Check()

    End Sub

    Sub ClearComponents()
        PictureBox1.Image = Nothing
        PictureBox2.Image = Nothing
        PictureBox3.Image = Nothing
        PictureBox4.Image = Nothing
        PictureBox5.Image = Nothing
        PictureBox6.Image = Nothing
    End Sub

    Sub Check()
        anyPlay = (any1 + any2 + any3) Mod 10
        enePlay = (ene1 + ene2 + ene3) Mod 10
        If anyPlay > enePlay Then
            MsgBox("You Win!")
            playerPoints += wager ' Double the wager if the player wins
        ElseIf anyPlay < enePlay Then
            MsgBox("You Lose!")
            playerPoints -= wager  ' Double the wager if the player loses
        Else
            MsgBox("Draw!")
            ' No change in points for a draw
        End If

        ' Update the points display after the round
        Label2PlayerPoints.Text = "Points: " & playerPoints


        any1 = 0
        any2 = 0
        any3 = 0

        ene1 = 0
        ene2 = 0
        ene3 = 0
    End Sub
End Class
