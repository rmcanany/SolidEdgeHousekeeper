<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPropertyInputEditor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPropertyInputEditor))
        Me.ButtonOK = New System.Windows.Forms.Button()
        Me.ButtonCancel = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStripEditProperties = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.ComboBoxSavedSettings = New System.Windows.Forms.ToolStripComboBox()
        Me.ButtonSaveSettings = New System.Windows.Forms.ToolStripButton()
        Me.ButtonDeleteSetting = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripButtonUp = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripButtonDown = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripButtonDeleteRow = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonShowAllProps = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripButtonHelp = New System.Windows.Forms.ToolStripButton()
        Me.PanelFooter = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.ButtonHelp = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.DGVOperations = New System.Windows.Forms.DataGridView()
        Me.PropSetNamePair = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.FindSearch = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.FindString = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ReplaceSearch = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ReplaceString = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.InsertPropertyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InsertExpressionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditExpressionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripEditProperties.SuspendLayout()
        Me.PanelFooter.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.DGVOperations, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ButtonOK
        '
        Me.ButtonOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonOK.Location = New System.Drawing.Point(475, 6)
        Me.ButtonOK.Name = "ButtonOK"
        Me.ButtonOK.Size = New System.Drawing.Size(75, 25)
        Me.ButtonOK.TabIndex = 6
        Me.ButtonOK.Text = "OK"
        Me.ButtonOK.UseVisualStyleBackColor = True
        '
        'ButtonCancel
        '
        Me.ButtonCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonCancel.Location = New System.Drawing.Point(575, 6)
        Me.ButtonCancel.Name = "ButtonCancel"
        Me.ButtonCancel.Size = New System.Drawing.Size(75, 25)
        Me.ButtonCancel.TabIndex = 7
        Me.ButtonCancel.Text = "Cancel"
        Me.ButtonCancel.UseVisualStyleBackColor = True
        '
        'ToolStripEditProperties
        '
        Me.ToolStripEditProperties.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStripEditProperties.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator3, Me.ToolStripLabel1, Me.ComboBoxSavedSettings, Me.ButtonSaveSettings, Me.ButtonDeleteSetting, Me.ToolStripSeparator1, Me.ToolStripLabel2, Me.ToolStripButtonUp, Me.ToolStripButtonDown, Me.ToolStripButtonDeleteRow, Me.ToolStripSeparator2, Me.ButtonShowAllProps, Me.ToolStripSeparator4, Me.ToolStripButtonHelp})
        Me.ToolStripEditProperties.Location = New System.Drawing.Point(0, 0)
        Me.ToolStripEditProperties.Name = "ToolStripEditProperties"
        Me.ToolStripEditProperties.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStripEditProperties.Size = New System.Drawing.Size(759, 25)
        Me.ToolStripEditProperties.TabIndex = 13
        Me.ToolStripEditProperties.Text = "ToolStrip1"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.BackColor = System.Drawing.Color.Gainsboro
        Me.ToolStripLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(83, 22)
        Me.ToolStripLabel1.Text = "Saved Settings"
        '
        'ComboBoxSavedSettings
        '
        Me.ComboBoxSavedSettings.Name = "ComboBoxSavedSettings"
        Me.ComboBoxSavedSettings.Size = New System.Drawing.Size(150, 25)
        Me.ComboBoxSavedSettings.Sorted = True
        Me.ComboBoxSavedSettings.ToolTipText = "Saved Searches"
        '
        'ButtonSaveSettings
        '
        Me.ButtonSaveSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonSaveSettings.Image = Global.Housekeeper.My.Resources.Resources.Save
        Me.ButtonSaveSettings.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonSaveSettings.Name = "ButtonSaveSettings"
        Me.ButtonSaveSettings.Size = New System.Drawing.Size(23, 22)
        Me.ButtonSaveSettings.Text = "ToolStripButton1"
        Me.ButtonSaveSettings.ToolTipText = "Save Search"
        '
        'ButtonDeleteSetting
        '
        Me.ButtonDeleteSetting.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ButtonDeleteSetting.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ButtonDeleteSetting.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ButtonDeleteSetting.Name = "ButtonDeleteSetting"
        Me.ButtonDeleteSetting.Size = New System.Drawing.Size(23, 22)
        Me.ButtonDeleteSetting.Text = "ToolStripButtonDeleteSearch"
        Me.ButtonDeleteSetting.ToolTipText = "Delete Search"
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
        'ToolStripButtonUp
        '
        Me.ToolStripButtonUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButtonUp.Image = Global.Housekeeper.My.Resources.Resources.up
        Me.ToolStripButtonUp.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButtonUp.Name = "ToolStripButtonUp"
        Me.ToolStripButtonUp.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButtonUp.Text = "ToolStripButton2"
        Me.ToolStripButtonUp.ToolTipText = "Move Selected Up"
        '
        'ToolStripButtonDown
        '
        Me.ToolStripButtonDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButtonDown.Image = Global.Housekeeper.My.Resources.Resources.down
        Me.ToolStripButtonDown.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButtonDown.Name = "ToolStripButtonDown"
        Me.ToolStripButtonDown.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButtonDown.Text = "ToolStripButton3"
        Me.ToolStripButtonDown.ToolTipText = "Move Selected Down"
        '
        'ToolStripButtonDeleteRow
        '
        Me.ToolStripButtonDeleteRow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButtonDeleteRow.Image = Global.Housekeeper.My.Resources.Resources.Close
        Me.ToolStripButtonDeleteRow.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButtonDeleteRow.Name = "ToolStripButtonDeleteRow"
        Me.ToolStripButtonDeleteRow.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButtonDeleteRow.Text = "ToolStripButton4"
        Me.ToolStripButtonDeleteRow.ToolTipText = "Delete Selected"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        Me.ToolStripSeparator2.Visible = False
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
        'ToolStripButtonHelp
        '
        Me.ToolStripButtonHelp.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripButtonHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButtonHelp.Image = Global.Housekeeper.My.Resources.Resources.Help
        Me.ToolStripButtonHelp.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButtonHelp.Name = "ToolStripButtonHelp"
        Me.ToolStripButtonHelp.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButtonHelp.Text = "ToolStripButton1"
        Me.ToolStripButtonHelp.ToolTipText = "Help"
        '
        'PanelFooter
        '
        Me.PanelFooter.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PanelFooter.Controls.Add(Me.Label9)
        Me.PanelFooter.Controls.Add(Me.Label8)
        Me.PanelFooter.Controls.Add(Me.Label7)
        Me.PanelFooter.Controls.Add(Me.Label6)
        Me.PanelFooter.Controls.Add(Me.Label5)
        Me.PanelFooter.Controls.Add(Me.Label4)
        Me.PanelFooter.Controls.Add(Me.Label3)
        Me.PanelFooter.Controls.Add(Me.Label2)
        Me.PanelFooter.Controls.Add(Me.Label1)
        Me.PanelFooter.Controls.Add(Me.Label20)
        Me.PanelFooter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelFooter.Location = New System.Drawing.Point(3, 249)
        Me.PanelFooter.Name = "PanelFooter"
        Me.PanelFooter.Size = New System.Drawing.Size(753, 44)
        Me.PanelFooter.TabIndex = 16
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(460, 25)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(81, 15)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "EX: Expression"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(315, 25)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(125, 15)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "RX: Regular Expression"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(220, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(77, 15)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "PT: Plain Text"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(100, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(105, 15)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "RS: Replace Search"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(602, 5)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 15)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "X: Delete"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(460, 5)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(125, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "RX: Regular Expression"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(315, 5)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 15)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "WC: Wildcard"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(220, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 15)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "PT: Plain Text"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(100, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 15)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "FS: Find Search"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(20, 5)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(58, 15)
        Me.Label20.TabIndex = 0
        Me.Label20.Text = "* LEGEND"
        '
        'ButtonHelp
        '
        Me.ButtonHelp.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonHelp.Location = New System.Drawing.Point(675, 6)
        Me.ButtonHelp.Name = "ButtonHelp"
        Me.ButtonHelp.Size = New System.Drawing.Size(75, 25)
        Me.ButtonHelp.TabIndex = 17
        Me.ButtonHelp.Text = "Help"
        Me.ButtonHelp.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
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
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(759, 336)
        Me.TableLayoutPanel1.TabIndex = 18
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 4
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonHelp, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonCancel, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.ButtonOK, 1, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 299)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(753, 34)
        Me.TableLayoutPanel2.TabIndex = 17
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
        Me.DGVOperations.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PropSetNamePair, Me.FindSearch, Me.FindString, Me.ReplaceSearch, Me.ReplaceString})
        Me.DGVOperations.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DGVOperations.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.DGVOperations.EnableHeadersVisualStyles = False
        Me.DGVOperations.Location = New System.Drawing.Point(3, 3)
        Me.DGVOperations.Name = "DGVOperations"
        Me.DGVOperations.RowHeadersWidth = 30
        Me.DGVOperations.Size = New System.Drawing.Size(753, 240)
        Me.DGVOperations.TabIndex = 18
        '
        'PropSetNamePair
        '
        Me.PropSetNamePair.HeaderText = "Property"
        Me.PropSetNamePair.Name = "PropSetNamePair"
        Me.PropSetNamePair.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PropSetNamePair.Width = 200
        '
        'FindSearch
        '
        Me.FindSearch.HeaderText = "FS*"
        Me.FindSearch.Items.AddRange(New Object() {"", "PT", "WC", "RX", "X"})
        Me.FindSearch.Name = "FindSearch"
        Me.FindSearch.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.FindSearch.Width = 50
        '
        'FindString
        '
        Me.FindString.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.FindString.FillWeight = 40.0!
        Me.FindString.HeaderText = "Find text"
        Me.FindString.Name = "FindString"
        Me.FindString.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'ReplaceSearch
        '
        Me.ReplaceSearch.HeaderText = "RS*"
        Me.ReplaceSearch.Items.AddRange(New Object() {"", "PT", "RX", "EX"})
        Me.ReplaceSearch.Name = "ReplaceSearch"
        Me.ReplaceSearch.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ReplaceSearch.Width = 50
        '
        'ReplaceString
        '
        Me.ReplaceString.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ReplaceString.FillWeight = 60.0!
        Me.ReplaceString.HeaderText = "Replace text"
        Me.ReplaceString.Name = "ReplaceString"
        Me.ReplaceString.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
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
        'FormPropertyInputEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(759, 361)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.ToolStripEditProperties)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FormPropertyInputEditor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Property Input Editor"
        Me.ToolStripEditProperties.ResumeLayout(False)
        Me.ToolStripEditProperties.PerformLayout()
        Me.PanelFooter.ResumeLayout(False)
        Me.PanelFooter.PerformLayout()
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
    Friend WithEvents ToolStripEditProperties As ToolStrip
    Friend WithEvents ButtonSaveSettings As ToolStripButton
    Friend WithEvents ComboBoxSavedSettings As ToolStripComboBox
    Friend WithEvents ToolStripButtonUp As ToolStripButton
    Friend WithEvents ToolStripButtonDown As ToolStripButton
    Friend WithEvents ToolStripButtonDeleteRow As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripButtonHelp As ToolStripButton
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents PanelFooter As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents ButtonDeleteSetting As ToolStripButton
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ButtonShowAllProps As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ButtonHelp As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents DGVOperations As DataGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents InsertPropertyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InsertExpressionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditExpressionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PropSetNamePair As DataGridViewComboBoxColumn
    Friend WithEvents FindSearch As DataGridViewComboBoxColumn
    Friend WithEvents FindString As DataGridViewTextBoxColumn
    Friend WithEvents ReplaceSearch As DataGridViewComboBoxColumn
    Friend WithEvents ReplaceString As DataGridViewTextBoxColumn
End Class
