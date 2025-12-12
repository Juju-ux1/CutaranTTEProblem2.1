Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form1

    Dim conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbGenre.Items.Add("Pop")
        cmbGenre.Items.Add("Rock")
        cmbGenre.Items.Add("Jazz")
        cmbGenre.Items.Add("Hip-Hop")
        cmbGenre.Items.Add("Classical")
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles BtnLoad.Click
        LoadTracks()
    End Sub

    Private Sub LoadTracks()
        Try
            Dim query As String = "SELECT id, title, artist, genre, duration FROM tracks_tbl WHERE is_deleted = 0"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvTracks.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If Not IsNumeric(TxtDuration.Text) Or Val(TxtDuration.Text) <= 0 Then
            MessageBox.Show("Duration must be a positive number.")
            Exit Sub
        End If

        Dim query As String = "INSERT INTO musicstudio_db.tracks_tbl  
                          (id, title, artist, genre, duration, is_deleted) VALUES 
                          (@id, @title, @artist, @genre, @duration, @is_deleted);"

        Try
            conn.Open()
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", DBNull.Value)

            cmd.Parameters.AddWithValue("@title", TxtTitle.Text)
            cmd.Parameters.AddWithValue("@artist", TxtArtist.Text)
            cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
            cmd.Parameters.AddWithValue("@duration", TxtDuration.Text)

            cmd.Parameters.AddWithValue("@is_deleted", 0)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Track added successfully!")

        Catch ex As Exception
            MessageBox.Show("Error adding record: " & ex.Message)
        Finally
            conn.Close()
            LoadTracks()
        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvTracks.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a row to update.")
            Exit Sub
        End If

        Dim id As Integer = dgvTracks.SelectedRows(0).Cells("id").Value

        Try
            conn.Open()
            Dim query As String = "UPDATE tracks_tbl SET 
                                    title=@title, 
                                    artist=@artist, 
                                    genre=@genre, 
                                    duration=@duration
                                   WHERE id=@id"

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@title", TxtTitle.Text)
            cmd.Parameters.AddWithValue("@artist", TxtArtist.Text)
            cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
            cmd.Parameters.AddWithValue("@duration", TxtDuration.Text)
            cmd.Parameters.AddWithValue("@id", id)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Track updated successfully!")

        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message)
        Finally
            conn.Close()
            LoadTracks()
        End Try

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click

        If dgvTracks.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a row to delete.")
            Exit Sub
        End If

        Dim id As Integer = dgvTracks.SelectedRows(0).Cells("id").Value

        Try
            conn.Open()
            Dim query As String = "UPDATE tracks_tbl SET is_deleted = 1 WHERE id=@id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Track deleted.")

        Catch ex As Exception
            MessageBox.Show("Error deleting: " & ex.Message)
        Finally
            conn.Close()
            LoadTracks()
        End Try

    End Sub

    Private Sub dgvTracks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTracks.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTracks.Rows(e.RowIndex)
            TxtTitle.Text = row.Cells("title").Value.ToString()
            TxtArtist.Text = row.Cells("artist").Value.ToString()
            cmbGenre.Text = row.Cells("genre").Value.ToString()
            TxtDuration.Text = row.Cells("duration").Value.ToString()
        End If
    End Sub

End Class
