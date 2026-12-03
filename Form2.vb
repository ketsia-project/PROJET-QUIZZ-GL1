Imports System.Threading
Imports System.Media


Public Class Question
    Public Property Texte As String
    Public Property Rep1 As String
    Public Property Rep2 As String
    Public Property Rep3 As String
    Public Property Bonne As String
End Class

Public Class Form2
    Dim questions As New List(Of Question)
    Dim index As Integer = 0
    Dim gains As Integer = 0
    Dim tempsRestant As Integer = 30
    Dim joker5050Utilise As Boolean = False

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RemplirQuestions()
        index = 0
        gains = 0
        tempsRestant = 15
        lblTimer.Text = tempsRestant & "s"
        Timer1.Interval = 1000
        AfficherQuestion()
        Timer1.Start()
    End Sub

    Private Sub AfficherQuestion()
        If index >= 40 Then
            Timer1.Stop()
            MsgBox("Partie finie ! Tu as gagné : " & gains & " €")
            Return
        End If
        Dim q = questions(index)
        lblQuestion.Text = q.Texte
        btnA.Text = "A: " & q.Rep1
        btnB.Text = "B: " & q.Rep2
        btnC.Text = "C: " & q.Rep3
        btnA.Visible = True
        btnB.Visible = True
        btnC.Visible = True
        btnA.BackColor = Color.MidnightBlue
        btnB.BackColor = Color.MidnightBlue
        btnC.BackColor = Color.MidnightBlue
        lblGains.Text = "€ " & gains
        lblNiveau.Text = index + 1
        tempsRestant = 30
        picTimer.Invalidate()
    End Sub

    Private Sub Verifier(bouton As Button, reponse As String)
        Timer1.Stop()
        Dim q = questions(index)

        If reponse = q.Bonne Then
            ' SI C'EST JUSTE -> le bouton cliqué devient VERT
            bouton.BackColor = Color.Green
            gains += 100
            lblGainsMontant.Text = "€ " & gains
            lblGains.Text = "€ " & gains
            pnlGains.Visible = True
            pnlGains.BringToFront()
        Else
            ' SI C'EST FAUX -> le bouton cliqué devient ROUGE
            bouton.BackColor = Color.Red

            ' <-- ICI LA CONDITION QUE TU DEMANDES :
            ' On cherche quel bouton a la bonne réponse et on le met en VERT
            If btnA.Text = q.Bonne Then
                btnA.BackColor = Color.Green
            ElseIf btnB.Text = q.Bonne Then
                btnB.BackColor = Color.Green
            ElseIf btnC.Text = q.Bonne Then
                btnC.BackColor = Color.Green
            End If

            MsgBox("Mauvaise ! C'était : " & q.Bonne)
            index += 1
            AfficherQuestion()
            Timer1.Start()
        End If

    End Sub

    Private Sub pnlGains_Click(sender As Object, e As EventArgs) Handles pnlGains.Click, lblGainsMontant.Click, lblTapContinuer.Click
        pnlGains.Visible = False
        index += 1
        AfficherQuestion()
        Timer1.Start()
    End Sub
    Private Sub btnA_Click(sender As Object, e As EventArgs) Handles btnA.Click
        Verifier(btnA, questions(index).Rep1)
    End Sub
    Private Sub btnB_Click(sender As Object, e As EventArgs) Handles btnB.Click
        Verifier(btnB, questions(index).Rep2)
    End Sub
    Private Sub btnC_Click(sender As Object, e As EventArgs) Handles btnC.Click
        Verifier(btnC, questions(index).Rep3)
    End Sub

    Private Sub btn5050_Click(sender As Object, e As EventArgs) Handles btn5050.Click
        If joker5050Utilise Then
            MsgBox("50:50 déjà utilisé !")
            Return
        End If
        joker5050Utilise = True
        btn5050.Enabled = False
        Dim q = questions(index)
        If q.Rep1 <> q.Bonne Then
            btnA.Visible = False
        ElseIf q.Rep2 <> q.Bonne Then
            btnB.Visible = False
        Else
            btnC.Visible = False
        End If
    End Sub

    Private Sub btnAppel_Click(sender As Object, e As EventArgs) Handles btnAppel.Click
        MsgBox("Ton ami dit : Je suis sûr que c'est " & questions(index).Bonne)
        btnAppel.Enabled = False
    End Sub

    Private Sub btnPublic_Click(sender As Object, e As EventArgs) Handles btnPublic.Click
        MsgBox("Le public vote à 70% pour : " & questions(index).Bonne)
        btnPublic.Enabled = False
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        tempsRestant -= 1
        lblTimer.Text = tempsRestant & "s"

        ' Quand il reste 5 sec, ça bip
        If tempsRestant <= 5 And tempsRestant > 0 Then
        End If

        If tempsRestant <= 0 Then
            Timer1.Stop()
            MsgBox("Temps écoulé !")
            index += 1
            AfficherQuestion()
            Timer1.Start()
        End If
    End Sub

    Private Sub picTimer_Paint(sender As Object, e As PaintEventArgs) Handles picTimer.Paint
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.FillEllipse(Brushes.MidnightBlue, 2, 2, 86, 86)
        g.DrawEllipse(New Pen(Color.Cyan, 4), 2, 2, 86, 86)
        Dim angle As Single = 360 * tempsRestant / 30
        g.DrawArc(New Pen(Color.Gold, 5), 2, 2, 86, 86, -90, angle)
        Dim sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        g.DrawString(tempsRestant.ToString(), New Font("Arial", 22, FontStyle.Bold), Brushes.White, New RectangleF(0, 0, 90, 90), sf)
    End Sub

    Private Sub RemplirQuestions()
        questions.Clear()
        questions.Add(New Question With {.Texte = "Quelle est la capitale du Cameroun ?", .Rep1 = "Yaoundé", .Rep2 = "Douala", .Rep3 = "Bafoussam", .Bonne = "Yaoundé"})
        questions.Add(New Question With {.Texte = "Combien font 5 + 5 ?", .Rep1 = "9", .Rep2 = "10", .Rep3 = "11", .Bonne = "10"})
        questions.Add(New Question With {.Texte = "Quel animal est le roi de la jungle ?", .Rep1 = "Tigre", .Rep2 = "Lion", .Rep3 = "Éléphant", .Bonne = "Lion"})
        questions.Add(New Question With {.Texte = "Bleu + Jaune = ?", .Rep1 = "Rouge", .Rep2 = "Vert", .Rep3 = "Orange", .Bonne = "Vert"})
        questions.Add(New Question With {.Texte = "Qui a gagné la Coupe du Monde 2022 ?", .Rep1 = "France", .Rep2 = "Argentine", .Rep3 = "Brésil", .Bonne = "Argentine"})
        questions.Add(New Question With {.Texte = "Combien de jours dans une semaine ?", .Rep1 = "5", .Rep2 = "6", .Rep3 = "7", .Bonne = "7"})
        questions.Add(New Question With {.Texte = "Quel est le plus grand océan ?", .Rep1 = "Atlantique", .Rep2 = "Indien", .Rep3 = "Pacifique", .Bonne = "Pacifique"})
        questions.Add(New Question With {.Texte = "Combien font 9 x 9 ?", .Rep1 = "81", .Rep2 = "72", .Rep3 = "99", .Bonne = "81"})
        questions.Add(New Question With {.Texte = "Capitale de la France ?", .Rep1 = "Londres", .Rep2 = "Paris", .Rep3 = "Madrid", .Bonne = "Paris"})
        questions.Add(New Question With {.Texte = "Combien de pattes a une araignée ?", .Rep1 = "6", .Rep2 = "8", .Rep3 = "4", .Bonne = "8"})
        questions.Add(New Question With {.Texte = "Quel sport joue Ronaldo ?", .Rep1 = "Basket", .Rep2 = "Football", .Rep3 = "Tennis", .Bonne = "Football"})
        questions.Add(New Question With {.Texte = "Combien font 100 - 45 ?", .Rep1 = "55", .Rep2 = "45", .Rep3 = "65", .Bonne = "55"})
        questions.Add(New Question With {.Texte = "Langue du Brésil ?", .Rep1 = "Espagnol", .Rep2 = "Portugais", .Rep3 = "Français", .Bonne = "Portugais"})
        questions.Add(New Question With {.Texte = "Combien de mois dans une année ?", .Rep1 = "10", .Rep2 = "11", .Rep3 = "12", .Bonne = "12"})
        questions.Add(New Question With {.Texte = "Où est la Tour Eiffel ?", .Rep1 = "Italie", .Rep2 = "Espagne", .Rep3 = "France", .Bonne = "France"})
        questions.Add(New Question With {.Texte = "Quel insecte fait le miel ?", .Rep1 = "Fourmi", .Rep2 = "Abeille", .Rep3 = "Mouche", .Bonne = "Abeille"})
        questions.Add(New Question With {.Texte = "Capitale du Nigeria ?", .Rep1 = "Lagos", .Rep2 = "Abuja", .Rep3 = "Kano", .Bonne = "Abuja"})
        questions.Add(New Question With {.Texte = "Combien de joueurs de foot sur le terrain ?", .Rep1 = "9", .Rep2 = "10", .Rep3 = "11", .Bonne = "11"})
        questions.Add(New Question With {.Texte = "Racine carrée de 25 ?", .Rep1 = "4", .Rep2 = "5", .Rep3 = "6", .Bonne = "5"})
        questions.Add(New Question With {.Texte = "Combien font 50 / 5 ?", .Rep1 = "5", .Rep2 = "10", .Rep3 = "15", .Bonne = "10"})
        ' ===== QUESTIONS DIFFICILES - CULTURE GÉNÉRALE =====
        questions.Add(New Question With {.Texte = "Quel est le plus petit pays du monde ?", .Rep1 = "Monaco", .Rep2 = "Vatican", .Rep3 = "Malte", .Bonne = "Vatican"})
        questions.Add(New Question With {.Texte = "Qui a peint La Joconde ?", .Rep1 = "Picasso", .Rep2 = "Léonard de Vinci", .Rep3 = "Van Gogh", .Bonne = "Léonard de Vinci"})
        questions.Add(New Question With {.Texte = "Quelle est la langue la plus parlée au monde ?", .Rep1 = "Anglais", .Rep2 = "Espagnol", .Rep3 = "Mandarin", .Bonne = "Mandarin"})
        questions.Add(New Question With {.Texte = "En quelle année l'homme est allé sur la Lune ?", .Rep1 = "1969", .Rep2 = "1975", .Rep3 = "1959", .Bonne = "1969"})
        questions.Add(New Question With {.Texte = "Quel est le plus long fleuve du monde ?", .Rep1 = "Amazone", .Rep2 = "Nil", .Rep3 = "Congo", .Bonne = "Nil"})
        questions.Add(New Question With {.Texte = "Combien de continents y a-t-il sur Terre ?", .Rep1 = "5", .Rep2 = "6", .Rep3 = "7", .Bonne = "7"})
        questions.Add(New Question With {.Texte = "Quelle est la capitale de l'Australie ?", .Rep1 = "Sydney", .Rep2 = "Canberra", .Rep3 = "Melbourne", .Bonne = "Canberra"})
        questions.Add(New Question With {.Texte = "Qui a écrit 'Le Petit Prince' ?", .Rep1 = "Victor Hugo", .Rep2 = "Saint-Exupéry", .Rep3 = "Molière", .Bonne = "Saint-Exupéry"})
        questions.Add(New Question With {.Texte = "Quel pays a inventé le papier ?", .Rep1 = "Égypte", .Rep2 = "Chine", .Rep3 = "Grèce", .Bonne = "Chine"})
        questions.Add(New Question With {.Texte = "Combien de côtés a un hexagone ?", .Rep1 = "5", .Rep2 = "6", .Rep3 = "8", .Bonne = "6"})

        ' ===== QUESTIONS DIFFICILES - SPORT =====
        questions.Add(New Question With {.Texte = "Combien de fois le Cameroun a gagné la CAN ?", .Rep1 = "4", .Rep2 = "5", .Rep3 = "6", .Bonne = "5"})
        questions.Add(New Question With {.Texte = "Qui a gagné le Ballon d'Or 2023 ?", .Rep1 = "Mbappé", .Rep2 = "Messi", .Rep3 = "Haaland", .Bonne = "Messi"})
        questions.Add(New Question With {.Texte = "Dans quel pays se joue le Super Bowl ?", .Rep1 = "Angleterre", .Rep2 = "USA", .Rep3 = "Canada", .Bonne = "USA"})
        questions.Add(New Question With {.Texte = "Combien de minutes dure un match de foot ?", .Rep1 = "80", .Rep2 = "90", .Rep3 = "100", .Bonne = "90"})
        questions.Add(New Question With {.Texte = "Quel joueur a marqué le plus de buts en Coupe du Monde ?", .Rep1 = "Pelé", .Rep2 = "Klose", .Rep3 = "Ronaldo", .Bonne = "Klose"})
        questions.Add(New Question With {.Texte = "En quelle année ont eu lieu les JO de Paris ?", .Rep1 = "2022", .Rep2 = "2024", .Rep3 = "2020", .Bonne = "2024"})
        questions.Add(New Question With {.Texte = "Quel sport pratique Rafael Nadal ?", .Rep1 = "Golf", .Rep2 = "Football", .Rep3 = "Tennis", .Bonne = "Tennis"})
        questions.Add(New Question With {.Texte = "Combien de joueurs dans une équipe de basket sur le terrain ?", .Rep1 = "5", .Rep2 = "6", .Rep3 = "7", .Bonne = "5"})
        questions.Add(New Question With {.Texte = "Quel pays a organisé la Coupe du Monde 2022 ?", .Rep1 = "Qatar", .Rep2 = "Russie", .Rep3 = "Dubaï", .Bonne = "Qatar"})
        questions.Add(New Question With {.Texte = "Quel est le surnom de l'équipe du Cameroun ?", .Rep1 = "Les Éléphants", .Rep2 = "Les Lions Indomptables", .Rep3 = "Les Aigles", .Bonne = "Les Lions Indomptables"})
    End Sub


End Class