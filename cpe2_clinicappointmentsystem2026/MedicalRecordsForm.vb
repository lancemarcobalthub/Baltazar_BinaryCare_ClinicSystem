Imports MySql.Data.MySqlClient

Public Class MedicalRecordsForm

    Private Sub MedicalRecordsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecords.MultiSelect = False
        dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadDoctorRecords()
    End Sub

    Private Sub LoadDoctorRecords()
        Try
            Connect()
            Dim query As String =
            "SELECT
            CONCAT(p.first_name,' ',p.last_name) AS PatientName,
            h.appointment_date,
            h.appointment_time,
            h.reason,
            h.status
            FROM appointments_history h
            JOIN patients p ON h.patient_id = p.patient_id
            WHERE h.doctor_id = @doctor
            ORDER BY h.appointment_date DESC"

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@doctor", Session.CurrentDoctorID)
            Dim da As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvRecords.DataSource = dt
            dgvRecords.Columns("PatientName").HeaderText = "Patient"
            dgvRecords.Columns("appointment_date").HeaderText = "Date"
            dgvRecords.Columns("appointment_time").HeaderText = "Time"
            dgvRecords.Columns("reason").HeaderText = "Reason"
            dgvRecords.Columns("status").HeaderText = "Status"
            For Each col As DataGridViewColumn In dgvRecords.Columns
                col.MinimumWidth = 120
            Next
            dgvRecords.AutoResizeColumns()
            dgvRecords.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Connect()
            Dim query As String =
            "SELECT
            CONCAT(p.first_name,' ',p.last_name) AS PatientName,
            h.appointment_date,
            h.appointment_time,
            h.reason,
            h.status
            FROM appointments_history h
            JOIN patients p ON h.patient_id = p.patient_id
            WHERE h.doctor_id = @doctor"

            Dim cmd As New MySqlCommand()
            cmd.Connection = conn
            cmd.Parameters.AddWithValue("@doctor", Session.CurrentDoctorID)
            If txtPatientSearch.Text.Trim <> "" Then

                query &= " AND CONCAT(p.first_name,' ',p.last_name) LIKE @patient"

                cmd.Parameters.AddWithValue("@patient", "%" & txtPatientSearch.Text & "%")

            End If

            If dtSearchDate.Checked = True Then
                query &= " AND h.appointment_date = @date"
                cmd.Parameters.AddWithValue("@date", dtSearchDate.Value.Date)
            End If
            query &= " ORDER BY h.appointment_date DESC"
            cmd.CommandText = query
            Dim da As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            dgvRecords.DataSource = dt

            dgvRecords.Columns("PatientName").HeaderText = "Patient"
            dgvRecords.Columns("appointment_date").HeaderText = "Date"
            dgvRecords.Columns("appointment_time").HeaderText = "Time"
            dgvRecords.Columns("reason").HeaderText = "Reason"
            dgvRecords.Columns("status").HeaderText = "Status"
            For Each col As DataGridViewColumn In dgvRecords.Columns
                col.MinimumWidth = 120
            Next
            dgvRecords.AutoResizeColumns()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtPatientSearch.Clear()

        dtSearchDate.Checked = False

        LoadDoctorRecords()
    End Sub


    Private Sub txtPatientSearch_TextChanged(sender As Object, e As EventArgs) Handles txtPatientSearch.TextChanged

    End Sub

End Class