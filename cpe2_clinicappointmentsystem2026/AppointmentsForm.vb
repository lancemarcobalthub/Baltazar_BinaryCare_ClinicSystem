Imports MySql.Data.MySqlClient

Public Class AppointmentsForm 'allAPPOINTMENTS-admin

    Private Sub AppointmentsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistory.MultiSelect = False
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadAppointmentHistory()
    End Sub


    Private Sub LoadAppointmentHistory()
        Try
            Connect()
            Dim query As String =
            "SELECT
            h.history_id,
            CONCAT(p.first_name,' ',p.last_name) AS PatientName,
            CONCAT(d.first_name,' ',d.last_name) AS DoctorName,
            h.appointment_date,
            h.appointment_time,
            h.reason,
            h.status,
            h.changed_at
            FROM appointments_history h
            JOIN patients p ON h.patient_id = p.patient_id
            JOIN doctors d ON h.doctor_id = d.doctor_id
            ORDER BY h.changed_at DESC"

            Dim da As New MySqlDataAdapter(query, conn)

            Dim dt As New DataTable
            da.Fill(dt)
            dgvHistory.DataSource = dt
            If dgvHistory.Columns.Contains("history_id") Then
                dgvHistory.Columns("history_id").Visible = False
            End If
            dgvHistory.Columns("PatientName").HeaderText = "Patient"
            dgvHistory.Columns("DoctorName").HeaderText = "Doctor"
            dgvHistory.Columns("appointment_date").HeaderText = "Date"
            dgvHistory.Columns("appointment_time").HeaderText = "Time"
            dgvHistory.Columns("reason").HeaderText = "Reason"
            dgvHistory.Columns("status").HeaderText = "Status"
            dgvHistory.Columns("changed_at").HeaderText = "Changed"
            For Each col As DataGridViewColumn In dgvHistory.Columns
                col.MinimumWidth = 120

            Next
            dgvHistory.AutoResizeColumns()
            dgvHistory.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try

            Connect()

            Dim query As String =
            "SELECT
            h.history_id,
            CONCAT(p.first_name,' ',p.last_name) AS PatientName,
            CONCAT(d.first_name,' ',d.last_name) AS DoctorName,
            h.appointment_date,
            h.appointment_time,
            h.reason,
            h.status,
            h.changed_at
            FROM appointments_history h
            JOIN patients p ON h.patient_id = p.patient_id
            JOIN doctors d ON h.doctor_id = d.doctor_id
            WHERE 1=1"

            Dim cmd As New MySqlCommand()
            cmd.Connection = conn


            If txtPatientSearch.Text.Trim <> "" Then
                query &= " AND CONCAT(p.first_name,' ',p.last_name) LIKE @patient"
                cmd.Parameters.AddWithValue("@patient", "%" & txtPatientSearch.Text & "%")
            End If


            If txtDoctorSearch.Text.Trim <> "" Then
                query &= " AND CONCAT(d.first_name,' ',d.last_name) LIKE @doctor"
                cmd.Parameters.AddWithValue("@doctor", "%" & txtDoctorSearch.Text & "%")
            End If

            If dtSearchDate.Checked = True Then
                query &= " AND h.appointment_date = @date"

                cmd.Parameters.AddWithValue("@date", dtSearchDate.Value.Date)
            End If

            query &= " ORDER BY h.changed_at DESC"
            cmd.CommandText = query
            Dim da As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvHistory.DataSource = dt
            If dgvHistory.Columns.Contains("history_id") Then
                dgvHistory.Columns("history_id").Visible = False
            End If
            dgvHistory.Columns("PatientName").HeaderText = "Patient"
            dgvHistory.Columns("DoctorName").HeaderText = "Doctor"
            dgvHistory.Columns("appointment_date").HeaderText = "Date"
            dgvHistory.Columns("appointment_time").HeaderText = "Time"
            dgvHistory.Columns("reason").HeaderText = "Reason"
            dgvHistory.Columns("status").HeaderText = "Status"
            dgvHistory.Columns("changed_at").HeaderText = "Changed"

            For Each col As DataGridViewColumn In dgvHistory.Columns
                col.MinimumWidth = 120
            Next

            dgvHistory.AutoResizeColumns()

            dgvHistory.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtPatientSearch.Clear()
        txtDoctorSearch.Clear()
        dtSearchDate.Checked = False
        LoadAppointmentHistory()
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvHistory.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a record to delete.")
                Exit Sub
            End If

            Dim historyID As Integer =
                dgvHistory.SelectedRows(0).Cells("history_id").Value


            Dim confirm As DialogResult =
                MessageBox.Show("Delete this appointment record permanently? (This is not recommended.)",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning)


            If confirm = DialogResult.No Then Exit Sub
            Connect()
            Dim cmd As New MySqlCommand(
            "DELETE FROM appointments_history
             WHERE history_id=@id", conn)
            cmd.Parameters.AddWithValue("@id", historyID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Appointment record deleted.")
            LoadAppointmentHistory()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
