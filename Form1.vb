Imports System.Data.OleDb
Public Class Form1
    Private loggedin As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        checklogin()

        RichTextBox1.SelectionFont = New Font("Tahoma", 8, FontStyle.Regular)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("Hulk ITXX-01 : " + vbCrLf + "12.08.2022 | 12:45" + vbCrLf)
        RichTextBox1.SelectionFont = New Font("Tahoma", 10, FontStyle.Bold)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("Lunch today ?" + vbCrLf + vbCrLf)

        RichTextBox1.SelectionFont = New Font("Tahoma", 8, FontStyle.Regular)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("Hellcat ITXX-07 : " + vbCrLf + "12.08.2022 | 12:49" + vbCrLf)
        RichTextBox1.SelectionFont = New Font("Tahoma", 10, FontStyle.Bold)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("Sorry, I cant today, tomorrow?" + vbCrLf + vbCrLf)

        RichTextBox1.SelectionFont = New Font("Tahoma", 8, FontStyle.Regular)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("Ironman ITXX-04 : " + vbCrLf + "12.08.2022 | 12:56" + vbCrLf)
        RichTextBox1.SelectionFont = New Font("Tahoma", 10, FontStyle.Bold)
        RichTextBox1.SelectionColor = System.Drawing.Color.Black
        RichTextBox1.AppendText("I'm coming too!" + vbCrLf + vbCrLf)

    End Sub
    Private Sub checklogin()
        If loggedin = False Then
            TabControl1.Hide()
            GroupBox1.Hide()
            GroupBox3.Show()
            Label3.Text = "Not logged in"
            Label3.ForeColor = Color.Red
            Button3.Hide()
        Else
            TabControl1.Show()
            GroupBox1.Show()
            GroupBox3.Hide()
            Label3.Text = "Logged in"
            Label3.ForeColor = Color.Green
            Button3.Show()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim employeecode As String
        Dim password As String
        Dim correctemployeecode As String
        Dim correctpassword As String

        employeecode = TextBox1.Text
        password = TextBox2.Text
        correctemployeecode = "ITXX-01"
        correctpassword = "umbrella"

        If employeecode = correctemployeecode AndAlso password = correctpassword Then
            loggedin = True
            'MessageBox.Show("Login successful!")
            checklogin()
        Else
            loggedin = False
            MessageBox.Show("Login unsuccessful!")
            checklogin()
        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        loggedin = False
        TextBox1.Text = ""
        TextBox2.Text = ""
        checklogin()

    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged

        If TabControl1.SelectedTab Is TabPage2 Then
            DataGridView1.Rows.Clear()
            DataGridView1.Rows.Add("TCL#01", "Progenitor Virus", "12.02.2022", "ITXX-01", "16", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#02", "T-Virus", "12.02.2022", "ITXX-03", "4", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#03", "T-Veronica Virus", "12.02.2022", "ITXX-07", "1", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#04", "Uroboros", "12.02.2022", "ITXX-02", "34", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#05", "G-Virus", "12.02.2022", "ITXX-01", "67", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#06", "T-JCCC203", "12.02.2022", "ITXX-05", "32", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#07", "C-Virus", "12.02.2022", "ITXX-09", "9", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#08", "Prototype Virus", "12.02.2022", "ITXX-03", "12", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#09", "T-Abyss Virus", "12.02.2022", "ITXX-04", "32", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#10", "Las Plagas", "12.02.2022", "ITXX-06", "64", "06.12.2023", "Edit", "Delete")
            DataGridView1.Rows.Add("TCL#11", "A-Virus", "12.02.2022", "ITXX-09", "11", "06.12.2023", "Edit", "Delete")
        End If

        If TabControl1.SelectedTab Is TabPage3 Then
            ListView1.Items.Clear()
            Dim LVI As ListViewItem

            LVI = New ListViewItem
            LVI.Text = "12.03.2024"
            LVI.SubItems.Add("ITXX-01")
            LVI.SubItems.Add("Successful")
            ListView1.Items.Add(LVI)

            LVI = New ListViewItem
            LVI.Text = "09.08.2024"
            LVI.SubItems.Add("ITXX-09")
            LVI.SubItems.Add("Successful")
            ListView1.Items.Add(LVI)

            LVI = New ListViewItem
            LVI.Text = "28.04.2024"
            LVI.SubItems.Add("ITXX-08")
            LVI.SubItems.Add("Successful")
            ListView1.Items.Add(LVI)

        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

End Class
