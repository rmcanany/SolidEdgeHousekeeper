<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormVariableInputEditor
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormVariableInputEditor))
        Me.ButtonOK = New System.Windows.Forms.Button()
        Me.ButtonCancel = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ToolStripEditVariables = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.ComboBoxSavedSettings = New System.Windows.Forms.ToolStripComboBox()
        Me.ButtonSaveSetting = New System.Windows.Forms.ToolStripButton()
        Me.ButtonDeleteSetting = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel()
        Me.ButtonUp = New System.Windows.Forms.ToolStripButton()
        Me.ButtonDown = New System.Windows.Forms.ToolStripButton()
        Me.ButtonDeleteRow = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonHelp = New System.Windows.Forms.ToolStripButton()
        Me.ButtonHelp2 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.DGVOperations = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.InsertPropertyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VariableNameCol = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FormulaCol = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnitTypeCol = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ChangeNameCol = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.NewNameCol = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ExposeCol = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ExposeNameCol = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel3.SuspendLayout()
        Me.ToolStripEditVariables.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.DGVOperations, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ButtonOK
        '
        Me.ButtonOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonOK.Location = New System.Drawing.Point(474, 5)
        Me.ButtonOK.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonOK.Name = "ButtonOK"
        Me.ButtonOK.Size = New System.Drawing.Size(75, 25)
        Me.ButtonOK.TabIndex = 0
        Me.ButtonOK.Text = "OK"
        Me.ButtonOK.UseVisualStyleBackColor = True
        '
        'ButtonCancel
        '
        Me.ButtonCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCancel.Location = New System.Drawing.Point(574, 5)
        Me.ButtonCancel.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonCancel.Name = "ButtonCancel"
        Me.ButtonCancel.Size = New System.Drawing.Size(75, 25)
        Me.ButtonCancel.TabIndex = 1
        Me.ButtonCancel.Text = "Cancel"
        Me.ButtonCancel.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.Controls.Add(Me.Label13)
        Me.Panel3.Controls.Add(Me.Label12)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(3, 225)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(753, 44)
        Me.Panel3.TabIndex = 7
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(110, 15)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(174, 15)
        Me.Label13.TabIndex = 1
        Me.Label13.Text = "CN: Change name     EX: Expose"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(20, 15)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(55, 15)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "*LEGEND"
        '
        'ToolStripEditVariables
        '
        Me.ToolStripEditVariables.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator1, Me.ToolStripLabel1, Me.ComboBoxSavedSettings, Me.ButtonSaveSetting, Me.ButtonDeleteSetting, Me.ToolStripSeparator2, Me.ToolStripLabel2, Me.ButtonUp, Me.ButtonDown, Me.ButtonDeleteRow, Me.ToolStripSeparator3, Me.ButtonHelp})
        Me.ToolStripEditVariables.Location = New System.Drawing.Point(0, 0)
        Me.ToolStripEditVariables.Name = "ToolStripEditVariables"
        Me.ToolStripEditVariables.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStripEditVariables.Size = New System.Drawing.Size(759, 25)
        Me.ToolStripEditVariables.TabIndex = 8
        Me.ToolStripEditVariables.Text = "ToolStrip1"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.BackColor = System.Drawing.Color.Gainsboro
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(83, 22)
        Me.ToolStripLabel1.Text = "Saved Settings"
        '
        'ComboBoxSavedSettings
        '
        Me.ComboBoxSavedSettings.Name = "ComboBoxSavedSettings"
        Me.ComboBoxSavedSettings.Size = New System.Drawing.Size(121, 25)
        Me.ComboBoxSavedSettings.Sorted = True
        '
        'ButtonSaveSetting
        '
        Me.ButtonSaveSetting.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonSaveSetting.Image = Global.Housekeeper.My.Resources.Resources.Save
        Me.ButtonSaveSetting.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonSaveSetting.Name = "ButtonSaveSetting"
        Me.ButtonSaveSetting.Size = New System.Drawing.Size(23, 22)
        Me.ButtonSaveSetting.Text = "ToolStripButton1"
        Me.ButtonSaveSetting.ToolTipText = "Save setting"
        '
        'ButtonDeleteSetting
        '
        Me.ButtonDeleteSetting.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonDeleteSetting.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ButtonDeleteSetting.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonDeleteSetting.Name = "ButtonDeleteSetting"
        Me.ButtonDeleteSetting.Size = New System.Drawing.Size(23, 22)
        Me.ButtonDeleteSetting.Text = "ToolStripButton1"
        Me.ButtonDeleteSetting.ToolTipText = "Delete setting"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.BackColor = System.Drawing.Color.Gainsboro
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(61, 22)
        Me.ToolStripLabel2.Text = "Row Tools"
        '
        'ButtonUp
        '
        Me.ButtonUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonUp.Image = Global.Housekeeper.My.Resources.Resources.up
        Me.ButtonUp.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonUp.Name = "ButtonUp"
        Me.ButtonUp.Size = New System.Drawing.Size(23, 22)
        Me.ButtonUp.Text = "ToolStripButton1"
        Me.ButtonUp.ToolTipText = "Move row up"
        '
        'ButtonDown
        '
        Me.ButtonDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonDown.Image = Global.Housekeeper.My.Resources.Resources.down
        Me.ButtonDown.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonDown.Name = "ButtonDown"
        Me.ButtonDown.Size = New System.Drawing.Size(23, 22)
        Me.ButtonDown.Text = "ToolStripButton2"
        Me.ButtonDown.ToolTipText = "Move row down"
        '
        'ButtonDeleteRow
        '
        Me.ButtonDeleteRow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonDeleteRow.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ButtonDeleteRow.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonDeleteRow.Name = "ButtonDeleteRow"
        Me.ButtonDeleteRow.Size = New System.Drawing.Size(23, 22)
        Me.ButtonDeleteRow.Text = "ToolStripButton3"
        Me.ButtonDeleteRow.ToolTipText = "Delete row"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonHelp
        '
        Me.ButtonHelp.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ButtonHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonHelp.Image = Global.Housekeeper.My.Resources.Resources.Help
        Me.ButtonHelp.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonHelp.Name = "ButtonHelp"
        Me.ButtonHelp.Size = New System.Drawing.Size(23, 22)
        Me.ButtonHelp.Text = "ToolStripButton1"
        Me.ButtonHelp.ToolTipText = "Help"
        '
        'ButtonHelp2
        '
        Me.ButtonHelp2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonHelp2.Location = New System.Drawing.Point(675, 6)
        Me.ButtonHelp2.Name = "ButtonHelp2"
        Me.ButtonHelp2.Size = New System.Drawing.Size(75, 25)
        Me.ButtonHelp2.TabIndex = 9
        Me.ButtonHelp2.Text = "Help"
        Me.ButtonHelp2.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.DGVOperations, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 25)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(759, 312)
        Me.TableLayoutPanel1.TabIndex = 10
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 4
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonHelp2, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonCancel, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonOK, 1, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 275)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(753, 34)
        Me.TableLayoutPanel2.TabIndex = 8
        '
        'DGVOperations
        '
        Me.DGVOperations.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DGVOperations.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DGVOperations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVOperations.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VariableNameCol, Me.FormulaCol, Me.UnitTypeCol, Me.ChangeNameCol, Me.NewNameCol, Me.ExposeCol, Me.ExposeNameCol})
        Me.DGVOperations.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DGVOperations.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.DGVOperations.EnableHeadersVisualStyles = False
        Me.DGVOperations.Location = New System.Drawing.Point(3, 3)
        Me.DGVOperations.Name = "DGVOperations"
        Me.DGVOperations.RowHeadersWidth = 30
        Me.DGVOperations.Size = New System.Drawing.Size(753, 216)
        Me.DGVOperations.TabIndex = 9
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InsertPropertyToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(152, 26)
        '
        'InsertPropertyToolStripMenuItem
        '
        Me.InsertPropertyToolStripMenuItem.Name = "InsertPropertyToolStripMenuItem"
        Me.InsertPropertyToolStripMenuItem.Size = New System.Drawing.Size(151, 22)
        Me.InsertPropertyToolStripMenuItem.Text = "Insert property"
        '
        'VariableNameCol
        '
        Me.VariableNameCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.VariableNameCol.HeaderText = "Variable"
        Me.VariableNameCol.Name = "VariableNameCol"
        Me.VariableNameCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'FormulaCol
        '
        Me.FormulaCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.FormulaCol.HeaderText = "Number / Formula"
        Me.FormulaCol.Name = "FormulaCol"
        Me.FormulaCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'UnitTypeCol
        '
        Me.UnitTypeCol.HeaderText = "Unit Type"
        Me.UnitTypeCol.Name = "UnitTypeCol"
        '
        'ChangeNameCol
        '
        Me.ChangeNameCol.HeaderText = "CN*"
        Me.ChangeNameCol.Name = "ChangeNameCol"
        Me.ChangeNameCol.Width = 35
        '
        'NewNameCol
        '
        Me.NewNameCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.NewNameCol.HeaderText = "New Name"
        Me.NewNameCol.Name = "NewNameCol"
        Me.NewNameCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'ExposeCol
        '
        Me.ExposeCol.HeaderText = "EX*"
        Me.ExposeCol.Name = "ExposeCol"
        Me.ExposeCol.Width = 35
        '
        'ExposeNameCol
        '
        Me.ExposeNameCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ExposeNameCol.HeaderText = "Expose Name"
        Me.ExposeNameCol.Name = "ExposeNameCol"
        Me.ExposeNameCol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'FormVariableInputEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(759, 337)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.ToolStripEditVariables)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FormVariableInputEditor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Variable Input Editor"
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ToolStripEditVariables.ResumeLayout(False)
        Me.ToolStripEditVariables.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        CType(Me.DGVOperations, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonOK As Button
    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents ToolStripEditVariables As ToolStrip
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ComboBoxSavedSettings As ToolStripComboBox
    Friend WithEvents ButtonSaveSetting As ToolStripButton
    Friend WithEvents ButtonDeleteSetting As ToolStripButton
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ButtonUp As ToolStripButton
    Friend WithEvents ButtonDown As ToolStripButton
    Friend WithEvents ButtonDeleteRow As ToolStripButton
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ButtonHelp As ToolStripButton
    Friend WithEvents ButtonHelp2 As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents DGVOperations As DataGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents InsertPropertyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VariableNameCol As DataGridViewTextBoxColumn
    Friend WithEvents FormulaCol As DataGridViewTextBoxColumn
    Friend WithEvents UnitTypeCol As DataGridViewComboBoxColumn
    Friend WithEvents ChangeNameCol As DataGridViewCheckBoxColumn
    Friend WithEvents NewNameCol As DataGridViewTextBoxColumn
    Friend WithEvents ExposeCol As DataGridViewCheckBoxColumn
    Friend WithEvents ExposeNameCol As DataGridViewTextBoxColumn
End Class
