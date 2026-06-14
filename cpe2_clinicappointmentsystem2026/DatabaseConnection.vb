Imports MySql.Data.MySqlClient

Module DatabaseConnection

    Public conn As MySqlConnection

    Public Sub Connect()

        If conn Is Nothing Then
            conn = New MySqlConnection(
            "server=localhost;userid=root;password=;database=cpe2_clinicappointmentsystem2026")
        End If

        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If

    End Sub

End Module