Public Class Form1
    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        Dim program As String = If(cboProgram.SelectedItem IsNot Nothing, cboProgram.SelectedItem.ToString(), "Not Selected")

        Dim hobbiesList As New List(Of String)
        If cbRead.Checked Then hobbiesList.Add("Reading")
        If cbSport.Checked Then hobbiesList.Add("Sports")
        If cbMusic.Checked Then hobbiesList.Add("Music")

        Dim hobbies As String = If(hobbiesList.Count > 0, String.Join(", ", hobbiesList), "None")

        Dim sex As String = "Not Selected"
        If rbMan.Checked Then
            sex = "Male"
        ElseIf rbWoman.Checked Then
            sex = "Female"
        End If

        lblProgram.Text = "Course: " & program
        lblPastime.Text = "Hobbies: " & hobbies
        lblSex.Text = "Gender: " & sex
    End Sub


End Class
