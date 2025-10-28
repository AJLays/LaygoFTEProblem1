Public Class Form1

    
    Dim artworks As New List(Of Tuple(Of String, String, Decimal, String))

    Private Sub Add_Click(sender As Object, e As EventArgs) Handles Add.Click
        Try
            Dim title As String = TextBox3.Text
            Dim artist As String = TextBox2.Text
            Dim price As Decimal = CDec(TextBox1.Text)
            Dim category As String = ComboBox.Text


            If title = "" Or artist = "" Or category = "" Then
                MessageBox.Show("Please fill out all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            artworks.Add(Tuple.Create(title, artist, price, category))


            ListBox1.Items.Add($"{title} - {artist} - {category} - ₱{price:N2}")

            TextBox3.Clear()
            TextBox2.Clear()
            TextBox1.Clear()
            ComboBox.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Invalid input. Please check your entries.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles Analyze.Click
        If artworks.Count = 0 Then
            MessageBox.Show("No artworks to analyze.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        Dim totalArtworks = artworks.Count
        Dim avgPrice = artworks.Average(Function(a) a.Item3)
        Dim highest = artworks.OrderByDescending(Function(a) a.Item3).First()
        Dim lowest = artworks.OrderBy(Function(a) a.Item3).First()


        Dim categoryCounts = artworks.GroupBy(Function(a) a.Item4) _
                                     .Select(Function(g) $"{g.Key}: {g.Count()}") _
                                     .ToList()


        ListBox1.Text = $"Total Artworks: {totalArtworks}" & vbCrLf &
                          $"Average Price: ₱{avgPrice:N2}" & vbCrLf &
                          $"Highest Priced Artwork: ""{highest.Item1}"" by {highest.Item2}" & vbCrLf &
                          $"Lowest Priced Artwork: ""{lowest.Item1}"" by {lowest.Item2}" & vbCrLf &
                          $"Category Breakdown: {String.Join(", ", categoryCounts)}"
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles Clear.Click
        artworks.Clear()
        ListBox1.Items.Clear()
        TextBox3.Clear()
        TextBox2.Clear()
        TextBox1.Clear()
        ComboBox.SelectedIndex = -1
    End Sub

End Class
