Imports pazel_pazel.Rangking.TiersClass

Public Class Rangking
    Private Sub Rangking_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Puwersahing i-on ang Double Buffering ng DataGridView para mawala ang lag at kurap (flicker)
        Dim dgvType As Type = DataGridView1.GetType()
        Dim pi As System.Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
        pi.SetValue(DataGridView1, True, Nothing)
        'display name
        RichTextBox1.Text = Fn.GetAsciiArt2(Form1.MyUseName)
        'RichTextBox1.Text = Fn.GetAsciiArt2(Fn.lettersAndNumbersToUper)
        ' restore all deleted files
        If Not IO.Directory.Exists(Form1.bakcupFolder) Then
            MkDir(Form1.bakcupFolder)
        End If
        Dim backUpFiles As String() = IO.Directory.GetFiles(Form1.bakcupFolder, "*.puzzle")
        For Each backupFile As String In backUpFiles
            Dim fsc = Form1.GetSettingsByPath(backupFile)
            If fsc.GetSettings() IsNot Nothing Then
                Dim fileName As String = IO.Path.GetFileNameWithoutExtension(backupFile)
                Dim aaaa = Form1.GetSettingsByUsernameFromStartUpPath(fileName)
                Dim aaSEt = aaaa.GetSettings()
                If aaSEt Is Nothing OrElse aaSEt.Name = "" Then
                    Try : IO.File.Copy(backupFile, aaaa.path, True) : Catch : End Try
                End If
            End If
        Next
        '//restore all deleted files

        'reset datagrid
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
        Dim nums As New List(Of String)
        Dim tiers As New List(Of TiersClass)
        For i As Integer = 0 To Form1.ComboBox1.Items.Count - 1
            Dim num As String = Form1.ComboBox1.Items(i).ToString()
            nums.Add(num)
            Dim tt As New TiersClass
            tt.tier = num
            tiers.Add(tt)
        Next

        Dim puzzleFiles() As String = IO.Directory.GetFiles(Form1.scoresFolder, "*.puzzle")
        For Each filePath As String In puzzleFiles
            Dim fileName As String = IO.Path.GetFileName(filePath)
            Dim aaa = Form1.GetSettingsByPath(filePath)
            Dim s = aaa.GetSettings()
            If s IsNot Nothing Then
                For Each ss As ScoreHistory.ScoresClass In s.Scores
                    Dim index As Integer = nums.IndexOf(ss.Size.ToString())
                    tiers(index).infos.Add(New TiersClass.Info() With {.score = Val(ss.TimeAsSeconds), .user = s.Name})
                Next
            End If
            s = s
        Next

        For Each TC As TiersClass In tiers
            Dim idx = DataGridView1.Columns.Add($"__{TC.tier}", $"{TC.tier} BY {TC.tier}")
            DataGridView1.Columns(idx).SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        For i As Integer = 0 To tiers.Count - 1
            Dim tc As TiersClass = tiers(i)
            tc.infos = tc.infos.OrderBy(Function(x) CInt(x.score)).ToList()
            Dim Names As New List(Of String)
            Dim counter As Integer = 0
            For j As Integer = 0 To tc.infos.Count - 1
                Dim inf = tc.infos(j)
                If Not Names.Contains(inf.user) Then
                    Dim maximumIndex = DataGridView1.Rows.Count - 1
                    If counter > maximumIndex Then
                        Dim laki As Integer = tiers.Count
                        Dim mgaBlankongText() As String = Enumerable.Repeat("", laki).ToArray()
                        DataGridView1.Rows.Add(mgaBlankongText)
                    End If
                    DataGridView1.Item(i, counter).Value = $"{inf.user} : {inf.score}"
                    Names.Add(inf.user)
                    Dim collection As New TiersClass()
                    collection.tier = tc.tier
                    For k As Integer = 0 To tc.infos.Count - 1
                        Dim tmpInf = tc.infos(k)
                        If tmpInf.user = inf.user Then
                            collection.infos.Add(tmpInf)
                        End If
                    Next
                    DataGridView1.Item(i, counter).Tag = collection
                    counter += 1
                End If
            Next
        Next
        PerformDGvChange()
    End Sub

    Class TiersClass
        Public tier As String = ""
        Public infos As New List(Of Info)
        Class Info
            Public user As String = ""
            Public score As Double = 0
        End Class
    End Class

    Sub Load()

    End Sub

    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Sub PerformDGvChange()
        If DataGridView2.Columns.Count < 1 Then
            Dim idx = DataGridView2.Columns.Add("history34sa", "History")
            DataGridView2.Columns(idx).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
        DataGridView2.Rows.Clear()
        If DataGridView1.CurrentCell IsNot Nothing AndAlso DataGridView1.CurrentCell.Tag IsNot Nothing Then
            Dim col As TiersClass = DataGridView1.CurrentCell.Tag
            DataGridView2.Columns(0).HeaderText = $"{col.tier} by {col.tier}"
            For Each info As TiersClass.Info In col.infos
                DataGridView2.Rows.Add($"{info.user}: {info.score} seconds")
            Next
        ElseIf DataGridView1.CurrentCell IsNot Nothing Then
            DataGridView2.Columns(0).HeaderText = DataGridView1.Columns(DataGridView1.CurrentCell.ColumnIndex).HeaderText
        End If
    End Sub

    Private Sub DataGridView1_CurrentCellChanged(sender As Object, e As EventArgs) Handles DataGridView1.CurrentCellChanged
        PerformDGvChange()
    End Sub
End Class