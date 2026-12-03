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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        lblSousTitre = New Label()
        TimerEtincelles = New Timer(components)
        btnJouer = New Button()
        btnOptions = New Button()
        pnlOptions = New Panel()
        btnFermerOpt = New Button()
        btnValiderOpt = New Button()
        ComboBox2 = New ComboBox()
        Label2 = New Label()
        cboCategorie = New ComboBox()
        cbocqtegorie = New Label()
        lblTitreOpt = New Label()
        pnlOptions.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblSousTitre
        ' 
        lblSousTitre.BackColor = Color.Transparent
        lblSousTitre.Font = New Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0)
        lblSousTitre.ForeColor = Color.White
        lblSousTitre.Location = New Point(77, 371)
        lblSousTitre.Name = "lblSousTitre"
        lblSousTitre.Size = New Size(700, 50)
        lblSousTitre.TabIndex = 1
        lblSousTitre.Text = "JOUE . APPRENDS . GAGNE"
        lblSousTitre.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' TimerEtincelles
        ' 
        TimerEtincelles.Enabled = True
        TimerEtincelles.Interval = 80
        ' 
        ' btnJouer
        ' 
        btnJouer.BackColor = Color.Lime
        btnJouer.Cursor = Cursors.Hand
        btnJouer.FlatStyle = FlatStyle.Flat
        btnJouer.Font = New Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0)
        btnJouer.Location = New Point(333, 435)
        btnJouer.Name = "btnJouer"
        btnJouer.Size = New Size(216, 48)
        btnJouer.TabIndex = 2
        btnJouer.Text = "JOUER"
        btnJouer.UseVisualStyleBackColor = False
        ' 
        ' btnOptions
        ' 
        btnOptions.BackColor = Color.Transparent
        btnOptions.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0)
        btnOptions.ForeColor = SystemColors.ControlText
        btnOptions.Location = New Point(808, 26)
        btnOptions.Name = "btnOptions"
        btnOptions.Size = New Size(117, 25)
        btnOptions.TabIndex = 3
        btnOptions.Text = "⚙ OPTIONS"
        btnOptions.UseVisualStyleBackColor = False
        ' 
        ' pnlOptions
        ' 
        pnlOptions.AutoScroll = True
        pnlOptions.BackColor = Color.White
        pnlOptions.Controls.Add(btnFermerOpt)
        pnlOptions.Controls.Add(btnValiderOpt)
        pnlOptions.Controls.Add(ComboBox2)
        pnlOptions.Controls.Add(Label2)
        pnlOptions.Controls.Add(cboCategorie)
        pnlOptions.Controls.Add(cbocqtegorie)
        pnlOptions.Controls.Add(lblTitreOpt)
        pnlOptions.Location = New Point(19, 26)
        pnlOptions.Name = "pnlOptions"
        pnlOptions.Size = New Size(247, 164)
        pnlOptions.TabIndex = 4
        pnlOptions.Visible = False
        ' 
        ' btnFermerOpt
        ' 
        btnFermerOpt.BackColor = Color.Red
        btnFermerOpt.ForeColor = Color.White
        btnFermerOpt.Location = New Point(125, 135)
        btnFermerOpt.Name = "btnFermerOpt"
        btnFermerOpt.Size = New Size(98, 23)
        btnFermerOpt.TabIndex = 6
        btnFermerOpt.Text = "X Fermer"
        btnFermerOpt.UseVisualStyleBackColor = False
        ' 
        ' btnValiderOpt
        ' 
        btnValiderOpt.BackColor = Color.Green
        btnValiderOpt.Font = New Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0)
        btnValiderOpt.ForeColor = Color.White
        btnValiderOpt.Location = New Point(5, 135)
        btnValiderOpt.Name = "btnValiderOpt"
        btnValiderOpt.Size = New Size(98, 23)
        btnValiderOpt.TabIndex = 5
        btnValiderOpt.Text = "VALIDER ✅"
        btnValiderOpt.UseVisualStyleBackColor = False
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"     Facile", "     Moyen", "     Difficile"})
        ComboBox2.Location = New Point(125, 91)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(110, 23)
        ComboBox2.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(3, 94)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 15)
        Label2.TabIndex = 3
        Label2.Text = "Choisir  la  Difficulté :"
        ' 
        ' cboCategorie
        ' 
        cboCategorie.FormattingEnabled = True
        cboCategorie.Items.AddRange(New Object() {"     Culture Générale", "     Sport", "     Histoire", "     Science", "     Géographie", "     Musique"})
        cboCategorie.Location = New Point(125, 53)
        cboCategorie.Name = "cboCategorie"
        cboCategorie.Size = New Size(110, 23)
        cboCategorie.TabIndex = 2
        ' 
        ' cbocqtegorie
        ' 
        cbocqtegorie.AutoSize = True
        cbocqtegorie.Location = New Point(12, 56)
        cbocqtegorie.Name = "cbocqtegorie"
        cbocqtegorie.Size = New Size(116, 15)
        cbocqtegorie.TabIndex = 1
        cbocqtegorie.Text = "Choisir la Categorie :"
        ' 
        ' lblTitreOpt
        ' 
        lblTitreOpt.AutoSize = True
        lblTitreOpt.Font = New Font("Arial Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0)
        lblTitreOpt.Location = New Point(38, 4)
        lblTitreOpt.Name = "lblTitreOpt"
        lblTitreOpt.Size = New Size(135, 33)
        lblTitreOpt.TabIndex = 0
        lblTitreOpt.Text = "OPTIONS"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkBlue
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(800, 495)
        Controls.Add(pnlOptions)
        Controls.Add(btnOptions)
        Controls.Add(btnJouer)
        Controls.Add(lblSousTitre)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LEARN EARN"
        pnlOptions.ResumeLayout(False)
        pnlOptions.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents lblSousTitre As Label

    Private Sub lblSousTitre_Click(sender As Object, e As EventArgs) Handles lblSousTitre.Click

    End Sub

    Friend WithEvents TimerEtincelles As Timer
    Friend WithEvents btnJouer As Button
    Friend WithEvents btnOptions As Button
    Friend WithEvents pnlOptions As Panel
    Friend WithEvents lblTitreOpt As Label
    Friend WithEvents cbocqtegorie As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboCategorie As ComboBox
    Friend WithEvents btnFermerOpt As Button
    Friend WithEvents btnValiderOpt As Button
End Class
