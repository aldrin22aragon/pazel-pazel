Public Class Guide
    Dim guide As String = ""
    Private Sub Guide_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RichTextBox1.Text = guide
    End Sub
    Sub New(guide As String)
        Me.guide = guide
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
End Class