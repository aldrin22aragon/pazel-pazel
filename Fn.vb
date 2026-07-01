Imports System.Reflection
Imports System.Windows

Public Class Fn

    Public Const lettersAndNumbersToUper As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 "
    Shared Function GetLetterFromNumber(num As Integer) As String
        Dim result As String = ""

        ' Mag-loop hangga't mas malaki sa 0 ang numero
        While num > 0
            ' Kuhanin ang remainder (modulo 26) matapos ibawas ang 1 (dahil 1-based ang sequence natin)
            Dim remainder As Integer = (num - 1) Mod 26

            ' I-convert ang remainder papuntang Character (65 ang ASCII code ng 'A')
            result = Chr(65 + remainder) & result

            ' I-update ang numero para sa susunod na digit sa kaliwa
            num = (num - 1) \ 26
        End While

        Return result
    End Function

    'Shared Function GetValueFromNumber(num As Integer) As Integer
    '    ' Ibawas ang 3 sa input, saka i-multiply sa 1000
    '    Return (num - 3) * 1000
    'End Function
    Shared Function GetValueFromNumber(num As Integer) As Integer
        ' Nagsisimula sa 1000, at nagdaragdag ng 500 kada taas ng numero mula sa 3
        Return 1000 + (num - 3) * 500
    End Function

    Shared Function KumuhaNgColor() As Color()
        ' 1. Itakda kung ilang default colors ang kailangan
        Dim bilangNgKulay As Integer = 20
        Dim mgaKulay(bilangNgKulay - 1) As Color

        ' 2. Kuhanin ang lahat ng public at static properties mula sa Color class
        Dim properties() As PropertyInfo = GetType(Color).GetProperties(BindingFlags.Public Or BindingFlags.Static)

        ' 3. Punuin ang array gamit ang mga default colors
        Dim index As Integer = 0
        For Each prop As PropertyInfo In properties
            ' Siguraduhin na ang property ay isang Color talaga
            If prop.PropertyType = GetType(Color) Then
                ' Kuhanin ang mismong Color object gamit ang pangalan nito (e.g., Color.Red, Color.Blue)
                Dim defaultColor As Color = CType(prop.GetValue(Nothing, Nothing), Color)

                ' LAKTAWAN ang mga kulay na Transparent, masyadong madidilim, o walang kulay 
                ' para siguradong maganda tingnan sa DataGridView mo
                If defaultColor <> Color.Transparent AndAlso defaultColor.A > 0 Then
                    mgaKulay(index) = defaultColor
                    index += 1
                End If
            End If

            ' Huminto kapag nakapuno na ng saktong bilang (halimbawa: 20)
            If index >= bilangNgKulay Then Exit For
        Next
        Return mgaKulay
    End Function

    Shared Function KumuhaNgRandomColor() As Color()
        ' 1. Itakda kung ilang kulay ang kailangan (Halimbawa: 20)
        Dim bilangNgKulay As Integer = 20

        ' 2. I-declare ang Array ng Color gamit ang saktong sukat
        Dim mgaKulay(bilangNgKulay - 1) As Color

        ' 3. Gumawa ng Random instance para sa pagpili ng kulay
        Dim rand As New Random()

        ' 4. Punuin ang array gamit ang loop
        For i As Integer = 0 To bilangNgKulay - 1
            ' Nilalagyan natin ng range na 180 hanggang 255 ang RGB (Red, Green, Blue)
            ' para maging Pastel o Light Colors ang lumabas, nang sa gayon ay madaling mabasa ang mga letters sa grid.
            Dim r As Integer = rand.Next(180, 256)
            Dim g As Integer = rand.Next(180, 256)
            Dim b As Integer = rand.Next(180, 256)

            ' I-save ang kulay sa kasalukuyang posisyon sa array
            mgaKulay(i) = Color.FromArgb(r, g, b)
        Next
        Return mgaKulay
    End Function
    Shared Function GetBannedNamesToLower() As List(Of String)
        Return New List(Of String) From {
            "gwyne",
            "marc",
            "aldrin aragon",
            "aldrin",
            "harvs"
        }
    End Function

    Shared Function GetAsciiArt(input As String) As String
        ' 1. I-declare ang dictionary na maglalaman ng ASCII lines bawat character
        Dim asciiGrid As New Dictionary(Of Char, String())

        ' 2. I-define ang ASCII Art para sa bawat letter (5 lines ang taas)
        asciiGrid("A"c) = {"  A  ", " A A ", "AAAAA", "A   A", "A   A"}
        asciiGrid("B"c) = {"BBBB ", "B   B", "BBBB ", "B   B", "BBBB "}
        asciiGrid("C"c) = {" CCCC", "C    ", "C    ", "C    ", " CCCC"}
        asciiGrid("D"c) = {"DDDD ", "D   D", "D   D", "D   D", "DDDD "}
        asciiGrid("E"c) = {"EEEEE", "E    ", "EEE  ", "E    ", "EEEEE"}
        asciiGrid("F"c) = {"EEEEE", "F    ", "FFF  ", "F    ", "F    "}
        asciiGrid("G"c) = {" GGGG", "G    ", "G  GG", "G   G", " GGGG"}
        asciiGrid("H"c) = {"H   H", "H   H", "HHHHH", "H   H", "H   H"}
        asciiGrid("I"c) = {"IIIII", "  I  ", "  I  ", "  I  ", "IIIII"}
        asciiGrid("J"c) = {"JJJJJ", "    J", "    J", "J   J", " JJJ "}
        asciiGrid("K"c) = {"K   K", "K  K ", "KKK  ", "K  K ", "K   K"}
        asciiGrid("L"c) = {"L    ", "L    ", "L    ", "L    ", "LLLLL"}
        asciiGrid("M"c) = {"M   M", "MM MM", "M M M", "M   M", "M   M"}
        asciiGrid("N"c) = {"N   N", "NN  N", "N N N", "N  NN", "N   N"}
        asciiGrid("O"c) = {" OOO ", "O   O", "O   O", "O   O", " OOO "}
        asciiGrid("P"c) = {"PPPP ", "P   P", "PPPP ", "P    ", "P    "}
        asciiGrid("Q"c) = {" QOO ", "O   O", "O   O", "O  Q ", " OOQQ"}
        asciiGrid("R"c) = {"RRRR ", "R   R", "RRRR ", "R  R ", "R   R"}
        asciiGrid("S"c) = {" SSSS", "S    ", " SSS ", "    S", "SSSS "}
        asciiGrid("T"c) = {"TTTTT", "  T  ", "  T  ", "  T  ", "  T  "}
        asciiGrid("U"c) = {"U   U", "U   U", "U   U", "U   U", " UUU "}
        asciiGrid("V"c) = {"V   V", "V   V", "V   V", " V V ", "  V  "}
        asciiGrid("W"c) = {"W   W", "W   W", "W W W", "WW WW", "W   W"}
        asciiGrid("X"c) = {"X   X", " X X ", "  X  ", " X X ", "X   X"}
        asciiGrid("Y"c) = {"Y   Y", " Y Y ", "  Y  ", "  Y  ", "  Y  "}
        asciiGrid("Z"c) = {"ZZZZZ", "   Z ", "  Z  ", " Z   ", "ZZZZZ"}

        ' Mga Numero (0-9)
        asciiGrid("0"c) = {" 000 ", "0   0", "0   0", "0   0", " 000 "}
        asciiGrid("1"c) = {"  1  ", " 11  ", "  1  ", "  1  ", "11111"}
        asciiGrid("2"c) = {" 222 ", "2   2", "   2 ", "  2  ", "22222"}
        asciiGrid("3"c) = {"3333 ", "    3", " 333 ", "    3", "3333 "}
        asciiGrid("4"c) = {"4  4 ", "4  4 ", "44444", "   4 ", "   4 "}
        asciiGrid("5"c) = {"55555", "5    ", "5555 ", "    5", "5555 "}
        asciiGrid("6"c) = {" 666 ", "6    ", "6666 ", "6   6", " 666 "}
        asciiGrid("7"c) = {"77777", "   7 ", "  7  ", " 7   ", "7    "}
        asciiGrid("8"c) = {" 888 ", "8   8", " 888 ", "8   8", " 888 "}
        asciiGrid("9"c) = {" 999 ", "9   9", " 9999", "    9", " 999 "}
        asciiGrid(" "c) = {"     ", "     ", "     ", "     ", "     "} ' Space character

        ' 3. I-convert ang input sa UPPERCASE para magtugma sa dictionary
        Dim malakingText As String = input.ToUpper()

        ' Gumawa ng array ng strings para sa 5 lines ng output
        Dim outputLines(4) As String

        ' 4. I-loop ang bawat character sa iyong input text
        For Each c As Char In malakingText
            ' I-tsek kung ang character ay nasa dictionary natin
            If asciiGrid.ContainsKey(c) Then
                Dim characterLines() As String = asciiGrid(c)
                ' Isama ang character line-by-line na may dagdag na space sa dulo bilang awtomatikong separator
                For i As Integer = 0 To 4
                    outputLines(i) &= characterLines(i) & "  "
                Next
            End If
        Next

        ' 5. Pagsamahin ang 5 lines gamit ang NewLine para maging isang buong block ng text
        Return String.Join(Environment.NewLine, outputLines)
    End Function
    Shared Function GetAsciiArt2(input As String) As String
        ' 1. I-declare ang dictionary na maglalaman ng ASCII lines bawat karakter
        Dim asciiGrid As New Dictionary(Of Char, String())

        ' 2. I-define ang ASCII Art gamit ang puro Number Sign (#) at Space (5 lines ang taas)
        asciiGrid("A"c) = {"  #  ", " # # ", "#####", "#   #", "#   #"}
        asciiGrid("B"c) = {"#### ", "#   #", "#### ", "#   #", "#### "}
        asciiGrid("C"c) = {" ####", "#    ", "#    ", "#    ", " ####"}
        asciiGrid("D"c) = {"#### ", "#   #", "#   #", "#   #", "#### "}
        asciiGrid("E"c) = {"#####", "#    ", "###  ", "#    ", "#####"}
        asciiGrid("F"c) = {"#####", "#    ", "###  ", "#    ", "#    "}
        asciiGrid("G"c) = {" ####", "#    ", "#  ##", "#   #", " ####"}
        asciiGrid("H"c) = {"#   #", "#   #", "#####", "#   #", "#   #"}
        asciiGrid("I"c) = {"#####", "  #  ", "  #  ", "  #  ", "#####"}
        asciiGrid("J"c) = {"#####", "    #", "    #", "#   #", " ### "}
        asciiGrid("K"c) = {"#   #", "#  # ", "###  ", "#  # ", "#   #"}
        asciiGrid("L"c) = {"#    ", "#    ", "#    ", "#    ", "#####"}
        asciiGrid("M"c) = {"#   #", "## ##", "# # #", "#   #", "#   #"}
        asciiGrid("N"c) = {"#   #", "##  #", "# # #", "#  ##", "#   #"}
        asciiGrid("O"c) = {" ### ", "#   #", "#   #", "#   #", " ### "}
        asciiGrid("P"c) = {"#### ", "#   #", "#### ", "#    ", "#    "}
        asciiGrid("Q"c) = {" ### ", "#   #", "# # #", "#  # ", " ## #"}
        asciiGrid("R"c) = {"#### ", "#   #", "#### ", "#  # ", "#   #"}
        asciiGrid("S"c) = {" ####", "#    ", " ### ", "    #", "#### "}
        asciiGrid("T"c) = {"#####", "  #  ", "  #  ", "  #  ", "  #  "}
        asciiGrid("U"c) = {"#   #", "#   #", "#   #", "#   #", " ### "}
        asciiGrid("V"c) = {"#   #", "#   #", "#   #", " # # ", "  #  "}
        asciiGrid("W"c) = {"#   #", "#   #", "# # #", "## ##", "#   #"}
        asciiGrid("X"c) = {"#   #", " # # ", "  #  ", " # # ", "#   #"}
        asciiGrid("Y"c) = {"#   #", " # # ", "  #  ", "  #  ", "  #  "}
        asciiGrid("Z"c) = {"#####", "   # ", "  #  ", " #   ", "#####"}

        ' Mga Numero (0-9)
        asciiGrid("0"c) = {" ### ", "#   #", "#   #", "#   #", " ### "}
        asciiGrid("1"c) = {"  #  ", " ##  ", "  #  ", "  #  ", "#####"}
        asciiGrid("2"c) = {" ### ", "#   #", "   # ", "  #  ", "#####"}
        asciiGrid("3"c) = {"#### ", "    #", " ### ", "    #", "#### "}
        asciiGrid("4"c) = {"#  # ", "#  # ", "#####", "   # ", "   # "}
        asciiGrid("5"c) = {"#####", "#    ", "#### ", "    #", "#####"}
        asciiGrid("6"c) = {" ### ", "#    ", "#### ", "#   #", " ### "}
        asciiGrid("7"c) = {"#####", "   # ", "  #  ", " #   ", "#    "}
        asciiGrid("8"c) = {" ### ", "#   #", " ### ", "#   #", " ### "}
        asciiGrid("9"c) = {" ### ", "#   #", " ####", "    #", " ### "}
        asciiGrid(" "c) = {"     ", "     ", "     ", "     ", "     "} ' Space character

        ' 3. I-convert ang input sa UPPERCASE para mag-match sa dictionary
        Dim malakingText As String = input.ToUpper()

        ' Gagawa ng array ng strings para sa 5 lines ng output
        Dim outputLines(4) As String

        ' 4. I-loop ang bawat character sa iyong input text
        For Each c As Char In malakingText
            If asciiGrid.ContainsKey(c) Then
                Dim characterLines() As String = asciiGrid(c)
                ' Isama ang character line-by-line na may dagdag na dalawang space sa dulo bilang agwat
                For i As Integer = 0 To 4
                    outputLines(i) &= characterLines(i) & "  "
                Next
            End If
        Next

        ' 5. Pagsamahin ang 5 lines gamit ang NewLine para maging isang buong bloke ng text
        Return String.Join(Environment.NewLine, outputLines)
    End Function


    Shared Sub FastSearchInGrid(mgaHahanapin As List(Of String), DataGridView1 As DataGridView)
        ' 1. Gumawa ng HashSet para sa napakabilis na O(1) lookup ng mga hahanapin
        ' Ginagawa nating UpperCase para maging case-insensitive (hindi sensitibo sa malaki/maliit na letra)
        Dim searchSet As New HashSet(Of String)(mgaHahanapin.Select(Function(s) s.ToUpper()))

        ' 2. Kuhanin agad ang lahat ng text mula sa DataGridView cells papunta sa memory array
        ' Nilalaktawan nito ang mga UI refresh at diretso sa data
        Dim lahatNgCells = DataGridView1.Rows.Cast(Of DataGridViewRow)() _
                            .Where(Function(r) Not r.IsNewRow) _
                            .SelectMany(Function(r) r.Cells.Cast(Of DataGridViewCell)()) _
                            .Select(Function(c) New With {
                                .Text = c.Value?.ToString().ToUpper(),
                                .Cell = c
                            }) _
                            .ToList()

        ' 3. Gawin ang paghahanap sa memory list (Napakabilis nito)
        For Each item In lahatNgCells
            If Not String.IsNullOrEmpty(item.Text) AndAlso searchSet.Contains(item.Text) Then
                ' DITO MO ILAGAY ANG CODE KUNG ANONG GAGAWIN KAPAG NAHANAP
                ' Halimbawa: Kulayan ang nahanap na cell
                item.Cell.Style.BackColor = Color.LightGreen
            Else
                item.Cell.Style.BackColor = Color.Wheat
            End If
        Next

    End Sub
End Class
