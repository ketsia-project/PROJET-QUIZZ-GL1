Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlOptions.Visible = False

        ' Bouton OPTIONS par son texte
        For Each c As Control In Me.Controls
            If TypeOf c Is Button AndAlso c.Text.Contains("OPTIONS") Then
                AddHandler DirectCast(c, Button).Click, AddressOf OuvrirOptions
            End If
        Next

        ' Boutons dans le panneau
        For Each c As Control In pnlOptions.Controls
            If TypeOf c Is Button Then
                If c.Text.Contains("VALIDER") Then
                    AddHandler DirectCast(c, Button).Click, AddressOf Valider_Click
                End If
                If c.Text.Contains("Fermer") Then
                    AddHandler DirectCast(c, Button).Click, AddressOf Fermer_Click
                End If
            End If
        Next

        ' Catégorie : TON nom avec Q
        ' On remplit les vraies ComboBox du panneau, sans utiliser leur nom
        Dim lesCombos As New List(Of ComboBox)
        For Each c As Control In pnlOptions.Controls
            If TypeOf c Is ComboBox Then lesCombos.Add(DirectCast(c, ComboBox))
        Next
        If lesCombos.Count >= 1 Then
            lesCombos(0).Items.Clear()
            lesCombos(0).Items.AddRange(New String() {"Culture Générale", "Mathématiques", "Anglais", "Informatique", "Sport"})
            lesCombos(0).SelectedIndex = 0
        End If
        If lesCombos.Count >= 2 Then
            lesCombos(1).Items.Clear()
            lesCombos(1).Items.AddRange(New String() {"Facile", "Moyen", "Difficile"})
            lesCombos(1).SelectedIndex = 0
        End If
    End Sub

    Private Sub OuvrirOptions(sender As Object, e As EventArgs)
        pnlOptions.Visible = True
    End Sub

    Private Sub Fermer_Click(sender As Object, e As EventArgs)
        pnlOptions.Visible = False
    End Sub

    Private Sub Valider_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Catégorie : " & cbocqtegorie.Text & vbCrLf &
                        "Difficulté : " & Label2.Text, "LEARN EARN")
        pnlOptions.Visible = False

    End Sub
    Private Sub btnJouer_Click(sender As Object, e As EventArgs) Handles btnJouer.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub
    Private Sub Form2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

End Class
