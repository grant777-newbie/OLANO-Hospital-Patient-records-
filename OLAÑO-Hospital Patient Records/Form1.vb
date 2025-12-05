Imports System.Data
Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form1

    Dim conn As MySqlConnection
    Dim connString As String =
        "server=localhost; userid=root; password=root; database=hospital_db;"

    '---------- LOAD GRID ----------
    Private Sub LoadPatients()
        Try
            Using cn As New MySqlConnection(connString)
                cn.Open()
                Dim sql As String =
                    "SELECT id, name, age, diagnosis, room_number FROM patients"
                Dim da As New MySqlDataAdapter(sql, cn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvPatients.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadPatients()
    End Sub

    '---------- CONNECT BUTTON ----------
    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        Try
            conn = New MySqlConnection(connString)
            conn.Open()
            MessageBox.Show("Connected to MySQL.")
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '---------- ADD ----------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtName.Text = "" Or txtAge.Text = "" Or txtDiagnosis.Text = "" Or txtRoom.Text = "" Then
            MessageBox.Show("Fill all fields.")
            Exit Sub
        End If
        Try
            Using cn As New MySqlConnection(connString)
                cn.Open()
                Dim sql As String =
                    "INSERT INTO patients (name, age, diagnosis, room_number) " &
                    "VALUES (@name, @age, @diagnosis, @room)"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@name", txtName.Text)
                    cmd.Parameters.AddWithValue("@age", CInt(txtAge.Text))
                    cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@room", CInt(txtRoom.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadPatients()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '---------- EDIT ----------
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If txtID.Text = "" Then
            MessageBox.Show("Select a record first.")
            Exit Sub
        End If

        Try
            Using cn As New MySqlConnection(connString)
                cn.Open()
                Dim sql As String =
                    "UPDATE patients SET name=@name, age=@age, diagnosis=@diagnosis, " &
                    "room_number=@room WHERE id=@id"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))
                    cmd.Parameters.AddWithValue("@name", txtName.Text)
                    cmd.Parameters.AddWithValue("@age", CInt(txtAge.Text))
                    cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@room", CInt(txtRoom.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadPatients()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '---------- DELETE ----------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtID.Text = "" Then
            MessageBox.Show("Select a record first.")
            Exit Sub
        End If

        If MessageBox.Show("Delete record?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            Using cn As New MySqlConnection(connString)
                cn.Open()
                Dim sql As String = "DELETE FROM patients WHERE id=@id"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadPatients()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '---------- CLICK ROW TO FILL TEXTBOXES ----------
    Private Sub dgvPatients_CellClick(sender As Object,
                                      e As DataGridViewCellEventArgs) _
                                      Handles dgvPatients.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvPatients.Rows(e.RowIndex)
            txtID.Text = row.Cells("id").Value.ToString()
            txtName.Text = row.Cells("name").Value.ToString()
            txtAge.Text = row.Cells("age").Value.ToString()
            txtDiagnosis.Text = row.Cells("diagnosis").Value.ToString()
            txtRoom.Text = row.Cells("room_number").Value.ToString()
        End If
    End Sub


End Class
