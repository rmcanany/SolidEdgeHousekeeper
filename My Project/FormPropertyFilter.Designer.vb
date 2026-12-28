<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPropertyFilter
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPropertyFilter))
        Me.ButtonCancel = New System.Windows.Forms.Button()
        Me.ButtonOK = New System.Windows.Forms.Button()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.ComboBoxSavedSettings = New System.Windows.Forms.ToolStripComboBox()
        Me.ButtonSaveSettings = New System.Windows.Forms.ToolStripButton()
        Me.ButtonRemoveSetting = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel()
        Me.ButtonRowUp = New System.Windows.Forms.ToolStripButton()
        Me.ButtonRowDown = New System.Windows.Forms.ToolStripButton()
        Me.ButtonRowDelete = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonEditFormula = New System.Windows.Forms.ToolStripButton()
        Me.LabelEditFormula = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonShowAllProps = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonOptions = New System.Windows.Forms.ToolStripButton()
        Me.ButtonHelp = New System.Windows.Forms.ToolStripButton()
        Me.PanelFooter = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBoxFormula = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ButtonHelp2 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.DGVOperations = New System.Windows.Forms.DataGridView()
        Me.VariableName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PropSetNamePair = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Comparison = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Value = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.InsertPropertyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InsertExpressionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditExpressionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1.SuspendLayout()
        Me.PanelFooter.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.DGVOperations, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ButtonCancel
        '
        Me.ButtonCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCancel.Location = New System.Drawing.Point(509, 9)
        Me.ButtonCancel.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonCancel.Name = "ButtonCancel"
        Me.ButtonCancel.Size = New System.Drawing.Size(88, 23)
        Me.ButtonCancel.TabIndex = 22
        Me.ButtonCancel.Text = "Cancel"
        Me.ButtonCancel.UseVisualStyleBackColor = True
        '
        'ButtonOK
        '
        Me.ButtonOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonOK.Location = New System.Drawing.Point(409, 9)
        Me.ButtonOK.Margin = New System.Windows.Forms.Padding(2)
        Me.ButtonOK.Name = "ButtonOK"
        Me.ButtonOK.Size = New System.Drawing.Size(88, 23)
        Me.ButtonOK.TabIndex = 21
        Me.ButtonOK.Text = "OK"
        Me.ButtonOK.UseVisualStyleBackColor = True
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1, Me.ComboBoxSavedSettings, Me.ButtonSaveSettings, Me.ButtonRemoveSetting, Me.ToolStripSeparator1, Me.ToolStripLabel2, Me.ButtonRowUp, Me.ButtonRowDown, Me.ButtonRowDelete, Me.ToolStripSeparator2, Me.ButtonEditFormula, Me.LabelEditFormula, Me.ToolStripSeparator3, Me.ButtonShowAllProps, Me.ToolStripSeparator4, Me.ButtonOptions, Me.ButtonHelp})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStrip1.Size = New System.Drawing.Size(705, 25)
        Me.ToolStrip1.TabIndex = 24
        Me.ToolStrip1.Text = "ToolStrip1"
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
        Me.ComboBoxSavedSettings.Size = New System.Drawing.Size(150, 25)
        Me.ComboBoxSavedSettings.Sorted = True
        Me.ComboBoxSavedSettings.ToolTipText = "Saved settings"
        '
        'ButtonSaveSettings
        '
        Me.ButtonSaveSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonSaveSettings.Image = Global.Housekeeper.My.Resources.Resources.Save
        Me.ButtonSaveSettings.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonSaveSettings.Name = "ButtonSaveSettings"
        Me.ButtonSaveSettings.Size = New System.Drawing.Size(23, 22)
        Me.ButtonSaveSettings.Text = "ToolStripButton1"
        Me.ButtonSaveSettings.ToolTipText = "Save settings"
        '
        'ButtonRemoveSetting
        '
        Me.ButtonRemoveSetting.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonRemoveSetting.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ButtonRemoveSetting.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonRemoveSetting.Name = "ButtonRemoveSetting"
        Me.ButtonRemoveSetting.Size = New System.Drawing.Size(23, 22)
        Me.ButtonRemoveSetting.Text = "ToolStripButton2"
        Me.ButtonRemoveSetting.ToolTipText = "Remove setting"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.BackColor = System.Drawing.Color.Gainsboro
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(61, 22)
        Me.ToolStripLabel2.Text = "Row Tools"
        '
        'ButtonRowUp
        '
        Me.ButtonRowUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonRowUp.Image = Global.Housekeeper.My.Resources.Resources.up
        Me.ButtonRowUp.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonRowUp.Name = "ButtonRowUp"
        Me.ButtonRowUp.Size = New System.Drawing.Size(23, 22)
        Me.ButtonRowUp.Text = "ToolStripButton1"
        Me.ButtonRowUp.ToolTipText = "Move row up"
        '
        'ButtonRowDown
        '
        Me.ButtonRowDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonRowDown.Image = Global.Housekeeper.My.Resources.Resources.down
        Me.ButtonRowDown.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonRowDown.Name = "ButtonRowDown"
        Me.ButtonRowDown.Size = New System.Drawing.Size(23, 22)
        Me.ButtonRowDown.Text = "ToolStripButton2"
        Me.ButtonRowDown.ToolTipText = "Move row down"
        '
        'ButtonRowDelete
        '
        Me.ButtonRowDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonRowDelete.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ButtonRowDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonRowDelete.Name = "ButtonRowDelete"
        Me.ButtonRowDelete.Size = New System.Drawing.Size(23, 22)
        Me.ButtonRowDelete.Text = "ToolStripButton3"
        Me.ButtonRowDelete.ToolTipText = "Delete row"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonEditFormula
        '
        Me.ButtonEditFormula.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonEditFormula.Image = Global.Housekeeper.My.Resources.Resources.fx
        Me.ButtonEditFormula.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonEditFormula.Name = "ButtonEditFormula"
        Me.ButtonEditFormula.Size = New System.Drawing.Size(23, 22)
        Me.ButtonEditFormula.Text = "ToolStripButton1"
        Me.ButtonEditFormula.ToolTipText = "Edit formula"
        '
        'LabelEditFormula
        '
        Me.LabelEditFormula.Name = "LabelEditFormula"
        Me.LabelEditFormula.Size = New System.Drawing.Size(74, 22)
        Me.LabelEditFormula.Text = "Edit Formula"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonShowAllProps
        '
        Me.ButtonShowAllProps.CheckOnClick = True
        Me.ButtonShowAllProps.Image = Global.Housekeeper.My.Resources.Resources.Unchecked
        Me.ButtonShowAllProps.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonShowAllProps.Name = "ButtonShowAllProps"
        Me.ButtonShowAllProps.Size = New System.Drawing.Size(106, 22)
        Me.ButtonShowAllProps.Text = "Show All Props"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonOptions
        '
        Me.ButtonOptions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonOptions.Image = Global.Housekeeper.My.Resources.Resources.config
        Me.ButtonOptions.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonOptions.Name = "ButtonOptions"
        Me.ButtonOptions.Size = New System.Drawing.Size(23, 22)
        Me.ButtonOptions.Text = "ToolStripButton1"
        Me.ButtonOptions.ToolTipText = "Options"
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
        'PanelFooter
        '
        Me.PanelFooter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PanelFooter.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PanelFooter.Controls.Add(Me.Label7)
        Me.PanelFooter.Controls.Add(Me.TextBoxFormula)
        Me.PanelFooter.Controls.Add(Me.Label6)
        Me.PanelFooter.Location = New System.Drawing.Point(3, 230)
        Me.PanelFooter.Name = "PanelFooter"
        Me.PanelFooter.Size = New System.Drawing.Size(699, 44)
        Me.PanelFooter.TabIndex = 27
        '
        'Label7
        '
        Me.Label7.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(225, 9)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 15)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "FORMULA"
        '
        'TextBoxFormula
        '
        Me.TextBoxFormula.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBoxFormula.BackColor = System.Drawing.Color.White
        Me.TextBoxFormula.Enabled = False
        Me.TextBoxFormula.Location = New System.Drawing.Point(293, 6)
        Me.TextBoxFormula.Name = "TextBoxFormula"
        Me.TextBoxFormula.Size = New System.Drawing.Size(390, 23)
        Me.TextBoxFormula.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(25, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(136, 15)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "*LEGEND         V: Variable"
        '
        'ButtonHelp2
        '
        Me.ButtonHelp2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonHelp2.Location = New System.Drawing.Point(608, 8)
        Me.ButtonHelp2.Name = "ButtonHelp2"
        Me.ButtonHelp2.Size = New System.Drawing.Size(88, 23)
        Me.ButtonHelp2.TabIndex = 28
        Me.ButtonHelp2.Text = "Help"
        Me.ButtonHelp2.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.PanelFooter, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.DGVOperations, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 25)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(705, 317)
        Me.TableLayoutPanel1.TabIndex = 29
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
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 280)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(699, 34)
        Me.TableLayoutPanel2.TabIndex = 28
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
        Me.DGVOperations.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VariableName, Me.PropSetNamePair, Me.Comparison, Me.Value})
        Me.DGVOperations.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DGVOperations.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.DGVOperations.EnableHeadersVisualStyles = False
        Me.DGVOperations.Location = New System.Drawing.Point(3, 3)
        Me.DGVOperations.Name = "DGVOperations"
        Me.DGVOperations.RowHeadersWidth = 30
        Me.DGVOperations.Size = New System.Drawing.Size(699, 221)
        Me.DGVOperations.TabIndex = 29
        '
        'VariableName
        '
        Me.VariableName.HeaderText = "V*"
        Me.VariableName.Name = "VariableName"
        Me.VariableName.ReadOnly = True
        Me.VariableName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.VariableName.Width = 40
        '
        'PropSetNamePair
        '
        Me.PropSetNamePair.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.PropSetNamePair.FillWeight = 40.0!
        Me.PropSetNamePair.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PropSetNamePair.HeaderText = "Property"
        Me.PropSetNamePair.Name = "PropSetNamePair"
        '
        'Comparison
        '
        Me.Comparison.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Comparison.HeaderText = "Comparison"
        Me.Comparison.Items.AddRange(New Object() {"", "contains", "is_exactly", "wildcard_match", "regex_match", ">", "<"})
        Me.Comparison.Name = "Comparison"
        '
        'Value
        '
        Me.Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Value.FillWeight = 60.0!
        Me.Value.HeaderText = "Value"
        Me.Value.Name = "Value"
        Me.Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InsertPropertyToolStripMenuItem, Me.InsertExpressionToolStripMenuItem, Me.EditExpressionToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(162, 70)
        '
        'InsertPropertyToolStripMenuItem
        '
        Me.InsertPropertyToolStripMenuItem.Name = "InsertPropertyToolStripMenuItem"
        Me.InsertPropertyToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.InsertPropertyToolStripMenuItem.Text = "Insert property"
        '
        'InsertExpressionToolStripMenuItem
        '
        Me.InsertExpressionToolStripMenuItem.Name = "InsertExpressionToolStripMenuItem"
        Me.InsertExpressionToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.InsertExpressionToolStripMenuItem.Text = "Insert expression"
        '
        'EditExpressionToolStripMenuItem
        '
        Me.EditExpressionToolStripMenuItem.Name = "EditExpressionToolStripMenuItem"
        Me.EditExpressionToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.EditExpressionToolStripMenuItem.Text = "Edit expression"
        '
        'FormPropertyFilter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(705, 342)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FormPropertyFilter"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Property Filter"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.PanelFooter.ResumeLayout(False)
        Me.PanelFooter.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        CType(Me.DGVOperations, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ButtonOK As Button
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ComboBoxSavedSettings As ToolStripComboBox
    Friend WithEvents ButtonSaveSettings As ToolStripButton
    Friend WithEvents ButtonRemoveSetting As ToolStripButton
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ButtonRowUp As ToolStripButton
    Friend WithEvents ButtonRowDown As ToolStripButton
    Friend WithEvents ButtonRowDelete As ToolStripButton
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ButtonEditFormula As ToolStripButton
    Friend WithEvents LabelEditFormula As ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ButtonHelp As ToolStripButton
    Friend WithEvents PanelFooter As Panel
    'Friend WithEvents UcPropertyFilter1 As UCPropertyFilter
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBoxFormula As TextBox
    Friend WithEvents ButtonShowAllProps As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ButtonHelp2 As Button
    Friend WithEvents ButtonOptions As ToolStripButton
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents DGVOperations As DataGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents InsertPropertyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InsertExpressionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditExpressionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VariableName As DataGridViewTextBoxColumn
    Friend WithEvents PropSetNamePair As DataGridViewComboBoxColumn
    Friend WithEvents Comparison As DataGridViewComboBoxColumn
    Friend WithEvents Value As DataGridViewTextBoxColumn
End Class
