Public Module Nav
    Public Sub OpenForm(target As Form, current As Form)
        AddHandler target.FormClosed, Sub(sender As Object, e As FormClosedEventArgs) Application.Exit()
        target.Show()
        current.Hide()
    End Sub
End Module
