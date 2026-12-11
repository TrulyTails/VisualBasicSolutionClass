<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.lblSelectText = New System.Windows.Forms.Label()
        Me.lstKayaks = New System.Windows.Forms.ListBox()
        Me.KayakTypesBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.KayaksDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KayaksDataSet = New KayakBrowserChal1.KayaksDataSet()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.KayakTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KayakTypesTableAdapter = New KayakBrowserChal1.KayaksDataSetTableAdapters.KayakTypesTableAdapter()
        CType(Me.KayakTypesBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KayaksDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KayaksDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KayakTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblSelectText
        '
        Me.lblSelectText.AutoSize = True
        Me.lblSelectText.Location = New System.Drawing.Point(12, 43)
        Me.lblSelectText.Name = "lblSelectText"
        Me.lblSelectText.Size = New System.Drawing.Size(220, 16)
        Me.lblSelectText.TabIndex = 0
        Me.lblSelectText.Text = "Select a kayak to view a description"
        '
        'lstKayaks
        '
        Me.lstKayaks.DataSource = Me.KayakTypesBindingSource1
        Me.lstKayaks.DisplayMember = "Name"
        Me.lstKayaks.FormattingEnabled = True
        Me.lstKayaks.ItemHeight = 16
        Me.lstKayaks.Location = New System.Drawing.Point(12, 83)
        Me.lstKayaks.Name = "lstKayaks"
        Me.lstKayaks.Size = New System.Drawing.Size(380, 212)
        Me.lstKayaks.TabIndex = 1
        Me.lstKayaks.ValueMember = "Description"
        '
        'KayakTypesBindingSource1
        '
        Me.KayakTypesBindingSource1.DataMember = "KayakTypes"
        Me.KayakTypesBindingSource1.DataSource = Me.KayaksDataSetBindingSource
        '
        'KayaksDataSetBindingSource
        '
        Me.KayaksDataSetBindingSource.DataSource = Me.KayaksDataSet
        Me.KayaksDataSetBindingSource.Position = 0
        '
        'KayaksDataSet
        '
        Me.KayaksDataSet.DataSetName = "KayaksDataSet"
        Me.KayaksDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'lblDescription
        '
        Me.lblDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblDescription.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KayakTypesBindingSource1, "Description", True))
        Me.lblDescription.Location = New System.Drawing.Point(410, 83)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(378, 212)
        Me.lblDescription.TabIndex = 2
        '
        'KayakTypesBindingSource
        '
        Me.KayakTypesBindingSource.DataMember = "KayakTypes"
        Me.KayakTypesBindingSource.DataSource = Me.KayaksDataSetBindingSource
        '
        'KayakTypesTableAdapter
        '
        Me.KayakTypesTableAdapter.ClearBeforeFill = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.lstKayaks)
        Me.Controls.Add(Me.lblSelectText)
        Me.Name = "Form1"
        Me.Text = "Kayak Browser"
        CType(Me.KayakTypesBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KayaksDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KayaksDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KayakTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblSelectText As Label
    Friend WithEvents lstKayaks As ListBox
    Friend WithEvents KayaksDataSetBindingSource As BindingSource
    Friend WithEvents KayaksDataSet As KayaksDataSet
    Friend WithEvents lblDescription As Label
    Friend WithEvents KayakTypesBindingSource As BindingSource
    Friend WithEvents KayakTypesTableAdapter As KayaksDataSetTableAdapters.KayakTypesTableAdapter
    Friend WithEvents KayakTypesBindingSource1 As BindingSource
End Class
