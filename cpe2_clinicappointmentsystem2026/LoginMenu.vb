Imports MySql.Data.MySqlClient

Public Class LoginMenu

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim reader As MySqlDataReader = Nothing
        Try
            Connect()
            Dim cmd As New MySqlCommand(
            "SELECT user_id, full_name, patient_id, doctor_id 
             FROM users 
             WHERE BINARY username=@u AND BINARY password=@p", conn)

            cmd.Parameters.AddWithValue("@u", txtUsername.Text)
            cmd.Parameters.AddWithValue("@p", txtPassword.Text)

            reader = cmd.ExecuteReader()

            If reader.Read() Then
                Session.CurrentUserID = reader("user_id")
                Session.CurrentName = reader("full_name").ToString
                Dim hasPatient As Boolean = Not IsDBNull(reader("patient_id"))
                Dim hasDoctor As Boolean = Not IsDBNull(reader("doctor_id"))
                If hasPatient Then
                    Session.CurrentPatientID = reader("patient_id")
                End If
                If hasDoctor Then
                    Session.CurrentDoctorID = reader("doctor_id")
                End If
                reader.Close()

                'ROLE DETERMINATION
                If hasDoctor And hasPatient Then
                    Session.CurrentRole = "admin"
                    Dim f As New MainMenu
                    f.Show()
                ElseIf hasDoctor Then
                    Session.CurrentRole = "doctor"
                    Dim f As New DoctorsForm
                    f.Show()
                ElseIf hasPatient Then
                    Session.CurrentRole = "patient"
                    Dim f As New PatientsForm
                    f.Show()
                Else
                    MessageBox.Show("Account is not linked to a doctor or patient profile.")
                End If
                Me.Hide()
            Else
                reader.Close()
                MessageBox.Show("Invalid username or password. Capitalization Sensitive.")
            End If

        Catch ex As Exception
            If reader IsNot Nothing Then reader.Close()
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnCreateUser_Click(sender As Object, e As EventArgs) Handles btnCreateUser.Click
        Dim f As New CreateUserForm
        f.Show()
    End Sub

    Private Sub LoginMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class