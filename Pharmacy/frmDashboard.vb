Imports MySql.Data.MySqlClient

Public Class frmDashboard

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyRole()
        lblGreeting.Text = "Welcome, " & CurrentUserName
        LoadNumbers()
    End Sub

    Private Sub LoadNumbers()
        Try
            lblLowStock.Text = Scalar(
                "SELECT COUNT(*) FROM drugs d WHERE " &
                "(SELECT COALESCE(SUM(b.quantity),0) FROM drug_batches b WHERE b.drug_id = d.drug_id) <= d.reorder_level")

            lblExpiring.Text = Scalar(
                "SELECT COUNT(*) FROM drug_batches WHERE quantity > 0 " &
                "AND expiry_date BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)")

            lblSalesToday.Text = "KES " & Scalar(
                "SELECT COALESCE(SUM(total),0) FROM sales WHERE DATE(sale_date) = CURDATE()")

            lblReceipts.Text = Scalar("SELECT COUNT(*) FROM sales WHERE DATE(sale_date) = CURDATE()")

            dgvExpiring.DataSource = GetTable(
                "SELECT d.drug_name AS Drug, b.batch_no AS Batch, b.quantity AS Qty, " &
                "b.expiry_date AS Expiry, DATEDIFF(b.expiry_date, CURDATE()) AS DaysLeft " &
                "FROM drug_batches b JOIN drugs d ON d.drug_id = b.drug_id " &
                "WHERE b.quantity > 0 AND b.expiry_date <= DATE_ADD(CURDATE(), INTERVAL 30 DAY) " &
                "ORDER BY b.expiry_date LIMIT 10")
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
            MessageBox.Show("Could not load the dashboard numbers.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---- Quick action buttons ----
    Private Sub btnNewSale_Click(sender As Object, e As EventArgs) Handles btnNewSale.Click
        OpenForm(New frmSales(), Me)
    End Sub

    Private Sub btnAddDrug_Click(sender As Object, e As EventArgs) Handles btnAddDrug.Click
        OpenForm(New frmDrugs(), Me)
    End Sub

    Private Sub btnAddBatch_Click(sender As Object, e As EventArgs) Handles btnAddBatch.Click
        OpenForm(New frmStock(), Me)
    End Sub

    Private Sub btnReportsTile_Click(sender As Object, e As EventArgs) Handles btnReportsTile.Click
        OpenForm(New frmReports(), Me)
    End Sub

    ' ---- Side menu ----
    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        OpenForm(New frmDashboard(), Me)
    End Sub

    Private Sub btnNavDrugs_Click(sender As Object, e As EventArgs) Handles btnNavDrugs.Click
        OpenForm(New frmDrugs(), Me)
    End Sub

    Private Sub btnNavStock_Click(sender As Object, e As EventArgs) Handles btnNavStock.Click
        OpenForm(New frmStock(), Me)
    End Sub

    Private Sub btnNavSales_Click(sender As Object, e As EventArgs) Handles btnNavSales.Click
        OpenForm(New frmSales(), Me)
    End Sub

    Private Sub btnNavReports_Click(sender As Object, e As EventArgs) Handles btnNavReports.Click
        OpenForm(New frmReports(), Me)
    End Sub

    Private Sub btnNavStaff_Click(sender As Object, e As EventArgs) Handles btnNavStaff.Click
        OpenForm(New frmUsers(), Me)
    End Sub

    ' ---- Who sees what ----
    Private Sub ApplyRole()
        lblSignedIn.Text = CurrentUserName & " (" & CurrentRole & ")"
        btnNavDrugs.Visible = (CurrentRole <> "Cashier")
        btnNavStock.Visible = (CurrentRole <> "Cashier")
        btnNavReports.Visible = (CurrentRole = "Admin")
        btnNavStaff.Visible = (CurrentRole = "Admin")

        btnAddDrug.Visible = (CurrentRole <> "Cashier")
        btnAddBatch.Visible = (CurrentRole <> "Cashier")
        btnReportsTile.Visible = (CurrentRole = "Admin")
    End Sub

End Class