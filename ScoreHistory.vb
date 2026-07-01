Public Class ScoreHistory
    Public Name As String = ""
    Public Scores As New List(Of ScoresClass)
    Class ScoresClass
        Public Size As String
        Public _Date As DateTime
        Public TimeAsSeconds As String
    End Class
End Class
