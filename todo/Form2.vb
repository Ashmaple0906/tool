Imports System.Drawing
Imports System.Windows.Forms

Public Class Form2
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AutoScaleMode = AutoScaleMode.None
        Font = New Font("メイリオ", 12)
        TextBox1.Height = 25
        Button1.Height = TextBox1.Height

        With dgv1
            .AllowUserToAddRows = False
            .DefaultCellStyle.SelectionBackColor = Color.White
            .RowHeadersVisible = False
            .RowTemplate.Height = 40

            Dim col0 As New DataGridViewCheckBoxColumn
            col0.Name = "col0"
            col0.HeaderText = ""
            col0.Width = 60
            .Columns.Add(col0)

            Dim col1 As New DataGridViewTextBoxColumn
            col1.Name = "col1"
            col1.HeaderText = "Todo一覧"
            col1.MinimumWidth = 200
            col1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns.Add(col1)

            Dim col2 As New DataGridViewImageColumn
            col2.Name = "col2"
            col2.HeaderText = "削除"
            Dim original As New Bitmap("C:\開発\todo\todo\OIP.jpg")
            ' リサイズした画像を作成
            Dim resized As New Bitmap(original, 35, 25)
            col2.Image = resized
            col2.Width = 60
            .Columns.Add(col2)

        End With



    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        dgv1.Rows.Add()

        Dim i As Integer = dgv1.Rows.Count - 1

        dgv1.Rows(i).Cells(0).Value = False
        dgv1.Rows(i).Cells(1).Value = TextBox1.Text
    End Sub

    Private Sub dgv1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv1.CellContentClick
        If e.ColumnIndex = 2 Then
            dgv1.Rows.RemoveAt(e.RowIndex)
        End If
    End Sub
End Class