<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MacroEditor
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnAddCommand = New System.Windows.Forms.Button()
        Me.CodePanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.tbCoordMove = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CodePanel.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAddCommand
        '
        Me.btnAddCommand.Location = New System.Drawing.Point(16, 12)
        Me.btnAddCommand.Name = "btnAddCommand"
        Me.btnAddCommand.Size = New System.Drawing.Size(75, 23)
        Me.btnAddCommand.TabIndex = 0
        Me.btnAddCommand.Text = "Button1"
        Me.btnAddCommand.UseVisualStyleBackColor = True
        '
        'CodePanel
        '
        Me.CodePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CodePanel.Controls.Add(Me.TextBox1)
        Me.CodePanel.Controls.Add(Me.Label1)
        Me.CodePanel.Controls.Add(Me.ComboBox1)
        Me.CodePanel.Controls.Add(Me.tbCoordMove)
        Me.CodePanel.Controls.Add(Me.TextBox3)
        Me.CodePanel.Controls.Add(Me.TextBox4)
        Me.CodePanel.Controls.Add(Me.Button1)
        Me.CodePanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.CodePanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.CodePanel.Location = New System.Drawing.Point(0, 0)
        Me.CodePanel.Name = "CodePanel"
        Me.CodePanel.Size = New System.Drawing.Size(549, 29)
        Me.CodePanel.TabIndex = 1
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(3, 3)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(31, 22)
        Me.TextBox1.TabIndex = 3
        Me.TextBox1.Text = "G1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(40, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 24)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "textcomm"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(138, 3)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(44, 24)
        Me.ComboBox1.TabIndex = 4
        '
        'tbCoordMove
        '
        Me.tbCoordMove.Location = New System.Drawing.Point(188, 3)
        Me.tbCoordMove.Name = "tbCoordMove"
        Me.tbCoordMove.Size = New System.Drawing.Size(100, 22)
        Me.tbCoordMove.TabIndex = 5
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(294, 3)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(16, 22)
        Me.TextBox3.TabIndex = 3
        Me.TextBox3.Text = "F"
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(316, 3)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(100, 22)
        Me.TextBox4.TabIndex = 5
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(422, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Test"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.AutoSize = True
        Me.Panel1.Controls.Add(Me.CodePanel)
        Me.Panel1.Location = New System.Drawing.Point(12, 41)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(549, 267)
        Me.Panel1.TabIndex = 4
        '
        'MacroEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(591, 343)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnAddCommand)
        Me.Name = "MacroEditor"
        Me.Text = "MacroEditor"
        Me.CodePanel.ResumeLayout(False)
        Me.CodePanel.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAddCommand As Button
    Friend WithEvents CodePanel As FlowLayoutPanel
    Friend WithEvents Button1 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents tbCoordMove As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
End Class
