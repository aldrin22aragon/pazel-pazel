Public Class Form1
    Dim timer As Stopwatch = Nothing
    Public Shared buoSequence As List(Of List(Of String))
    Public Shared MyDocuments As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
    Dim fileUserName As String = IO.Path.Combine(MyDocuments, "puzzle-puzzle.name")
    Public Shared scoresFolder As String = IO.Path.Combine(Application.StartupPath, "scores")
    Public Shared usersFolder As String = IO.Path.Combine(Application.StartupPath, "users")
    Public Shared bakcupFolder As String = IO.Path.Combine(MyDocuments, "puzzle-puzzle")
    'Dim lastPrevCell As DataGridViewCell = Nothing
    Dim wrLock As IO.StreamWriter = Nothing
    Dim nabalasaNa As Boolean = False

    Sub GenerateFOrlders()
        If Not IO.Directory.Exists(scoresFolder) Then MkDir(scoresFolder)
        If Not IO.Directory.Exists(bakcupFolder) Then MkDir(bakcupFolder)
        If Not IO.Directory.Exists(usersFolder) Then MkDir(usersFolder)
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

    End Sub

    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        Dim blankCell = FindTheEmptyCell()
        Dim aaaaa As DataGridViewCell = Nothing
        Select Case e.KeyCode
            Case Keys.Up
                aaaaa = GetNeighbor(blankCell, Enumdirectrion.bottom)
            Case Keys.Down
                aaaaa = GetNeighbor(blankCell, Enumdirectrion.top)
            Case Keys.Left
                aaaaa = GetNeighbor(blankCell, Enumdirectrion.right)
            Case Keys.Right
                aaaaa = GetNeighbor(blankCell, Enumdirectrion.left)
        End Select
        If aaaaa IsNot Nothing Then
            SwapTwoCells(aaaaa, DataGridView1.CurrentCell)
            DataGridView1.CurrentCell = aaaaa
        End If
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Button4.Text = "Name: " & MyUseName
        If Not IO.Directory.Exists(scoresFolder) Then MkDir(scoresFolder)
        ComboBox1.SelectedItem = "5"
        DrawToBoard()
        GenerateFOrlders()
        BackupLahatNgFiles()
        ' Puwersahing i-on ang Double Buffering ng DataGridView para mawala ang lag at kurap (flicker)
        Dim dgvType As Type = DataGridView1.GetType()
        Dim pi As System.Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
        pi.SetValue(DataGridView1, True, Nothing)
    End Sub

    Sub DrawToBoard()
        Dim colors = Fn.KumuhaNgRandomColor()
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
        Dim couter As Integer = 1
        For Each buo As List(Of String) In buoSequence
            Dim index = DataGridView1.Columns.Add("__" & couter, "")
            DataGridView1.Columns(index).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            DataGridView1.Columns(index).Width = 90
            couter += 1
        Next
        For Each buo As List(Of String) In buoSequence
            Dim index = DataGridView1.Rows.Add(buo.ToArray())
            DataGridView1.Rows(index).HeaderCell.Style.BackColor = colors(index)
            For Each cell As DataGridViewCell In DataGridView1.Rows(index).Cells
                cell.Style.BackColor = Color.Wheat
                'cell.Style.BackColor = colors(index)
            Next
        Next
        Dim emptyCell = FindTheEmptyCell()
        DataGridView1.CurrentCell = emptyCell
    End Sub

    Sub REfreshBuoSequence()
        Dim number As Integer = 1
        Dim selectedNumber As Integer = ComboBox1.SelectedItem.ToString
        Dim tmp_buoSequence As New List(Of List(Of String))
        For i As Integer = 1 To selectedNumber
            Dim toPush As New List(Of String)
            For j As Integer = 1 To selectedNumber
                'Dim letter = Fn.GetLetterFromNumber(num:=number)
                Dim letter = number.ToString()
                If i = selectedNumber AndAlso j = selectedNumber Then
                    toPush.Add("")
                Else
                    toPush.Add(letter)
                End If
                number += 1
            Next
            tmp_buoSequence.Add(toPush)
        Next
        buoSequence = tmp_buoSequence
    End Sub
    Private Sub ComboBox1_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedValueChanged
        If ComboBox1.SelectedItem IsNot Nothing Then
            REfreshBuoSequence()
            timer = Nothing
            DrawToBoard()
            nabalasaNa = False
            lastForBuo = -1
            Try
                wrLock.Close()
                GC.Collect()
                GC.WaitForPendingFinalizers()
            Catch ex As Exception

            End Try
        End If
    End Sub

    Enum Enumdirectrion As Integer
        top
        left
        bottom
        right
    End Enum

    Function GetNeighbor(currentCell As DataGridViewCell, direction As Enumdirectrion) As DataGridViewCell
        Dim response As DataGridViewCell = Nothing
        Select Case direction
            Case Enumdirectrion.bottom
                Try : response = DataGridView1.Item(currentCell.ColumnIndex, currentCell.RowIndex + 1) : Catch : End Try
            Case Enumdirectrion.left
                Try : response = DataGridView1.Item(currentCell.ColumnIndex - 1, currentCell.RowIndex) : Catch : End Try
            Case Enumdirectrion.right
                Try : response = DataGridView1.Item(currentCell.ColumnIndex + 1, currentCell.RowIndex) : Catch : End Try
            Case Enumdirectrion.top
                Try : response = DataGridView1.Item(currentCell.ColumnIndex, currentCell.RowIndex - 1) : Catch : End Try
        End Select
        Return response
    End Function

    Function GetBlankNeighBorCell(currentCell As DataGridViewCell) As DataGridViewCell
        Dim blankCell As DataGridViewCell = Nothing

        Dim top As DataGridViewCell = GetNeighbor(currentCell:=currentCell, direction:=Enumdirectrion.top)
        Dim right As DataGridViewCell = GetNeighbor(currentCell:=currentCell, direction:=Enumdirectrion.right)
        Dim bottom As DataGridViewCell = GetNeighbor(currentCell:=currentCell, direction:=Enumdirectrion.bottom)
        Dim left As DataGridViewCell = GetNeighbor(currentCell:=currentCell, direction:=Enumdirectrion.left)

        If top IsNot Nothing AndAlso top.Value.ToString() = "" Then Return top
        If right IsNot Nothing AndAlso right.Value.ToString() = "" Then Return right
        If bottom IsNot Nothing AndAlso bottom.Value.ToString() = "" Then Return bottom
        If left IsNot Nothing AndAlso left.Value.ToString() = "" Then Return left

        Return Nothing

    End Function

    Sub ValidateTable()
        If timer IsNot Nothing AndAlso Not timer.IsRunning Then
            If wrLock Is Nothing Then
                wrLock = New IO.StreamWriter(IO.Path.Combine(usersFolder, $"{MyUseName}-{buoSequence.Count}.lock"))
            Else
                Try
                    wrLock.Close()
                    GC.Collect()
                    GC.WaitForPendingFinalizers()
                Catch ex As Exception
                End Try
                wrLock = New IO.StreamWriter(IO.Path.Combine(usersFolder, $"{MyUseName}-{buoSequence.Count}.lock"))
            End If
            timer.Start()
        End If
        If timer IsNot Nothing AndAlso IsvalidOrBuoNa() Then
            timer.Stop()
            Dim seconds = timer.Elapsed.TotalSeconds.ToString("F2")
            SaveYungScore(seconds:=seconds)
            BackupLahatNgFiles()
            Dim congratsMsg = $"✤ You Win! {buoSequence.Count} by {buoSequence.Count} {vbLf}Time: {seconds} seconds ✤{vbLf}{vbLf}Enter you name below"
            MessageBox.Show(congratsMsg)
            timer = Nothing
            nabalasaNa = False
        End If
    End Sub
    Dim pro As Boolean = False

    Sub SaveYungScore(seconds As String)
        ' save sa file yung socre nya. mag compound lang yung previus history
        Dim fsc = GetSettingsByUsernameFromStartUpPath(MyUseName)
        Dim aa = fsc.GetSettings()
        If aa Is Nothing Then ' currupted file if nothing returns. 
            If TryGetTheBackupFile(userName:=MyUseName, destinationPath:=fsc.path) Then ' try i retrieve galing sa local
                fsc = GetSettingsByUsernameFromStartUpPath(MyUseName)
                aa = fsc.GetSettings()
            Else ' kung hindi na retrieve delete nalang yung file at create ng panibago. RESET yung scores
                Try
                    IO.File.Delete(fsc.path)
                    fsc = GetSettingsByUsernameFromStartUpPath(MyUseName)
                    aa = fsc.GetSettings()
                Catch ex As Exception
                End Try
            End If
        End If
        aa.Name = MyUseName
        aa.Scores.Add(New ScoreHistory.ScoresClass() With {
            .Size = buoSequence.Count,
            .TimeAsSeconds = seconds,
            ._Date = Date.Now()
        })
        fsc.SetSettings(aa)
    End Sub

    Function TryGetTheBackupFile(userName As String, destinationPath As String) As Boolean
        If Not IO.Directory.Exists(bakcupFolder) Then
            MkDir(bakcupFolder)
            Return False
        Else
            Dim fileNameBackup As String = IO.Path.Combine(bakcupFolder, userName & ".puzzle")
            If IO.File.Exists(fileNameBackup) Then
                Dim aa = GetSettingsByPath(fileNameBackup)
                If aa.GetSettings() Is Nothing Then ' kapang nothing corrupt yung backup file
                    Try : IO.File.Delete(fileNameBackup) : Catch : End Try
                    Return False
                Else
                    Try : IO.File.Copy(aa.path, destinationPath, True) : Catch : End Try
                    Return True
                End If
            Else
                Return False
            End If
        End If
    End Function

    Sub BackupLahatNgFiles()
        Dim puzzleFiles() As String = IO.Directory.GetFiles(scoresFolder, "*.puzzle")
        For Each filePath As String In puzzleFiles
            Dim fileName As String = IO.Path.GetFileName(filePath)
            Dim aaa = GetSettingsByPath(filePath)
            If aaa.GetSettings() IsNot Nothing Then ' ensure na hindi corrupt ang file
                Dim fileNameWitExt As String = IO.Path.GetFileName(fileName)
                Dim destination As String = IO.Path.Combine(bakcupFolder, fileNameWitExt)
                Try : IO.File.Copy(aaa.path, destination, True) : Catch : End Try
            End If
        Next
    End Sub

    Function GetSettingsByUsernameFromStartUpPath(userName As String) As FileSettingsCreator2(Of ScoreHistory)
        Dim aaa = IO.Path.Combine(scoresFolder, userName & ".puzzle")
        Dim fsc As New FileSettingsCreator2(Of ScoreHistory)(aaa, New ScoreHistory())
        Return fsc
    End Function

    Public Shared Function GetSettingsByPath(path As String) As FileSettingsCreator2(Of ScoreHistory)
        Dim fsc As New FileSettingsCreator2(Of ScoreHistory)(path, New ScoreHistory())
        Return fsc
    End Function

    Dim lastForBuo As Integer = -1
    Function IsvalidOrBuoNa() As Boolean
        Dim res As Boolean = True
        Dim currentRowIndexForBuo As Integer = -1
        For i As Integer = 0 To buoSequence.Count - 1
            Dim _exit As Boolean = False
            For c As Integer = 0 To buoSequence(i).Count - 1
                Dim cellLetter As String = DataGridView1.Item(c, i).Value.ToString()
                Dim bouLetter As String = buoSequence(i)(c)
                If cellLetter <> bouLetter Then
                    res = False
                    _exit = True
                    currentRowIndexForBuo = i
                    Exit For
                End If
            Next
            If _exit Then
                Exit For
            End If
        Next
        If currentRowIndexForBuo >= 0 And lastForBuo <> currentRowIndexForBuo Then
            Dim aaasd = buoSequence(currentRowIndexForBuo)
            Fn.FastSearchInGrid(mgaHahanapin:=buoSequence(currentRowIndexForBuo), DataGridView1:=DataGridView1)
            lastForBuo = currentRowIndexForBuo
        ElseIf res Then
            Fn.FastSearchInGrid(mgaHahanapin:=New List(Of String), DataGridView1:=DataGridView1)
        End If
        Return res
    End Function

    Function FindTheEmptyCell() As DataGridViewCell
        Dim emptyCel As DataGridViewCell = Nothing
        For Each row As DataGridViewRow In DataGridView1.Rows
            Dim out As Boolean = False
            For Each cell As DataGridViewCell In row.Cells
                If cell.Value.ToString() = "" Then
                    emptyCel = cell
                    out = True
                    Exit For
                End If
            Next
            If out Then
                Exit For
            End If
        Next
        Return emptyCel
    End Function

    Sub RandomizeDatagrid()
        DataGridView1.CurrentCell = Nothing
        Dim emptyCell = FindTheEmptyCell()
        If emptyCell Is Nothing Then
            MsgBox("Cannot randomize table when there is no empty cell")
            Exit Sub
        End If
        Dim rand As New Random()
        Dim max = Fn.GetValueFromNumber(buoSequence.Count)
        For i As Integer = 0 To max
            Dim randomNumber As Integer = rand.Next(1, 5)
            Dim randomCel As DataGridViewCell = Nothing
            Select Case randomNumber
                Case 1
                    randomCel = GetNeighbor(emptyCell, Enumdirectrion.top)
                Case 2
                    randomCel = GetNeighbor(emptyCell, Enumdirectrion.right)
                Case 3
                    randomCel = GetNeighbor(emptyCell, Enumdirectrion.bottom)
                Case 4
                    randomCel = GetNeighbor(emptyCell, Enumdirectrion.left)
            End Select
            If randomCel IsNot Nothing Then
                'Dim randomCellValue As String = randomCel.Value.ToString()
                'Dim emptyCellValue As String = emptyCell.Value.ToString()
                'randomCel.Value = emptyCellValue
                'emptyCell.Value = randomCellValue

                SwapTwoCells(randomCel, emptyCell)

                emptyCell = randomCel
                'Threading.Thread.Sleep(100)
            Else
                i = i + 1
            End If
            Application.DoEvents()
        Next
        DataGridView1.CurrentCell = emptyCell
    End Sub



    Sub SwapTwoCells(cell1 As DataGridViewCell, cell2 As DataGridViewCell)
        ' 1. I-swap ang mga VALUES (Laman na Text)
        Dim randomCellValue As String = If(cell1.Value?.ToString(), "")
        Dim emptyCellValue As String = If(cell2.Value?.ToString(), "")
        cell1.Value = emptyCellValue
        cell2.Value = randomCellValue

        ' 2. I-swap ang mga BACKGROUND COLORS
        Dim cell1Color As Color = cell1.Style.BackColor
        Dim cell2Color As Color = cell2.Style.BackColor
        cell1.Style.BackColor = cell2Color
        cell2.Style.BackColor = cell1Color
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not nabalasaNa Then
            DrawToBoard()
            nabalasaNa = True
            timer = New Stopwatch
            Enabled = False
            RandomizeDatagrid()
            DataGridView1.Focus()
            IsvalidOrBuoNa()
            Enabled = True
        End If
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If timer IsNot Nothing Then
            Button5.Text = "Time: " & timer.Elapsed.TotalSeconds.ToString("F2")
        Else
            Button5.Text = "Time: "
        End If
        Dim stopFile As String = IO.Path.Combine(Application.StartupPath, "pazel pazell.dll")

        If IO.File.Exists(stopFile) Then
            Application.Exit()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim buongText As String = ""
        ' 2. I-loop ang bawat row sa buoSequence
        For Each row As List(Of String) In buoSequence
            ' Gumawa ng pansamantalang listahan para sa naka-format na mga letters
            Dim formattedRow As New List(Of String)

            ' I-loop ang bawat letter sa kasalukuyang row
            For Each letter As String In row
                ' Siguraduhing may minimum na 4 characters (lalagyan ng spaces sa kanan kung kulang)
                formattedRow.Add(letter.PadRight(4))
            Next

            ' Pagsamahin ang mga naka-format na letters at magdagdag ng NewLine
            buongText &= String.Join("", formattedRow) & Environment.NewLine
        Next
        Dim guide As New Guide(buongText)
        guide.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim i As String = InputBox("Please enter a name. No special characters.", "Rangking", MyUseName)
        i = i.Trim()
        While i.Contains("  ")
            i = i.Replace("  ", " ")
        End While
        Dim isValid As Boolean = True
        For Each ch As Char In i
            If Not Fn.lettersAndNumbersToUper.Contains(ch.ToString().ToUpper()) Then
                isValid = False
                Exit For
            End If
        Next
        If i <> "" And isValid Then
            MyUseName = i
            Button4.Text = "Name: " & i
        Else
            MsgBox("Please enter a valid name")
            Button4.PerformClick()
        End If
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        If MyUseName = "" Then
            Button4.PerformClick()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim rangkins As New Rangking
        If timer IsNot Nothing Then
            timer.Stop()
        End If
        rangkins.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If timer IsNot Nothing Then
            timer.Stop()
        End If
    End Sub

    Private Sub DataGridView1_CurrentCellChanged(sender As Object, e As EventArgs) Handles DataGridView1.CurrentCellChanged
        If pro Then Exit Sub
        pro = True
        Dim cell = DataGridView1.CurrentCell
        If cell IsNot Nothing Then
            Dim value = cell.Value.ToString
            If value <> "" Then
                Dim neighbor As DataGridViewCell = GetBlankNeighBorCell(cell)
                If neighbor IsNot Nothing Then
                    Dim celValue As String = cell.Value.ToString()
                    Dim neighborValue As String = neighbor.Value.ToString()
                    SwapTwoCells(cell, neighbor)
                    ValidateTable()
                    Application.DoEvents()
                Else
                    Dim emptCell As DataGridViewCell = FindTheEmptyCell()
                    If emptCell IsNot Nothing Then
                        Try : DataGridView1.CurrentCell = emptCell : Catch : End Try
                    End If
                End If
            Else
                ''
            End If
        End If
        pro = False
    End Sub

    Property MyUseName As String
        Get
            If IO.File.Exists(fileUserName) Then
                Dim name As String = IO.File.ReadAllText(fileUserName)
                If Fn.GetBannedNamesToLower.Contains(name.ToLower()) Then
                    Dim forResetPuzzle As String = IO.Path.Combine(bakcupFolder, $"{name}.donotDeleteMawawalaScoresMo.reset")
                    If Not IO.File.Exists(forResetPuzzle) Then
                        'Dim file As String = IO.Path
                        Dim bakup = IO.Path.Combine(bakcupFolder, $"{name}.puzzle")
                        Dim scoreFIle = IO.Path.Combine(scoresFolder, $"{name}.puzzle")
                        Try : IO.File.Delete(bakup) : Catch : End Try
                        Try : IO.File.Delete(scoreFIle) : Catch : End Try
                        Using wr As New IO.StreamWriter(forResetPuzzle)
                        End Using
                        Return name
                    End If
                End If
                Return name
            Else
                Using w As New IO.StreamWriter(fileUserName)
                End Using
                Return ""
            End If
        End Get
        Set(value As String)
            Using w As New IO.StreamWriter(fileUserName)
                w.Write(value)
            End Using
        End Set
    End Property

End Class
