Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class CreateUserForm

    Private Function IsValidEmail(email As String) As Boolean
        Dim pattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
        Return Regex.IsMatch(email, pattern)
    End Function

    Private Function IsValidPhone(phone As String) As Boolean
        Dim pattern As String = "^[0-9]{10,11}$"
        Return Regex.IsMatch(phone, pattern)
    End Function


    Private Sub CreateUserForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.Items.Clear()

        cmbRole.Items.Add("patient")
        cmbRole.Items.Add("doctor")

        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub


    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Try

            If txtUsername.Text = "" Or txtPassword.Text = "" Or txtFirstName.Text = "" Or txtLastName.Text = "" Or txtEmail.Text = "" Or txtContact.Text = "" Then
                MessageBox.Show("Please complete all fields.")
                Exit Sub
            End If

            If cmbRole.SelectedIndex = -1 Then
                MessageBox.Show("Please select a role.")
                Exit Sub
            End If

            If Not IsValidEmail(txtEmail.Text) Then
                MessageBox.Show("Invalid email format.")
                Exit Sub
            End If

            If Not IsValidPhone(txtContact.Text) Then
                MessageBox.Show("Contact number must contain only 10–11 digits.")
                Exit Sub
            End If


            Dim role As String = cmbRole.Text

            If role = "doctor" And txtSpecialization.Text.Trim() = "" Then
                MessageBox.Show("Doctor specialization is required.")
                Exit Sub
            End If

            Connect()
            Dim doctorID As Object = DBNull.Value
            Dim patientID As Object = DBNull.Value

            If role = "doctor" Then
                Dim docCmd As New MySqlCommand(
                "INSERT INTO doctors(first_name,last_name,specialization,email,contact_number)
                 VALUES(@f,@l,@s,@e,@c)", conn)

                docCmd.Parameters.AddWithValue("@f", txtFirstName.Text)
                docCmd.Parameters.AddWithValue("@l", txtLastName.Text)
                docCmd.Parameters.AddWithValue("@s", txtSpecialization.Text)
                docCmd.Parameters.AddWithValue("@e", txtEmail.Text)
                docCmd.Parameters.AddWithValue("@c", txtContact.Text)

                docCmd.ExecuteNonQuery()

                doctorID = docCmd.LastInsertedId
            End If

            If role = "patient" Then

                Dim patCmd As New MySqlCommand(
                "INSERT INTO patients(first_name,last_name,email,contact_number)
                 VALUES(@f,@l,@e,@c)", conn)

                patCmd.Parameters.AddWithValue("@f", txtFirstName.Text)
                patCmd.Parameters.AddWithValue("@l", txtLastName.Text)
                patCmd.Parameters.AddWithValue("@e", txtEmail.Text)
                patCmd.Parameters.AddWithValue("@c", txtContact.Text)
                patCmd.ExecuteNonQuery()
                patientID = patCmd.LastInsertedId
            End If

            Dim userCmd As New MySqlCommand(
            "INSERT INTO users(username,password,full_name,role,doctor_id,patient_id)
             VALUES(@u,@p,@n,@r,@doc,@pat)", conn)

            userCmd.Parameters.AddWithValue("@u", txtUsername.Text)
            userCmd.Parameters.AddWithValue("@p", txtPassword.Text)
            userCmd.Parameters.AddWithValue("@n", txtFirstName.Text & " " & txtLastName.Text)
            userCmd.Parameters.AddWithValue("@r", role)
            userCmd.Parameters.AddWithValue("@doc", doctorID)
            userCmd.Parameters.AddWithValue("@pat", patientID)
            userCmd.ExecuteNonQuery()
            MessageBox.Show("User account created successfully!")
            Me.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

End Class