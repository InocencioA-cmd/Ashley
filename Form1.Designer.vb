<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblProgram = New Label()
        lblSex = New Label()
        lblPastime = New Label()
        cbRead = New CheckBox()
        cbSport = New CheckBox()
        cbMusic = New CheckBox()
        cboProgram = New ComboBox()
        gbSex = New GroupBox()
        rbWoman = New RadioButton()
        rbMan = New RadioButton()
        btnDisplay = New Button()
        gbSex.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblProgram
        ' 
        lblProgram.AutoSize = True
        lblProgram.Location = New Point(640, 419)
        lblProgram.Name = "lblProgram"
        lblProgram.Size = New Size(57, 20)
        lblProgram.TabIndex = 0
        lblProgram.Text = "Course:"
        ' 
        ' lblSex
        ' 
        lblSex.AutoSize = True
        lblSex.Location = New Point(184, 419)
        lblSex.Name = "lblSex"
        lblSex.Size = New Size(60, 20)
        lblSex.TabIndex = 1
        lblSex.Text = "Gender:"
        ' 
        ' lblPastime
        ' 
        lblPastime.AutoSize = True
        lblPastime.Location = New Point(396, 419)
        lblPastime.Name = "lblPastime"
        lblPastime.Size = New Size(68, 20)
        lblPastime.TabIndex = 2
        lblPastime.Text = "Hobbies:"
        ' 
        ' cbRead
        ' 
        cbRead.AutoSize = True
        cbRead.Location = New Point(242, 242)
        cbRead.Name = "cbRead"
        cbRead.Size = New Size(86, 24)
        cbRead.TabIndex = 3
        cbRead.Text = "Reading"
        cbRead.UseVisualStyleBackColor = True
        ' 
        ' cbSport
        ' 
        cbSport.AutoSize = True
        cbSport.Location = New Point(412, 242)
        cbSport.Name = "cbSport"
        cbSport.Size = New Size(73, 24)
        cbSport.TabIndex = 4
        cbSport.Text = "Sports"
        cbSport.UseVisualStyleBackColor = True
        ' 
        ' cbMusic
        ' 
        cbMusic.AutoSize = True
        cbMusic.Location = New Point(549, 242)
        cbMusic.Name = "cbMusic"
        cbMusic.Size = New Size(69, 24)
        cbMusic.TabIndex = 5
        cbMusic.Text = "Music"
        cbMusic.UseVisualStyleBackColor = True
        ' 
        ' cboProgram
        ' 
        cboProgram.DropDownStyle = ComboBoxStyle.DropDownList
        cboProgram.FormattingEnabled = True
        cboProgram.Items.AddRange(New Object() {"Bachelor of Science in Information Technology", "Bachelor of Science in Hotel and Restaurant Management", "Bachelor of Science in Accountancy", "Bachelor of Elementary Education", "Bachelor of Secondary Education", "Bachelor of Science in Business Administration", "Bachelor of Science in Marine Transportation", "Bachelor of Science in Civil Engineering"})
        cboProgram.Location = New Point(242, 38)
        cboProgram.Name = "cboProgram"
        cboProgram.Size = New Size(376, 28)
        cboProgram.TabIndex = 6
        ' 
        ' gbSex
        ' 
        gbSex.Controls.Add(rbWoman)
        gbSex.Controls.Add(rbMan)
        gbSex.Location = New Point(314, 92)
        gbSex.Name = "gbSex"
        gbSex.Size = New Size(250, 125)
        gbSex.TabIndex = 7
        gbSex.TabStop = False
        gbSex.Text = "Gender"
        ' 
        ' rbWoman
        ' 
        rbWoman.AutoSize = True
        rbWoman.Location = New Point(72, 76)
        rbWoman.Name = "rbWoman"
        rbWoman.Size = New Size(78, 24)
        rbWoman.TabIndex = 1
        rbWoman.TabStop = True
        rbWoman.Text = "Female"
        rbWoman.UseVisualStyleBackColor = True
        ' 
        ' rbMan
        ' 
        rbMan.AutoSize = True
        rbMan.Location = New Point(72, 46)
        rbMan.Name = "rbMan"
        rbMan.Size = New Size(63, 24)
        rbMan.TabIndex = 0
        rbMan.TabStop = True
        rbMan.Text = "Male"
        rbMan.UseVisualStyleBackColor = True
        ' 
        ' btnDisplay
        ' 
        btnDisplay.BackColor = SystemColors.ButtonFace
        btnDisplay.Location = New Point(355, 315)
        btnDisplay.Name = "btnDisplay"
        btnDisplay.Size = New Size(172, 29)
        btnDisplay.TabIndex = 8
        btnDisplay.Text = "Show Result"
        btnDisplay.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(847, 499)
        Controls.Add(btnDisplay)
        Controls.Add(gbSex)
        Controls.Add(cboProgram)
        Controls.Add(cbMusic)
        Controls.Add(cbSport)
        Controls.Add(cbRead)
        Controls.Add(lblPastime)
        Controls.Add(lblSex)
        Controls.Add(lblProgram)
        Name = "Form1"
        Text = "Form1"
        gbSex.ResumeLayout(False)
        gbSex.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblProgram As Label
    Friend WithEvents lblSex As Label
    Friend WithEvents lblPastime As Label
    Friend WithEvents cbRead As CheckBox
    Friend WithEvents cbSport As CheckBox
    Friend WithEvents cbMusic As CheckBox
    Friend WithEvents cboProgram As ComboBox
    Friend WithEvents gbSex As GroupBox
    Friend WithEvents rbWoman As RadioButton
    Friend WithEvents rbMan As RadioButton
    Friend WithEvents btnDisplay As Button

End Class
