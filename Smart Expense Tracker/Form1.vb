Imports System.IO
Imports System.Collections.Generic
Imports System.Linq
Public Class Form1
    Dim transactions As New List(Of Transaction)
    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dvgTransactions.ColumnCount = 5
        dvgTransactions.Columns(0).Name = "Type"
        dvgTransactions.Columns(1).Name = "Category"
        dvgTransactions.Columns(2).Name = "Amount"
        dvgTransactions.Columns(3).Name = "Description"
        dvgTransactions.Columns(4).Name = "Date"
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtDescription.Text = "" Or cmbType.Text = "" Or cmbCategory.Text = "" Then
            MessageBox.Show("Fill all fields")
            Exit Sub
        End If

        Dim t As New Transaction
        t.Type = cmbType.Text
        t.Category = cmbCategory.Text
        t.Description = txtDescription.Text
        t.DateValue = dtpDate.Value


        Dim Amount As Decimal
        If Decimal.TryParse(txtAmount.Text, Amount) Then
            t.Amount = Amount

            MessageBox.Show("Transaction added successfully!")
        Else
            MessageBox.Show("Please enter a valid  amount.")
            txtAmount.Focus()
            Exit Sub
        End If
        transactions.Add(t)

        dvgTransactions.Rows.Add(t.Type, t.Category, t.Amount, t.Description, t.DateValue)

        MessageBox.Show("Transaction Added!")

        txtAmount.Clear()
        txtDescription.Clear()

    End Sub

    Private Sub btnRefreshDashboard_Click(sender As Object, e As EventArgs) Handles btnRefreshDashboard.Click
        Dim income As Decimal = 0
        Dim expense As Decimal = 0

        For Each t In transactions
            If t.Type.ToLower() = "income" Then
                income += t.Amount
            ElseIf t.Type.ToLower() = "expense" Then
                expense += t.Amount
            End If
        Next

        Dim balance = income - expense

        lblTotalIncome.Text = "GHC " & income.ToString("N2")
        lblTotalExpense.Text = "GHC " & expense.ToString("N2")
        lblBalance.Text = "GHC " & balance.ToString("N2")

        ' FIXED monthly expense
        Dim monthly = transactions.
            Where(Function(x) x.Type.ToLower() = "expense" AndAlso x.DateValue.Month = DateTime.Now.Month).
            Sum(Function(x) x.Amount)

        lblMonthlyExpense.Text = "This Month: GHC " & monthly.ToString("N2")

        If DateTime.Now.Day > 0 Then
            lblDailyAverage.Text = "Daily Avg: GHC " & (monthly / DateTime.Now.Day).ToString("N2")
        End If

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        dvgTransactions.Rows.Clear()

        For Each t In transactions
            If t.Description.ToLower.Contains(txtSearch.Text.ToLower) Or
               t.Category.ToLower.Contains(txtSearch.Text.ToLower) Then

                dvgTransactions.Rows.Add(t.Type, t.Category, t.Amount, t.Description, t.DateValue)
            End If
        Next
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dvgTransactions.SelectedRows.Count > 0 Then
            Dim index As Integer = dvgTransactions.SelectedRows(0).Index

            transactions.RemoveAt(index)
            dvgTransactions.Rows.RemoveAt(index)
        End If

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dvgTransactions.SelectedRows.Count > 0 Then
            Dim index As Integer = dvgTransactions.SelectedRows(0).Index
            Dim t = transactions(index)

            cmbType.Text = t.Type
            cmbCategory.Text = t.Category
            txtAmount.Text = t.Amount.ToString()
            txtDescription.Text = t.Description
            dtpDate.Value = t.DateValue

            transactions.RemoveAt(index)
            dvgTransactions.Rows.RemoveAt(index)

            TabControl1.SelectedTab = TabPage2
        End If
    End Sub

    Private Sub btnExportCSV_Click(sender As Object, e As EventArgs) Handles btnExportCSV.Click
        Dim path As String = "transactions.csv"

        Using sw As New StreamWriter(path)
            sw.WriteLine("Type,Category,Amount,Description,Date")

            For Each t In transactions
                sw.WriteLine($"{t.Type},{t.Category},{t.Amount},{t.Description},{t.DateValue}")
            Next
        End Using

        MessageBox.Show("Exported successfully!")

    End Sub

    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click
        lstCategoryBreakdown.Items.Clear()

        Dim grouped = transactions.GroupBy(Function(x) x.Category)

        For Each g In grouped
            Dim total = g.Sum(Function(x) x.Amount)
            lstCategoryBreakdown.Items.Add(g.Key & " - GHC " & total.ToString("N2"))
        Next
    End Sub

    Private Sub lblTotalExpense_Click(sender As Object, e As EventArgs)

    End Sub
End Class
