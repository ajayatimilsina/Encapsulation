<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        LabelColorResult = New Label()
        TextBoxColorValue = New TextBox()
        ButtonSetcolor = New Button()
        SuspendLayout()
        ' 
        ' LabelColorResult
        ' 
        LabelColorResult.AutoSize = True
        LabelColorResult.Location = New Point(55, 44)
        LabelColorResult.Name = "LabelColorResult"
        LabelColorResult.Size = New Size(60, 15)
        LabelColorResult.TabIndex = 0
        LabelColorResult.Text = "設定した色"
        ' 
        ' TextBoxColorValue
        ' 
        TextBoxColorValue.Location = New Point(171, 36)
        TextBoxColorValue.Name = "TextBoxColorValue"
        TextBoxColorValue.Size = New Size(100, 23)
        TextBoxColorValue.TabIndex = 1
        TextBoxColorValue.Text = "Black"
        ' 
        ' ButtonSetcolor
        ' 
        ButtonSetcolor.Location = New Point(330, 36)
        ButtonSetcolor.Name = "ButtonSetcolor"
        ButtonSetcolor.Size = New Size(179, 23)
        ButtonSetcolor.TabIndex = 2
        ButtonSetcolor.Text = "色を設定する"
        ButtonSetcolor.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(ButtonSetcolor)
        Controls.Add(TextBoxColorValue)
        Controls.Add(LabelColorResult)
        Name = "Form1"
        Text = "文字で色を設定"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LabelColorResult As Label
    Friend WithEvents TextBoxColorValue As TextBox
    Friend WithEvents ButtonSetcolor As Button

End Class
