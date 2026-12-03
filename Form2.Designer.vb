<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblQuestion = New System.Windows.Forms.Label()
        Me.Controls.Add(Me.lblTimer)
        Me.btnA = New System.Windows.Forms.Button()
        Me.btnB = New System.Windows.Forms.Button()
        Me.btnC = New System.Windows.Forms.Button()
        Me.btn5050 = New System.Windows.Forms.Button()
        Me.btnAppel = New System.Windows.Forms.Button()
        Me.btnPublic = New System.Windows.Forms.Button()
        Me.lblGains = New System.Windows.Forms.Label()
        Me.lblNiveau = New System.Windows.Forms.Label()
        Me.picTimer = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lblTimer = New System.Windows.Forms.Label()
        CType(Me.picTimer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblQuestion
        '
        Me.lblQuestion.BackColor = System.Drawing.Color.MidnightBlue
        Me.lblQuestion.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblQuestion.ForeColor = System.Drawing.Color.White
        Me.lblQuestion.Location = New System.Drawing.Point(30, 130)
        Me.lblQuestion.Name = "lblQuestion"
        Me.lblQuestion.Size = New System.Drawing.Size(740, 70)
        Me.lblQuestion.TabIndex = 0
        Me.lblQuestion.Text = "Question ici ?"
        Me.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        ' lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTimer.ForeColor = System.Drawing.Color.Red
        Me.lblTimer.Location = New System.Drawing.Point(700, 10)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(60, 37)
        Me.lblTimer.TabIndex = 10
        Me.lblTimer.Text = "15s"
        Me.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        '
        'btnA
        '
        Me.btnA.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnA.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnA.ForeColor = System.Drawing.Color.White
        Me.btnA.Location = New System.Drawing.Point(30, 220)
        Me.btnA.Name = "btnA"
        Me.btnA.Size = New System.Drawing.Size(740, 45)
        Me.btnA.TabIndex = 1
        Me.btnA.Text = "A:"
        Me.btnA.UseVisualStyleBackColor = False
        '
        'btnB
        '
        Me.btnB.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnB.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnB.ForeColor = System.Drawing.Color.White
        Me.btnB.Location = New System.Drawing.Point(30, 275)
        Me.btnB.Name = "btnB"
        Me.btnB.Size = New System.Drawing.Size(740, 45)
        Me.btnB.TabIndex = 2
        Me.btnB.Text = "B:"
        Me.btnB.UseVisualStyleBackColor = False
        '
        'btnC
        '
        Me.btnC.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnC.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnC.ForeColor = System.Drawing.Color.White
        Me.btnC.Location = New System.Drawing.Point(30, 330)
        Me.btnC.Name = "btnC"
        Me.btnC.Size = New System.Drawing.Size(740, 45)
        Me.btnC.TabIndex = 3
        Me.btnC.Text = "C:"
        Me.btnC.UseVisualStyleBackColor = False
        '
        'btn5050
        '
        Me.btn5050.BackColor = System.Drawing.Color.Gold
        Me.btn5050.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btn5050.Location = New System.Drawing.Point(30, 30)
        Me.btn5050.Name = "btn5050"
        Me.btn5050.Size = New System.Drawing.Size(100, 40)
        Me.btn5050.TabIndex = 4
        Me.btn5050.Text = "50:50"
        Me.btn5050.UseVisualStyleBackColor = False
        '
        'btnAppel
        '
        Me.btnAppel.BackColor = System.Drawing.Color.Gold
        Me.btnAppel.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnAppel.Location = New System.Drawing.Point(140, 30)
        Me.btnAppel.Name = "btnAppel"
        Me.btnAppel.Size = New System.Drawing.Size(100, 40)
        Me.btnAppel.TabIndex = 5
        Me.btnAppel.Text = "Appel"
        Me.btnAppel.UseVisualStyleBackColor = False
        '
        'btnPublic
        '
        Me.btnPublic.BackColor = System.Drawing.Color.Gold
        Me.btnPublic.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnPublic.Location = New System.Drawing.Point(250, 30)
        Me.btnPublic.Name = "btnPublic"
        Me.btnPublic.Size = New System.Drawing.Size(100, 40)
        Me.btnPublic.TabIndex = 6
        Me.btnPublic.Text = "Public"
        Me.btnPublic.UseVisualStyleBackColor = False
        '
        'lblGains
        '
        Me.lblGains.AutoSize = True
        Me.lblGains.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblGains.ForeColor = System.Drawing.Color.Gold
        Me.lblGains.Location = New System.Drawing.Point(560, 30)
        Me.lblGains.Name = "lblGains"
        Me.lblGains.Size = New System.Drawing.Size(70, 25)
        Me.lblGains.TabIndex = 7
        Me.lblGains.Text = "€ 0"
        '
        'lblNiveau
        '
        Me.lblNiveau.AutoSize = True
        Me.lblNiveau.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblNiveau.ForeColor = System.Drawing.Color.White
        Me.lblNiveau.Location = New System.Drawing.Point(30, 90)
        Me.lblNiveau.Name = "lblNiveau"
        Me.lblNiveau.Size = New System.Drawing.Size(22, 25)
        Me.lblNiveau.TabIndex = 8
        Me.lblNiveau.Text = "1"
        '
        'picTimer
        '
        Me.picTimer.BackColor = System.Drawing.Color.Transparent
        Me.picTimer.Location = New System.Drawing.Point(680, 90)
        Me.picTimer.Name = "picTimer"
        Me.picTimer.Size = New System.Drawing.Size(90, 90)
        Me.picTimer.TabIndex = 9
        Me.picTimer.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.picTimer)
        Me.Controls.Add(Me.lblNiveau)
        Me.Controls.Add(Me.lblGains)
        Me.Controls.Add(Me.btnPublic)
        Me.Controls.Add(Me.btnAppel)
        Me.Controls.Add(Me.btn5050)
        Me.Controls.Add(Me.btnC)
        Me.Controls.Add(Me.btnB)
        Me.Controls.Add(Me.btnA)
        Me.Controls.Add(Me.lblQuestion)
        '
        'pnlGains
        '
        Me.pnlGains = New System.Windows.Forms.Panel()
        Me.lblGainsMontant = New System.Windows.Forms.Label()
        Me.lblTapContinuer = New System.Windows.Forms.Label()
        Me.pnlGains.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.pnlGains.Location = New System.Drawing.Point(0, 0)
        Me.pnlGains.Name = "pnlGains"
        Me.pnlGains.Size = New System.Drawing.Size(800, 450)
        Me.pnlGains.TabIndex = 10
        Me.pnlGains.Visible = False
        '
        'lblGainsMontant
        '
        Me.lblGainsMontant.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblGainsMontant.ForeColor = System.Drawing.Color.Gold
        Me.lblGainsMontant.Location = New System.Drawing.Point(0, 150)
        Me.lblGainsMontant.Name = "lblGainsMontant"
        Me.lblGainsMontant.Size = New System.Drawing.Size(800, 60)
        Me.lblGainsMontant.TabIndex = 0
        Me.lblGainsMontant.Text = "€ 0"
        Me.lblGainsMontant.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTapContinuer
        '
        Me.lblTapContinuer.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTapContinuer.ForeColor = System.Drawing.Color.White
        Me.lblTapContinuer.Location = New System.Drawing.Point(0, 380)
        Me.lblTapContinuer.Name = "lblTapContinuer"
        Me.lblTapContinuer.Size = New System.Drawing.Size(800, 40)
        Me.lblTapContinuer.TabIndex = 1
        Me.lblTapContinuer.Text = "TAPER POUR CONTINUER"
        Me.lblTapContinuer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        ' Ajout dans le panneau
        '
        Me.pnlGains.Controls.Add(Me.lblGainsMontant)
        Me.pnlGains.Controls.Add(Me.lblTapContinuer)
        Me.Controls.Add(Me.pnlGains)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Learn & Earn - Jeu"
        CType(Me.picTimer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblQuestion As Label
    Friend WithEvents btnA As Button
    Friend WithEvents btnB As Button
    Friend WithEvents btnC As Button
    Friend WithEvents lblTimer As Label
    Friend WithEvents btn5050 As Button
    Friend WithEvents btnAppel As Button
    Friend WithEvents btnPublic As Button
    Friend WithEvents lblGains As Label
    Friend WithEvents lblNiveau As Label
    Friend WithEvents picTimer As PictureBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents pnlGains As Panel
    Friend WithEvents lblGainsMontant As Label
    Friend WithEvents lblTapContinuer As Label
End Class