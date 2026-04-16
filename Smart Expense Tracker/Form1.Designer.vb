<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.lblDailyAverage = New System.Windows.Forms.Label()
        Me.lblMonthlyExpense = New System.Windows.Forms.Label()
        Me.pnlBalance = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblBalance = New System.Windows.Forms.Label()
        Me.pnlExpense = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTotalExpense = New System.Windows.Forms.Label()
        Me.pnlIncome = New System.Windows.Forms.Panel()
        Me.lblTotalIncome = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.headerpanel = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnRefreshDashboard = New System.Windows.Forms.Button()
        Me.lblHeaderTitle = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.lblSuggestion = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.cmbType = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.btnExportCSV = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.dvgTransactions = New System.Windows.Forms.DataGridView()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.lstCategoryBreakdown = New System.Windows.Forms.ListBox()
        Me.btnGenerateReport = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.pnlBalance.SuspendLayout()
        Me.pnlExpense.SuspendLayout()
        Me.pnlIncome.SuspendLayout()
        Me.headerpanel.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        CType(Me.dvgTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage4.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.ItemSize = New System.Drawing.Size(160, 38)
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(934, 641)
        Me.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.Gold
        Me.TabPage1.Controls.Add(Me.lblDailyAverage)
        Me.TabPage1.Controls.Add(Me.lblMonthlyExpense)
        Me.TabPage1.Controls.Add(Me.pnlBalance)
        Me.TabPage1.Controls.Add(Me.pnlExpense)
        Me.TabPage1.Controls.Add(Me.pnlIncome)
        Me.TabPage1.Controls.Add(Me.headerpanel)
        Me.TabPage1.Location = New System.Drawing.Point(4, 42)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Size = New System.Drawing.Size(926, 595)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Dashboard"
        '
        'lblDailyAverage
        '
        Me.lblDailyAverage.AutoSize = True
        Me.lblDailyAverage.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDailyAverage.Location = New System.Drawing.Point(40, 330)
        Me.lblDailyAverage.Name = "lblDailyAverage"
        Me.lblDailyAverage.Size = New System.Drawing.Size(227, 25)
        Me.lblDailyAverage.TabIndex = 5
        Me.lblDailyAverage.Text = "Daily Average : GH¢ 0 . 00"
        '
        'lblMonthlyExpense
        '
        Me.lblMonthlyExpense.AutoSize = True
        Me.lblMonthlyExpense.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyExpense.Location = New System.Drawing.Point(40, 300)
        Me.lblMonthlyExpense.Name = "lblMonthlyExpense"
        Me.lblMonthlyExpense.Size = New System.Drawing.Size(206, 25)
        Me.lblMonthlyExpense.TabIndex = 4
        Me.lblMonthlyExpense.Text = "This Month : GH¢ 0 . 00"
        '
        'pnlBalance
        '
        Me.pnlBalance.BackColor = System.Drawing.Color.White
        Me.pnlBalance.Controls.Add(Me.Label3)
        Me.pnlBalance.Controls.Add(Me.lblBalance)
        Me.pnlBalance.Location = New System.Drawing.Point(600, 110)
        Me.pnlBalance.Name = "pnlBalance"
        Me.pnlBalance.Size = New System.Drawing.Size(260, 170)
        Me.pnlBalance.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(20, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(160, 30)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Current Balance"
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = True
        Me.lblBalance.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance.ForeColor = System.Drawing.Color.Navy
        Me.lblBalance.Location = New System.Drawing.Point(20, 70)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(167, 45)
        Me.lblBalance.TabIndex = 1
        Me.lblBalance.Text = "GH¢ 0 . 00"
        '
        'pnlExpense
        '
        Me.pnlExpense.BackColor = System.Drawing.Color.White
        Me.pnlExpense.Controls.Add(Me.Label2)
        Me.pnlExpense.Controls.Add(Me.lblTotalExpense)
        Me.pnlExpense.Location = New System.Drawing.Point(320, 110)
        Me.pnlExpense.Name = "pnlExpense"
        Me.pnlExpense.Size = New System.Drawing.Size(260, 170)
        Me.pnlExpense.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(20, 20)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(148, 30)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Total Expenses"
        '
        'lblTotalExpense
        '
        Me.lblTotalExpense.AutoSize = True
        Me.lblTotalExpense.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalExpense.ForeColor = System.Drawing.Color.DarkRed
        Me.lblTotalExpense.Location = New System.Drawing.Point(29, 70)
        Me.lblTotalExpense.Name = "lblTotalExpense"
        Me.lblTotalExpense.Size = New System.Drawing.Size(167, 45)
        Me.lblTotalExpense.TabIndex = 1
        Me.lblTotalExpense.Text = "GH¢ 0 . 00"
        '
        'pnlIncome
        '
        Me.pnlIncome.BackColor = System.Drawing.Color.White
        Me.pnlIncome.Controls.Add(Me.lblTotalIncome)
        Me.pnlIncome.Controls.Add(Me.Label1)
        Me.pnlIncome.Location = New System.Drawing.Point(40, 110)
        Me.pnlIncome.Name = "pnlIncome"
        Me.pnlIncome.Size = New System.Drawing.Size(260, 170)
        Me.pnlIncome.TabIndex = 1
        '
        'lblTotalIncome
        '
        Me.lblTotalIncome.AutoSize = True
        Me.lblTotalIncome.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalIncome.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblTotalIncome.Location = New System.Drawing.Point(20, 70)
        Me.lblTotalIncome.Name = "lblTotalIncome"
        Me.lblTotalIncome.Size = New System.Drawing.Size(167, 45)
        Me.lblTotalIncome.TabIndex = 1
        Me.lblTotalIncome.Text = "GH¢ 0 . 00"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(20, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Income"
        '
        'headerpanel
        '
        Me.headerpanel.BackColor = System.Drawing.Color.CornflowerBlue
        Me.headerpanel.Controls.Add(Me.PictureBox1)
        Me.headerpanel.Controls.Add(Me.btnRefreshDashboard)
        Me.headerpanel.Controls.Add(Me.lblHeaderTitle)
        Me.headerpanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.headerpanel.Location = New System.Drawing.Point(4, 4)
        Me.headerpanel.Name = "headerpanel"
        Me.headerpanel.Size = New System.Drawing.Size(918, 80)
        Me.headerpanel.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.PictureBox1.Image = Global.Smart_Expense_Tracker.My.Resources.Resources.WhatsApp_Image_2026_03_30_at_4_06_39_AM
        Me.PictureBox1.Location = New System.Drawing.Point(15, 15)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(54, 50)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 7
        Me.PictureBox1.TabStop = False
        '
        'btnRefreshDashboard
        '
        Me.btnRefreshDashboard.BackColor = System.Drawing.Color.LightSteelBlue
        Me.btnRefreshDashboard.Location = New System.Drawing.Point(719, 20)
        Me.btnRefreshDashboard.Name = "btnRefreshDashboard"
        Me.btnRefreshDashboard.Size = New System.Drawing.Size(180, 45)
        Me.btnRefreshDashboard.TabIndex = 6
        Me.btnRefreshDashboard.Text = "Refresh Dashboard"
        Me.btnRefreshDashboard.UseVisualStyleBackColor = False
        '
        'lblHeaderTitle
        '
        Me.lblHeaderTitle.AutoSize = True
        Me.lblHeaderTitle.BackColor = System.Drawing.Color.Cyan
        Me.lblHeaderTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderTitle.ForeColor = System.Drawing.Color.White
        Me.lblHeaderTitle.Location = New System.Drawing.Point(155, 20)
        Me.lblHeaderTitle.Name = "lblHeaderTitle"
        Me.lblHeaderTitle.Size = New System.Drawing.Size(533, 45)
        Me.lblHeaderTitle.TabIndex = 1
        Me.lblHeaderTitle.Text = "Smart Expense Tracker Dashboard"
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.GhostWhite
        Me.TabPage2.Controls.Add(Me.txtAmount)
        Me.TabPage2.Controls.Add(Me.btnAdd)
        Me.TabPage2.Controls.Add(Me.lblSuggestion)
        Me.TabPage2.Controls.Add(Me.txtDescription)
        Me.TabPage2.Controls.Add(Me.dtpDate)
        Me.TabPage2.Controls.Add(Me.cmbCategory)
        Me.TabPage2.Controls.Add(Me.cmbType)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 42)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage2.Size = New System.Drawing.Size(926, 595)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Add Transaction"
        '
        'txtAmount
        '
        Me.txtAmount.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(184, 275)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(256, 50)
        Me.txtAmount.TabIndex = 7
        Me.txtAmount.Text = "GH¢ 0 . 00"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(180, 510)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(260, 50)
        Me.btnAdd.TabIndex = 6
        Me.btnAdd.Text = "Save Transaction"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'lblSuggestion
        '
        Me.lblSuggestion.AutoSize = True
        Me.lblSuggestion.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.lblSuggestion.Location = New System.Drawing.Point(180, 460)
        Me.lblSuggestion.Name = "lblSuggestion"
        Me.lblSuggestion.Size = New System.Drawing.Size(81, 20)
        Me.lblSuggestion.TabIndex = 5
        Me.lblSuggestion.Text = "........................"
        '
        'txtDescription
        '
        Me.txtDescription.ForeColor = System.Drawing.Color.Gray
        Me.txtDescription.Location = New System.Drawing.Point(180, 340)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(600, 100)
        Me.txtDescription.TabIndex = 4
        Me.txtDescription.Text = "What was this for?"
        '
        'dtpDate
        '
        Me.dtpDate.Location = New System.Drawing.Point(180, 220)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(260, 27)
        Me.dtpDate.TabIndex = 3
        '
        'cmbCategory
        '
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Items.AddRange(New Object() {"Food & Groceries ", "Transport & Fuel", "Trotro / Taxi Fare", "", "Rent & Utilities", "Electricity & Water Bill", "Airtime & Data", "Entertainment", "Health & Medical", "Shopping & Personal Care", "Education & School Fees", "Other Expenses"})
        Me.cmbCategory.Location = New System.Drawing.Point(180, 160)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(380, 28)
        Me.cmbCategory.TabIndex = 2
        '
        'cmbType
        '
        Me.cmbType.FormattingEnabled = True
        Me.cmbType.Items.AddRange(New Object() {"Income", "Expense"})
        Me.cmbType.Location = New System.Drawing.Point(180, 100)
        Me.cmbType.Name = "cmbType"
        Me.cmbType.Size = New System.Drawing.Size(260, 28)
        Me.cmbType.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(40, 30)
        Me.Label4.Margin = New System.Windows.Forms.Padding(40, 0, 3, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(296, 37)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Add Or Edit Transaction"
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.Color.RoyalBlue
        Me.TabPage3.Controls.Add(Me.btnExportCSV)
        Me.TabPage3.Controls.Add(Me.btnDelete)
        Me.TabPage3.Controls.Add(Me.btnEdit)
        Me.TabPage3.Controls.Add(Me.dvgTransactions)
        Me.TabPage3.Controls.Add(Me.btnSearch)
        Me.TabPage3.Controls.Add(Me.txtSearch)
        Me.TabPage3.Controls.Add(Me.Label5)
        Me.TabPage3.Location = New System.Drawing.Point(4, 42)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(926, 595)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "All Transactions"
        '
        'btnExportCSV
        '
        Me.btnExportCSV.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnExportCSV.Location = New System.Drawing.Point(698, 500)
        Me.btnExportCSV.Name = "btnExportCSV"
        Me.btnExportCSV.Size = New System.Drawing.Size(165, 46)
        Me.btnExportCSV.TabIndex = 6
        Me.btnExportCSV.Text = "Export CSV"
        Me.btnExportCSV.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Red
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(370, 500)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(174, 46)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.BackColor = System.Drawing.Color.Orange
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(85, 500)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(155, 49)
        Me.btnEdit.TabIndex = 4
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'dvgTransactions
        '
        Me.dvgTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dvgTransactions.BackgroundColor = System.Drawing.Color.LightCyan
        Me.dvgTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgTransactions.GridColor = System.Drawing.Color.LightSkyBlue
        Me.dvgTransactions.Location = New System.Drawing.Point(40, 150)
        Me.dvgTransactions.Name = "dvgTransactions"
        Me.dvgTransactions.Size = New System.Drawing.Size(880, 420)
        Me.dvgTransactions.TabIndex = 3
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(456, 90)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(120, 27)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Search..."
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.ForeColor = System.Drawing.Color.Gray
        Me.txtSearch.Location = New System.Drawing.Point(40, 90)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(380, 27)
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.Text = "Search description or category......"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(40, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(200, 37)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "All Transactions"
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.Color.RoyalBlue
        Me.TabPage4.Controls.Add(Me.lstCategoryBreakdown)
        Me.TabPage4.Controls.Add(Me.btnGenerateReport)
        Me.TabPage4.Controls.Add(Me.Label6)
        Me.TabPage4.Location = New System.Drawing.Point(4, 42)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(926, 595)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Report"
        '
        'lstCategoryBreakdown
        '
        Me.lstCategoryBreakdown.BackColor = System.Drawing.Color.Azure
        Me.lstCategoryBreakdown.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstCategoryBreakdown.FormattingEnabled = True
        Me.lstCategoryBreakdown.ItemHeight = 21
        Me.lstCategoryBreakdown.Location = New System.Drawing.Point(40, 160)
        Me.lstCategoryBreakdown.Name = "lstCategoryBreakdown"
        Me.lstCategoryBreakdown.Size = New System.Drawing.Size(880, 466)
        Me.lstCategoryBreakdown.TabIndex = 2
        '
        'btnGenerateReport
        '
        Me.btnGenerateReport.Location = New System.Drawing.Point(40, 90)
        Me.btnGenerateReport.Name = "btnGenerateReport"
        Me.btnGenerateReport.Size = New System.Drawing.Size(260, 50)
        Me.btnGenerateReport.TabIndex = 1
        Me.btnGenerateReport.Text = "Generate Full Report"
        Me.btnGenerateReport.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(20, 30)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(318, 37)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Smart Report & Breakdown"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(934, 641)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "Smart Expense Tracker"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.pnlBalance.ResumeLayout(False)
        Me.pnlBalance.PerformLayout()
        Me.pnlExpense.ResumeLayout(False)
        Me.pnlExpense.PerformLayout()
        Me.pnlIncome.ResumeLayout(False)
        Me.pnlIncome.PerformLayout()
        Me.headerpanel.ResumeLayout(False)
        Me.headerpanel.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.dvgTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents headerpanel As Panel
    Friend WithEvents lblHeaderTitle As Label
    Friend WithEvents pnlBalance As Panel
    Friend WithEvents pnlExpense As Panel
    Friend WithEvents pnlIncome As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotalIncome As Label
    Friend WithEvents lblTotalExpense As Label
    Friend WithEvents lblBalance As Label
    Friend WithEvents lblDailyAverage As Label
    Friend WithEvents lblMonthlyExpense As Label
    Friend WithEvents btnRefreshDashboard As Button
    Friend WithEvents cmbType As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lblSuggestion As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents dvgTransactions As DataGridView
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnExportCSV As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents lstCategoryBreakdown As ListBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
End Class
